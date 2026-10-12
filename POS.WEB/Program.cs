// Program.cs
using aplicatie;
using aplicatie;
using entitati;
using POS.WEB.Components;
using POS.WEB.Components;
using Microsoft.AspNetCore.Builder; // Add this using directive for static file middleware

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddRazorComponents()
.AddInteractiveServerComponents();
// Înregistrare manageri ca singleton
builder.Services.AddSingleton<ProduseManager>();
builder.Services.AddSingleton<ServiciiManager>();
builder.Services.AddSingleton<AngajatManager>();
builder.Services.AddSingleton<ClientManager>();
builder.Services.AddSingleton<PacheteManager>();
var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();
app.UseAntiforgery();
app.UseStaticFiles(); // Replace MapStaticAssets with UseStaticFiles
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();