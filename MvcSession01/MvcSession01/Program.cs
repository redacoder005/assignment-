using Route.MvcSession01.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ProductStore>();

var app = builder.Build();


app.UseExceptionHandler("/Home/Error");


app.Map("/pipeline-demo", branch =>
{
    branch.Use(async (context, next) =>
    {
        Console.Write("A ");
        await next(context);
        Console.Write("D ");
        Console.WriteLine();           
    });

    branch.Use(async (context, next) =>
    {
        Console.Write("B ");
        await next(context);
        Console.Write("C ");
    });

    
    branch.Run(async context =>
        await context.Response.WriteAsync("Hi"));
});


app.Map("/run-first", branch =>
{
    branch.Run(async context =>
        await context.Response.WriteAsync("Hi"));

    branch.UseRouting();               
});


app.Map("/forgot-next", branch =>
{
    branch.Use(async (context, next) =>
    {
        Console.WriteLine("Logging...");
        
    });

    branch.UseRouting();
});


app.UseStaticFiles();

app.UseRouting();


app.UseAuthorization();


app.MapControllerRoute(
    name: "shop",
    pattern: "shop/{id:int}",
    defaults: new { controller = "Products", action = "Details" });


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
