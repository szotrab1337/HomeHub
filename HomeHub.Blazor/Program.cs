using HomeHub.Blazor.Components;
using HomeHub.Blazor.Components.Account;
using HomeHub.Blazor.Extensions;
using HomeHub.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddLogger(builder.Configuration);

builder.Services.AddBlazor();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapAdditionalIdentityEndpoints();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapStaticAssets();

app.Run();