using AirTicketsClient.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AirTicketsClient
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var services = new ServiceCollection();
            ConfigureServices(services, configuration);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            var mainForm = serviceProvider.GetRequiredService<MainForm>();
            Application.Run(mainForm);
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("Postgres")
                ?? throw new InvalidOperationException("Не задана строка подключения 'Postgres'.");

            services.AddSingleton(configuration);
            services.AddNpgsqlDataSource(connectionString);

            // Services
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IFlightRepository, FlightRepository>();

            // ViewModels
            services.AddTransient<MainViewModel>();
            services.AddTransient<FlightsViewModel>();

            // Views
            services.AddTransient<MainForm>();
            services.AddTransient<FlightsView>();
        }
    }
}