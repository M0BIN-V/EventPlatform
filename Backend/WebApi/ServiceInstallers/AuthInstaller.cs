using System.Text;
using DiServiceInstaller;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using WebApi.Extensions;

namespace WebApi.ServiceInstallers;

public class AuthInstaller : IServiceInstaller
{
    public void Install(IHostApplicationBuilder builder)
    {
        if (ProcessHelper.IsDesignTimeProcess())
        {
            builder.Services.AddAuthentication(options => ConfigureAuthentication(options));
            return;
        }

        var jwt = builder.Configuration.GetSection("Auth:Jwt");

        builder.Services.AddAuthorization();

        var issuer = jwt["Issuer"];
        var audience = jwt["Audience"];
        var key = jwt["Key"];

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key ??
                                       throw new NullReferenceException("Auth:Jwt:Key configuration is missing")))
        };

        builder.Services
            .AddAuthentication(options => ConfigureAuthentication(options))
            .AddJwtBearer(options => { options.TokenValidationParameters = validationParameters; });
    }

    private static AuthenticationOptions ConfigureAuthentication(AuthenticationOptions options)
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;

        return options;
    }
}