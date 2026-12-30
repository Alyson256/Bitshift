-- ============================================================
-- BitShift Voluntary Feedback — Supabase (PostgreSQL) Schema
-- Safe to run on fresh or existing projects (idempotent).
-- ============================================================

create extension if not exists pgcrypto;

create table if not exists public.feedback_entries (
    id bigint generated always as identity primary key,
    created_at timestamptz not null default timezone('utc', now()),
    helpful boolean not null,
    rating smallint,
    comment text not null default ''
        constraint feedback_comment_len check (char_length(comment) <= 280),
    app_version text not null
        constraint feedback_version_fmt check (app_version ~ '^[0-9]+\.[0-9]+(\.[0-9]+)?$'),
    language text not null
        constraint feedback_lang_chk check (language in ('pt', 'en')),
    client_ip_hash text
);

-- Migration guards for existing deployments
alter table public.feedback_entries
    add column if not exists rating smallint;

alter table public.feedback_entries
    add column if not exists client_ip_hash text;

do $$
begin
    if not exists (
        select 1
        from pg_constraint
        where conname = 'feedback_rating_chk'
          and conrelid = 'public.feedback_entries'::regclass
    ) then
        alter table public.feedback_entries
            add constraint feedback_rating_chk check (rating is null or rating between 1 and 5);
    end if;
end
$$;

-- Backfill legacy rows (helpful=true -> 5, helpful=false -> 2)
update public.feedback_entries
set rating = case when helpful then 5 else 2 end
where rating is null;

-- Fast time-range & per-IP-hash indexes for rate-limiting checks
create index if not exists idx_feedback_entries_created_at
    on public.feedback_entries (created_at desc);

create index if not exists idx_feedback_entries_ip_hash_created_at
    on public.feedback_entries (client_ip_hash, created_at desc)
    where client_ip_hash is not null;

-- Enable Row Level Security and grant NO public SELECT/UPDATE/DELETE access.
-- Feedback is write-only from the desktop client through the RPC function below.
alter table public.feedback_entries enable row level security;

revoke all on table public.feedback_entries from anon, authenticated;

-- Drop older overloads cleanly so PostgREST sees a single unambiguous RPC signature
drop function if exists public.submit_bitshift_feedback(boolean, text, text, text);
drop function if exists public.submit_bitshift_feedback(boolean, smallint, text, text, text);

-- Hardened, per-IP and global anti-flood RPC function with 1..5 satisfaction rating
create or replace function public.submit_bitshift_feedback(
    p_helpful boolean default true,
    p_rating smallint default null,
    p_comment text default '',
    p_app_version text default '0.0.0',
    p_language text default 'pt'
)
returns void
language plpgsql
security definer
set search_path = public, extensions
set statement_timeout = '2s'
as $$
declare
    v_clean_rating smallint;
    v_clean_helpful boolean;
    v_clean_comment text;
    v_clean_version text;
    v_clean_lang text;
    v_headers jsonb;
    v_raw_ip text;
    v_ip_hash text;
    v_ip_recent_day int;
    v_recent_minute int;
    v_recent_day int;
begin
    v_clean_lang := case when lower(coalesce(p_language, 'pt')) = 'en' then 'en' else 'pt' end;

    if p_rating is not null and (p_rating < 1 or p_rating > 5) then
        raise exception 'Rating must be between 1 and 5.' using errcode = '22003';
    end if;

    v_clean_rating := coalesce(p_rating, case when coalesce(p_helpful, true) then 5 else 2 end);
    v_clean_helpful := case when p_rating is not null then p_rating >= 3 else coalesce(p_helpful, true) end;

    v_clean_version := substring(coalesce(trim(p_app_version), '0.0.0') from '^[0-9]+\.[0-9]+(\.[0-9]+)?$');
    if v_clean_version is null then
        v_clean_version := '0.0.0';
    end if;

    -- Strip POSIX control characters and angle brackets, then collapse whitespace
    v_clean_comment := trim(
        regexp_replace(
            regexp_replace(coalesce(p_comment, ''), '[[:cntrl:]<>]', ' ', 'g'),
            '\s+',
            ' ',
            'g'
        )
    );

    if char_length(v_clean_comment) > 280 then
        raise exception 'Comment exceeds 280 characters.' using errcode = '22001';
    end if;

    if v_clean_comment ~* '(;\s*(drop|delete|insert|update|alter|create|exec|execute|truncate)\s+(table|into|from|database|schema|function)\b|\b(drop|truncate)\s+(table|database|schema)\b|/\*|\*/|\bunion\s+(all\s+)?select\b|\bxp_\w+|\bwaitfor\s+delay\b)' then
        raise exception 'Invalid characters in comment.' using errcode = '22023';
    end if;

    -- Extract privacy-preserving hashed client IP (never stores raw IP) for per-IP rate limiting
    begin
        v_headers := nullif(current_setting('request.headers', true), '')::jsonb;
        v_raw_ip := coalesce(
            nullif(trim(v_headers->>'cf-connecting-ip'), ''),
            nullif(trim(split_part(coalesce(v_headers->>'x-forwarded-for', ''), ',', 1)), ''),
            nullif(trim(v_headers->>'x-real-ip'), '')
        );
        if v_raw_ip is not null then
            -- Daily rotating hash prevents long-term tracking while stopping single-origin flooding
            v_ip_hash := encode(digest(v_raw_ip || '|' || to_char(timezone('utc', now()), 'YYYY-MM-DD'), 'sha256'), 'hex');
        end if;
    exception when others then
        v_ip_hash := null;
    end;

    if v_ip_hash is not null then
        select count(*) into v_ip_recent_day
        from (
            select 1
            from public.feedback_entries
            where client_ip_hash = v_ip_hash
              and created_at >= timezone('utc', now()) - interval '24 hours'
            limit 3
        ) per_ip;

        if v_ip_recent_day >= 3 then
            raise exception 'Per-client daily feedback limit reached.' using errcode = 'P0001';
        end if;
    end if;

    -- Global burst protection (max 20 submissions/min)
    select count(*) into v_recent_minute
    from (
        select 1
        from public.feedback_entries
        where created_at >= timezone('utc', now()) - interval '1 minute'
        limit 20
    ) burst;

    if v_recent_minute >= 20 then
        raise exception 'Rate limit exceeded. Please try again shortly.' using errcode = 'P0001';
    end if;

    -- Daily storage protection for Free Tier (max 500 entries per 24h)
    select count(*) into v_recent_day
    from (
        select 1
        from public.feedback_entries
        where created_at >= timezone('utc', now()) - interval '24 hours'
        limit 500
    ) daily;

    if v_recent_day >= 500 then
        raise exception 'Daily feedback quota reached.' using errcode = 'P0001';
    end if;

    -- Deduplicate identical non-empty comments sent within the last 5 minutes
    if v_clean_comment <> '' and exists (
        select 1
        from public.feedback_entries
        where created_at >= timezone('utc', now()) - interval '5 minutes'
          and comment = v_clean_comment
        limit 1
    ) then
        return;
    end if;

    insert into public.feedback_entries (helpful, rating, comment, app_version, language, client_ip_hash)
    values (v_clean_helpful, v_clean_rating, v_clean_comment, v_clean_version, v_clean_lang, v_ip_hash);
end;
$$;

revoke all on function public.submit_bitshift_feedback(boolean, smallint, text, text, text) from public;
grant execute on function public.submit_bitshift_feedback(boolean, smallint, text, text, text) to anon;

-- Admin-only summary view (recreated cleanly with rating distribution; never exposed to anon)
drop view if exists public.feedback_summary;

create view public.feedback_summary as
select
    count(*) as total_responses,
    round(avg(rating)::numeric, 2) as avg_rating,
    count(*) filter (where rating = 1) as very_poor_count,
    count(*) filter (where rating = 2) as poor_count,
    count(*) filter (where rating = 3) as acceptable_count,
    count(*) filter (where rating = 4) as good_count,
    count(*) filter (where rating = 5) as very_good_count,
    count(*) filter (where helpful) as helpful_count,
    round(100.0 * count(*) filter (where helpful) / nullif(count(*), 0), 1) as helpful_pct
from public.feedback_entries;

revoke all on table public.feedback_summary from anon, authenticated;
