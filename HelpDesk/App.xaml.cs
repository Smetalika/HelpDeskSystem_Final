using System;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HelpDesk.Data;
using HelpDesk.Data.Repositories;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace HelpDesk
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;//тут лежат все сервисы

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            //если по простому, то мы говорим программе«Возьми папку, где лежит твой .exe (SetBasePath).
            //Найди там файл appsettings.json» (AddJsonFile).
            //Прочитай его и положи в переменную configuration (builder.Build())
            var builder = new ConfigurationBuilder().SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            var configuration = builder.Build();
            //Достаем из прочитанного файла строку подключения по ключу "HelpDesk"
            string connectionString = configuration.GetConnectionString("HelpDesk") ?? throw new Exception("Строка подключения не найдена!");

            var serviceCollection = new ServiceCollection();//контейнер для классов
            //включаем логирование
            serviceCollection.AddLogging(builder =>
            {
                builder.AddConfiguration(configuration.GetSection("Logging"));
                builder.AddConsole();
            });
            //будет создан только один раз
            serviceCollection.AddSingleton(new DbConnectionFactory(connectionString));
            //AddTransient означает когда кому-то понадобится репозиторий, контейнер создаст новый экземпляр
            serviceCollection.AddTransient<ITicketRepository, TicketRepository>();
            serviceCollection.AddTransient<IEmployeeRepository, EmployeeRepository>();
            serviceCollection.AddTransient<StatusTransitionValidator>();
            serviceCollection.AddTransient<TicketService>();
            serviceCollection.AddTransient<MainWindow>();
            serviceCollection.AddTransient<DirectoriesWindow>();
            serviceCollection.AddTransient<DirectoryRepository>();
            serviceCollection.AddTransient<IEquipmentRepository, EquipmentRepository>();
            //«Замораживаем» контейнер.Теперь все регистрации готовы и мы можем просить у него объекты
            ServiceProvider = serviceCollection.BuildServiceProvider();

            //var ticketRepo = ServiceProvider.GetRequiredService<ITicketRepository>();
            //var ticketService = ServiceProvider.GetRequiredService<TicketService>();

            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}