using Asp.Versioning;
using AssetManagement.API.Extensions;
using Azure.Identity;
using Azure.Security.KeyVault.Certificates;
using Microsoft.Azure.Management.Storage.Fluent.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using System.Reflection.Metadata;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            AuthorizationCode = new OpenApiOAuthFlow
            {
                AuthorizationUrl = new Uri("https://login.microsoftonline.com/45d53a40-131c-4896-94ef-8cd3538b3834/oauth2/v2.0/authorize"),
                TokenUrl = new Uri("https://login.microsoftonline.com/45d53a40-131c-4896-94ef-8cd3538b3834/oauth2/v2.0/token"),
                Scopes = new Dictionary<string, string>
                {
                    { "api://f8d0efe4-ecda-4f40-9a0f-659600177079/.default", "Access API" }
                }
            }
        }
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "oauth2"
                }
            },
            new List<string>{ "f8d0efe4-ecda-4f40-9a0f-659600177079/.default" }
        }
    });
});

builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();

builder.Services.AddSingleton<IConfiguration>(builder.Configuration);


// ✅ OAuth 2.0
builder.Services.AddMicrosoftIdentityWebApiAuthentication(builder.Configuration, "AzureAd");
//all ad users
builder.Services.AddAuthorization();
// Specific AD group
//builder.Services.AddAuthorization(options =>
//{
//    options.AddPolicy("GroupOnly", policy =>
//        policy.RequireAssertion(context =>
//            context.User.Claims.Any(c =>
//                c.Type == "groups" &&
//                c.Value == "YOUR_GROUP_ID")));
//});

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
    options.ReportApiVersions = false;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader()
    );
})
.AddMvc(options =>
{
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddHealthChecks();
//builder.AddKeyVault();
//builder.AddSerilog();
//builder.RegisterServices();
builder.Services.AddControllers();

var app = builder.Build();

app.AddSwagger(builder);

app.UseCors("AllowAll");
app.UseHttpsRedirection();


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


app.UseHealthChecks("/");

app.Run();