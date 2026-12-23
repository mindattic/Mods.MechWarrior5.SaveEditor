using MechWarrior5.SaveEditor.UiHost;
using MechWarrior5.SaveEditor.UiHost.Methods;

// The command line holds a save to open (EditorHost reads it), never host settings, so it isn't given to the builder.
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { ContentRootPath = AppContext.BaseDirectory });
builder.AddElectronHost(host =>
{
    host.AppName = "Mods.MechWarrior5.SaveEditor";
    host.SingleInstance = true;
    host.LogComponent = "UiHost";
});
builder.Services.AddSingleton(new LaunchArguments(args));
builder.Services.AddSingleton<EditorHost>();
builder.Services.AddHostedService(services => services.GetRequiredService<EditorHost>());

var app = builder.Build();
app.MapElectronHost();
app.MapHostMethods<ShellMethods>();
app.MapHostMethods<MercsMethods>();
app.MapHostMethods<MercsPageMethods>();
app.MapHostMethods<LabMethods>();
app.MapHostMethods<ClansMethods>();
app.Run();
