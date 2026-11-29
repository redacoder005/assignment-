using Route.MvcSession01.Services;

var builder = WebApplication.CreateBuilder(args);

// Quick Check (MVC) Q5: without this line the app throws at startup because
// MapControllerRoute needs the MVC services. Register them BEFORE builder.Build().
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ProductStore>();

var app = builder.Build();

// ============================================================
//  MIDDLEWARE
// ============================================================

// ExceptionHandler FIRST -> catches errors from everything after it.
app.UseExceptionHandler("/Home/Error");

// ---- Use / Run / Map demos --------------------------------
// app.Map("/path", ...) branches the pipeline. Each demo lives in its own branch
// so it does not break the real application.

// Quick Check Q1 (Middleware): open /pipeline-demo and watch the console.  Prints: A B C D
app.Map("/pipeline-demo", branch =>
{
    branch.Use(async (context, next) =>
    {
        Console.Write("A ");
        await next(context);
        Console.Write("D ");
        Console.WriteLine();           // only added to end the console line
    });

    branch.Use(async (context, next) =>
    {
        Console.Write("B ");
        await next(context);
        Console.Write("C ");
    });

    // Terminal middleware: ends the pipeline
    branch.Run(async context =>
        await context.Response.WriteAsync("Hi"));
});

// Quick Check Q2 (Middleware): Run first => UseRouting / controllers after it NEVER run.
app.Map("/run-first", branch =>
{
    branch.Run(async context =>
        await context.Response.WriteAsync("Hi"));

    branch.UseRouting();               // never reached
});

// Quick Check Q4 (Middleware): forgot `await next(context)` => short-circuit, EMPTY response.
app.Map("/forgot-next", branch =>
{
    branch.Use(async (context, next) =>
    {
        Console.WriteLine("Logging...");
        // forgot: await next(context);
    });

    branch.UseRouting();
});

// ---- The real pipeline: ORDER MATTERS -----------------------
// StaticFiles before Routing   -> site.css is served without reaching MVC.
// (.NET 9+ alternative: app.MapStaticAssets(); and .WithStaticAssets() on the routes.)
app.UseStaticFiles();

app.UseRouting();

// Authorization after Routing  -> it needs to know which endpoint was chosen.
app.UseAuthorization();

// ============================================================
//  ROUTING - routes are checked IN ORDER
// ============================================================

// specific route FIRST:   /shop/2  ->  Products/Details/2
app.MapControllerRoute(
    name: "shop",
    pattern: "shop/{id:int}",
    defaults: new { controller = "Products", action = "Details" });

// general route LAST:     /  ->  Home/Index ,  /Products/Details/2 ...
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
