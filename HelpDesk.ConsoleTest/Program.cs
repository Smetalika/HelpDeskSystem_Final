using System;
using System.Linq;
using System.Threading.Tasks;
using HelpDesk.Data;
using HelpDesk.Data.Repositories;
using HelpDesk.Core.Services;
using HelpDesk.Core.Models;

namespace HelpDesk.ConsoleTest
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string connectionString = "Host=localhost;Port=5432;Database=Project_helpdesk;Username=postgres;Password=ваш_пароль;Include Error Detail=true";

            var factory = new DbConnectionFactory(connectionString);
            var ticketRepo = new TicketRepository(factory);
            var empRepo = new EmployeeRepository(factory);
            var service = new TicketService(ticketRepo, empRepo, new StatusTransitionValidator());

            Console.WriteLine("1. Тест чтения (GetById):");
            var ticket = await ticketRepo.GetByIdAsync(1);
            Console.WriteLine($"   Найдена заявка: {ticket?.Title}");

            Console.WriteLine("\n2. Тест создания (CreateTicket):");
            try
            {
                var newTicket = new Ticket
                {
                    AuthorId = 1,
                    EquipmentId = 1,
                    Title = "Тестовая заявка",
                    Description = "Проверка Dapper",
                    Priority = Priority.High // Передаем Enum
                };

                int newId = await service.CreateTicketAsync(newTicket);
                Console.WriteLine($"   Успех! Создана заявка с ID: {newId}");

                Console.WriteLine("\n3. Тест смены статуса (ChangeStatus):");
                await service.ChangeStatusAsync(newId, Status.InProgress, 1);
                Console.WriteLine($"   Статус заявки {newId} успешно изменен на InProgress!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ОШИБКА: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}