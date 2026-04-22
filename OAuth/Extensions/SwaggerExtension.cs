using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace AssetManagement.API.Extensions
{
    public static class SwaggerExtensions
    {
        public static WebApplication AddSwagger(this WebApplication app, WebApplicationBuilder builder)
        {
            app.UseSwagger();

            app.UseSwaggerUI(options =>
            {
                var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

                foreach (var description in provider.ApiVersionDescriptions)
                {
                    if (!description.IsDeprecated)
                    {
                        options.SwaggerEndpoint(
                            $"/swagger/{description.GroupName}/swagger.json",
                            description.GroupName.ToUpperInvariant());
                    }
                }

                options.DefaultModelsExpandDepth(-1);

                // OAuth config
                options.OAuthClientId("f8d0efe4-ecda-4f40-9a0f-659600177079");
                options.OAuthUsePkce();
                options.OAuthScopes("f8d0efe4-ecda-4f40-9a0f-659600177079/.default");
            });
            return app;
        }
    }
}
