using EventManager.Data;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

builder.Host.UseSerilog((ctx, config) =>
    config.ReadFrom.Configuration(ctx.Configuration));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
});

builder.Services.AddRazorPages();

var app = builder.Build();

if (args.FirstOrDefault() == "add-user")
{
    return await AddUserCommand(app, args);
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Lifetime.ApplicationStarted.Register(() =>
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    var server = app.Services.GetRequiredService<IServer>();
    var addresses = server.Features.Get<IServerAddressesFeature>()?.Addresses ?? app.Urls;
    foreach (var url in addresses)
        logger.LogInformation("Application started. Open {Url} in your browser.", url);
});

app.Run();
return 0;

static async Task<int> AddUserCommand(WebApplication app, string[] args)
{
    if (args.Length < 3)
    {
        Console.WriteLine("Usage: dotnet run -- add-user <username> <password>");
        return 1;
    }

    var username = args[1];
    var password = args[2];

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    var user = new IdentityUser { UserName = username };
    var result = await userManager.CreateAsync(user, password);

    try
    {
        if (result.Succeeded)
        {
            logger.LogInformation("User '{Username}' created successfully.", username);
            Console.WriteLine($"User '{username}' created successfully.");
            return 0;
        }

        foreach (var error in result.Errors)
            Console.WriteLine($"Error: {error.Description}");
        return 1;
    }
    finally
    {
        Log.CloseAndFlush();
    }
}
