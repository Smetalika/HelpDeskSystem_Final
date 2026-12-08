using System;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HelpDesk.Data;
using HelpDesk.Data.Repositories;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Services;

namespace HelpDesk
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var builder = new ConfigurationBuilder().SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            var configuration = builder.Build();
            string connectionString = configuration.GetConnectionString("HelpDesk") ?? throw new Exception("Строка подключения не найдена!");

            var serviceCollection = new ServiceCollection();

            serviceCollection.AddSingleton(new DbConnectionFactory(connectionString));
            serviceCollection.AddTransient<ITicketRepository, TicketRepository>();
            serviceCollection.AddTransient<IEmployeeRepository, EmployeeRepository>();
            serviceCollection.AddTransient<StatusTransitionValidator>();
            serviceCollection.AddTransient<TicketService>();
            serviceCollection.AddTransient<MainWindow>();
            serviceCollection.AddTransient<IEquipmentRepository, EquipmentRepository>();

            ServiceProvider = serviceCollection.BuildServiceProvider();

            var ticketRepo = ServiceProvider.GetRequiredService<ITicketRepository>();
            var ticketService = ServiceProvider.GetRequiredService<TicketService>();

            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}