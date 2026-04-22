using Azure.Identity;
using AssetManagement.Concerns;

namespace AssetManagement.API.Extensions
{
    public static class ConfigExtension
    {
        public static WebApplicationBuilder AddKeyVault(this WebApplicationBuilder builder) {

            var keyVaultEndpoint = new Uri(Environment.GetEnvironmentVariable("KeyVaultUrl")!);

            //builder.Configuration.AddAzureKeyVault(keyVaultEndpoint, new DefaultAzureCredential());
            return builder;
        }
    }
}
