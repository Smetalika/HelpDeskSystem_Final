using System;
using HelpDesk.Core.Models;
using HelpDesk.Core.Services;
using Xunit;

namespace HelpDesk.Tests.Unit
{
    public class SlaCalculatorTests
    {
        //создаем экземпляр калькулятора для всех тестов
        private readonly SlaCalculator _sut = new();

        //тесты для всех известных приоритетов 
        [Theory]
        [InlineData(Priority.Low, 72)]
        [InlineData(Priority.Normal, 24)]
        [InlineData(Priority.High, 8)]
        [InlineData(Priority.Critical, 4)]
        public void CalculateSlaDeadline_KnownPriority_ReturnsCreatedAtPlusExpectedHours(Priority priority, int expectedHours)
        {
            // Arrange
            var createdAt = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);

            // Act
            var deadline = _sut.CalculateSlaDeadline(createdAt, priority);

            // Assert
            Assert.Equal(createdAt.AddHours(expectedHours), deadline);
        }

        //тест на неизвестный приоритет (должно быть исключение)
        [Fact]
        public void CalculateSlaDeadline_UnknownPriority_ThrowsArgumentOutOfRange()
        {
            // Arrange
            var createdAt = DateTimeOffset.UtcNow;

            // Act
            Action act = () => _sut.CalculateSlaDeadline(createdAt, (Priority)999);

            // Assert
            Assert.Throws<ArgumentOutOfRangeException>(act);
        }
    }
}