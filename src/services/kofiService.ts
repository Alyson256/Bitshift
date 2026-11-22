const DEFAULT_KOFI_URL = "https://ko-fi.com/alyson256";

function resolveKofiUrl(): string {
  const configured = import.meta.env.VITE_KOFI_URL?.trim();
  if (!configured) return DEFAULT_KOFI_URL;
  return /^https:\/\/(www\.)?ko-fi\.com\//i.test(configured)
    ? configured
    : DEFAULT_KOFI_URL;
}

const kofiUrl = resolveKofiUrl();

export const KOFI_CONFIG = {
  url: kofiUrl,
  handle: kofiUrl.replace(/^https:\/\/(www\.)?ko-fi\.com\//i, "").replace(/\/.*$/, ""),
} as const;
