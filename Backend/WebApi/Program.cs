using DiServiceInstaller;
using Identity.Presentation;
using JasperFx;
using Organizations.Presentation;
using Scalar.AspNetCore;
using WebApi.Extensions;

var builder = WebApplication.CreateBuilder(args).AddServiceDefaults();
builder.InstallServices(typeof(Program).Assembly);

var app = builder.Build();

if (app.Environment.IsDevelopment() || ProcessHelper.IsOpenApiGeneration())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.MapScalarApiReference(options => options.Theme = ScalarTheme.BluePlanet);
}

if (!ProcessHelper.IsDesignTimeProcess()) await app.InitializeModulesAsync();

app.UseHttpsRedirection();

if (!ProcessHelper.IsDesignTimeProcess())
{
    app.UseAuthentication();
    app.UseAuthorization();
}

app.MapDefaultEndpoints();

var apiGroup = app.MapGroup("/api");
apiGroup.MapIdentityModuleEndpoints();
apiGroup.MapOrganizationModuleEndpoints();

if (ProcessHelper.IsOpenApiGeneration())
{
    app.Run();
    return 0;
}

return await app.RunJasperFxCommands(args);