using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using Root_Estimate.Data;
using Root_Estimate.Models;
using Root_Estimate.Services;
using Root_Estimate.ViewModels;
using Root_Estimate.Views;

namespace Root_Estimate
{
    public partial class App : Application
    {
        // This holds the DI Container
        public static IHost? AppHost { get; private set; }

        public App()
        {
            AppHost = Host.CreateDefaultBuilder()
                .ConfigureServices((hostContext, services) =>
                {
                    // 1. DATABASE
                    services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseSqlite("Data Source=estimate.db");
                    });

                    services.AddSingleton<IQuoteService, QuoteService>();

                    services.AddSingleton<MainViewModel>();

                    services.AddTransient<DashboardViewModel>();
                    services.AddTransient<QuoteViewModel>();

                    services.AddSingleton<MainWindow>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await AppHost!.StartAsync();

            using (var scope = AppHost.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                await dbContext.Database.EnsureCreatedAsync();

                if (!dbContext.Quotes.Any())
                {
                    var sampleQuote = new Quote
                    {
                        CustomerName = "City Parks Dept",
                        Address = "100 Main St, Springfield",
                        DateCreated = DateTime.Now,

                        Items = new System.Collections.ObjectModel.ObservableCollection<ServiceItem>
                        {
                            new ServiceItem { Description = "Large Oak Removal (Hazardous)", Cost = 2500 },
                            new ServiceItem { Description = "Debris Hauling", Cost = 300 }
                        }
                    };

                    dbContext.Quotes.Add(sampleQuote);
                    await dbContext.SaveChangesAsync();
                }
            }

            var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await AppHost!.StopAsync();
            base.OnExit(e);
        }
    }
}