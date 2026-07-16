using Microsoft.Extensions.Configuration;

namespace Final.Utils
{
    public static class ConfigurationUtils
    {
        private static IConfiguration? _config;

        public static IConfiguration ReadConfiguration(string path)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(
                    path,
                    optional: false,
                    reloadOnChange: true)
                .Build();

            _config = config;

            return config;
        }
        public static string GetConfigurationByKey(
            string key,
            IConfiguration? config = null)
        {
            var currentConfig = config ?? _config;

            if (currentConfig == null)
            {
                throw new NullReferenceException(
                    "Configuration has not been initialized. " +
                    "Please call ReadConfiguration() first.");
            }

            var value = currentConfig[key];

            if (!string.IsNullOrEmpty(value))
            {
                return value;
            }

            throw new InvalidDataException(
                $"Attribute [{key}] has not been set in appsettings.json");
        }
        public static string Browser =>
            GetConfigurationByKey("Browser");

        public static string TestUrl =>
            GetConfigurationByKey("TestUrl");

        public static int WaitTime =>
            int.Parse(
                GetConfigurationByKey("WebDriver.Wait.Time"));
    }
}