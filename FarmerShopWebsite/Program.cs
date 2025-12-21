using FarmerShopWebsite.Components;
using Microsoft.AspNetCore.Cors.Infrastructure;
using ShopMongoDB.Data;
using FarmerShopWebsite.Services;

namespace FarmerShopWebsite;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        var mongoConnectionString =
            builder.Configuration.GetValue<string>("MongoDbSettings:ConnectionString")
            ?? throw new InvalidOperationException(
                "MongoDb:ConnectionString is missing from configuration.");

        var mongoDatabaseName =
            builder.Configuration.GetValue<string>("MongoDbSettings:DatabaseName")
            ?? throw new InvalidOperationException(
                "MongoDb:DatabaseName is missing from configuration.");

        builder.Services.AddSingleton(
            new MongoDbService(mongoConnectionString, mongoDatabaseName));

        builder.Services.AddScoped<CartService>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseStaticFiles();
        app.UseAntiforgery();

        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        

        app.Run();
    }
}
