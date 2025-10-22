namespace CleanArchitectureAPI.Api.Configurations
{
    public class AppSettings
    {
        public const string SectionName = "AppSettings";

        public string? ApplicationName { get; set; }
        public string? Version { get; set; }
        public int DefaultPageSize { get; set; }
    }
}
