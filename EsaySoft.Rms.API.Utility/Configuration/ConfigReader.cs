using Microsoft.Extensions.Configuration;

namespace EsaySoft.Rms.API.Utilities.Configuration
{
    public static class ConfigReader
    {
        public static string DeploymentEnviroment { get; set; }

        public static string? ReadConnectionStrings(string configValueToRead)
        {
            IConfigurationBuilder configurationBuilder = new ConfigurationBuilder()
                                                    .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "appsettings." + GetEnvironmentExtension() + "json"))
                                                    .AddEnvironmentVariables("EsaySoft_");
            IConfigurationRoot configuration = configurationBuilder.Build();
            return configuration.GetConnectionString(configValueToRead);
        }

        public static string? ReadConfigStrings(string configValueToRead)
        {
            IConfigurationBuilder configurationBuilder = new ConfigurationBuilder()
                                                    .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "appsettings." + GetEnvironmentExtension() + "json"))
                                                    .AddEnvironmentVariables("EsaySoft_");
            IConfigurationRoot configurationRoot = configurationBuilder.Build();
            return configurationRoot[configValueToRead];
        }

        public static string? ReadConfigFromSectionValue(string section, string config)
        {
            IConfigurationBuilder configurationBuilder = new ConfigurationBuilder()
                                                    .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "appsettings." + GetEnvironmentExtension() + "json"))
                                                    .AddEnvironmentVariables("EsaySoft_");
            IConfigurationRoot configurationRoot = configurationBuilder.Build();
            return configurationRoot.GetSection(section).GetSection(config).Value;
        }

        private static string GetEnvironmentExtension()
        {
            if (string.IsNullOrWhiteSpace(DeploymentEnviroment))
            {
                return "";
            }

            return DeploymentEnviroment + ".";
        }
    }

}
