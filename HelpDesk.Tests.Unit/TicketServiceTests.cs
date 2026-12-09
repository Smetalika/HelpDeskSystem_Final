using HelpDesk.Core.Models;
using HelpDesk.Core.Services;
using HelpDesk.Tests.Unit.Fakes;
using System;
using System.Threading.Tasks;
using Xunit;

namespace HelpDesk.Tests.Unit
{
    public class TicketServiceTests
    {
        //фальшивые репозитории для тестов (вместо реальной БД)
        private readonly FakeTicketRepository _ticketRepo;
        private readonly FakeEmployeeRepository _employeeRepo;

        //тестируемый сервис
        private readonly TicketService _sut;

        //конструктор выполняется перед каждым тестом 
        public TicketServiceTests()
        {
            _ticketRepo = new FakeTicketRepository();
            _employeeRepo = new FakeEmployeeRepository();
            _sut = new TicketService(_ticketRepo, _employeeRepo, new StatusTransitionValidator());
        }

        //тест пустой заголовок должен вызывать ошибку
        [Fact]
        public async Task CreateTicket_EmptyTitle_ThrowsDomainException()
        {
            // Arrange
            var ticket = new Ticket { Title = "" };

            // Act
            Func<Task> act = () => _sut.CreateTicketAsync(ticket);

            // Assert
            await Assert.ThrowsAsync<DomainException>(act);
        }

        //тест описание длиннее 2000 символов должно вызывать ошибку
        [Fact]
        public async Task CreateTicket_DescriptionTooLong_ThrowsDomainException()
        {
            // Arrange
            var ticket = new Ticket { Title = "Valid Title", Description = new string('A', 2001) };

            // Act
            Func<Task> act = () => _sut.CreateTicketAsync(ticket);

            // Assert
            var ex = await Assert.ThrowsAsync<DomainException>(act);
            Assert.Contains("2000", ex.Message);
        }

        //тест запрет перехода из Closed в New
        [Fact]
        public async Task ChangeStatus_ClosedToNew_ThrowsDomainException()
        {
            // Arrange
            var ticket = new Ticket { Id = 1, Status = Status.Closed };
            _ticketRepo.Storage.Add(ticket);

            // Act
            Func<Task> act = () => _sut.ChangeStatusAsync(1, Status.New, 1);

            // Assert
            var ex = await Assert.ThrowsAsync<DomainException>(act);
            Assert.Contains("Недопустимый переход", ex.Message);
        }

        //тест разрешенный переход меняет статус и пишет историю
        [Fact]
        public async Task ChangeStatus_ValidTransition_UpdatesStatusAndAddsHistory()
        {
            // Arrange
            var ticket = new Ticket { Id = 1, Status = Status.New };
            _ticketRepo.Storage.Add(ticket);

            // Act
            await _sut.ChangeStatusAsync(1, Status.InProgress, 1);

            // Assert
            Assert.Equal(Status.InProgress, _ticketRepo.Storage[0].Status);
            Assert.Single(_ticketRepo.HistoryStorage);
            Assert.Equal(Status.New, _ticketRepo.HistoryStorage[0].FromStatus);
            Assert.Equal(Status.InProgress, _ticketRepo.HistoryStorage[0].ToStatus);
        }
    }
}