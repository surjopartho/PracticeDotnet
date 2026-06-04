using Microsoft.Extensions.Logging.Abstractions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var app = builder.Build();

//app.UseRouting();
//app.UseEndpoints(endpoints =>
//{
//    endpoints.Map("/Home", async (context) =>
//    {
//        await context.Response.WriteAsync("This the Home Page..");
//    });
//    endpoints.MapPost("/Home", async (context) =>
//    {
//        await context.Response.WriteAsync("This the Home Page..");
//    });
//}); 


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");



//app.Map("/Home", () => "Hello World!");

app.Run();
