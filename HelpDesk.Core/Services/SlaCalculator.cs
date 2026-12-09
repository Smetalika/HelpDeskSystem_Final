using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HelpDesk.Core.Models;

namespace HelpDesk.Core.Services;

public class SlaCalculator
{
    //Метод, который принимает 2 параметра: дата и время создания заявки, приоритет
    //Вохвращает дедлайн
    public DateTimeOffset CalculateSlaDeadline(DateTimeOffset createdAt, Priority priority)
    {
        return priority switch
        {
            Priority.Critical => createdAt.AddHours(4),
            Priority.High => createdAt.AddHours(8),
            Priority.Normal => createdAt.AddHours(24),
            Priority.Low => createdAt.AddHours(72),
            //если в метод передадут приоритет, которого нет в перечислении,
            //метод не сломается молча, а выбросит понятное исключение
            _ => throw new ArgumentOutOfRangeException(nameof(priority), "Неизвестный приоритет")
        };
    }
}