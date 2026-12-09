using HelpDesk.Core.Models;
using HelpDesk.Core.Services;
using Xunit;

namespace HelpDesk.Tests.Unit
{
    public class StatusTransitionValidatorTests
    {
        //создаем экземпляр валидатора для всех тестов
        private readonly StatusTransitionValidator _sut = new();

        //тесты, где переход разрешен (ожидаем true)
        [Theory]
        [InlineData(Status.New, Status.InProgress)]
        [InlineData(Status.New, Status.Cancelled)]
        [InlineData(Status.InProgress, Status.Resolved)]
        [InlineData(Status.InProgress, Status.Cancelled)]
        [InlineData(Status.Resolved, Status.Closed)]
        public void IsTransitionAllowed_ValidTransition_ReturnsTrue(Status from, Status to)
        {
            // Act
            var result = _sut.IsTransitionAllowed(from, to);

            // Assert
            Assert.True(result);
        }

        //тесты, где переход запрещен (ожидаем false)
        [Theory]
        [InlineData(Status.Closed, Status.New)]
        [InlineData(Status.Closed, Status.InProgress)]
        [InlineData(Status.Cancelled, Status.New)]
        [InlineData(Status.New, Status.Closed)]
        [InlineData(Status.New, Status.New)]
        [InlineData(Status.Resolved, Status.InProgress)]
        public void IsTransitionAllowed_InvalidTransition_ReturnsFalse(Status from, Status to)
        {
            // Act
            var result = _sut.IsTransitionAllowed(from, to);

            // Assert
            Assert.False(result);
        }
    }
}