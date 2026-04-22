using Azure.Identity;
using AssetManagement.Concerns;
using System.Text.Json.Serialization;

namespace AssetManagement.API.Extensions
{
    public static class ServicesExtension
    {
        public static void RegisterServices(this WebApplicationBuilder builder)
        {

            string sqlServer = builder.Configuration["SqlServer"] ?? throw new InvalidOperationException("SqlServer not configured");
            string sqlDatabase = builder.Configuration["SqlDatabase"] ?? throw new InvalidOperationException("SqlDatabase not configured");
            string tenantId = builder.Configuration["TenantId"] ?? throw new InvalidOperationException("TenantId not configured");
            string clientId = builder.Configuration["SqlClientId"] ?? throw new InvalidOperationException("SqlClientId not configured");
            string clientSecret = builder.Configuration["SqlClientSecret"] ?? throw new InvalidOperationException("SqlClientSecret not configured");
            string sqlConnectionString = $"Server=tcp:{sqlServer},1433;Database={sqlDatabase};Encrypt=true;";

            builder.Services.AddSingleton(new DefaultAzureCredential());
            builder.Services.AddSingleton(new ClientSecretCredential(tenantId, clientId, clientSecret));
            
            //builder.Services.AddSingleton<IDataAccessContract>(sp =>
            //{
            //    var logger = sp.GetRequiredService<ILogger<DataAccessProvider>>();
            //    var credential = sp.GetRequiredService<ClientSecretCredential>();

            //    return new DataAccessProvider(sqlConnectionString, logger, credential);
            //});

            //builder.Services.AddSingleton<IAuthenticationContract>(sp =>
            //{
            //    var logger = sp.GetRequiredService<ILogger<AuthenticationProvider>>();

            //    return new AuthenticationProvider(logger);
            //});

            //builder.Services.AddScoped<IEdgeManagementContract, EdgeManagementProvider>();

            //builder.Services.AddScoped<I, S>();
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            });
            builder.Services.AddHealthChecks();
        }
    }
}
