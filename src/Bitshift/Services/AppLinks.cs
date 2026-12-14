namespace Bitshift.Services
{
    /// <summary>
    /// Single source of truth for external project and support URLs.
    /// </summary>
    internal static class AppLinks
    {
        public const string RepositoryOwner = "Alyson256";
        public const string RepositoryName = "Bitshift";
        public const string RepositoryUrl = $"https://github.com/{RepositoryOwner}/{RepositoryName}";
        public const string ReleasesUrl = $"{RepositoryUrl}/releases";
        public const string KofiUrl = "https://ko-fi.com/alyson256";

        // Supabase PostgreSQL REST RPC endpoint (anon/publishable insert-only; never embed DB passwords or service_role keys)
        public const string SupabaseUrl = "https://wnualufofvryszxwgkbg.supabase.co";
        public const string SupabaseAnonKey = "sb_publishable_cETCxc1qK40VLUFEiC_TAg_sbvO_JfJ";
    }
}
