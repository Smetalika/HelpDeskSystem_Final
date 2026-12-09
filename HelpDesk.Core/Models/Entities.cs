using HelpDesk.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core.Models
{
    public class Employee//модель сотрудника по таблице из бд
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int PositionId { get; set; }
        public int DepartmentId { get; set; }
        public bool IsDeleted { get; set; }
    }
    public class Equipment//модель сотрудника по таблице из бд
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public bool IsDeleted { get; set; }
    }
    public class Ticket//модель сотрудника по таблице из бд
    {
        public int Id { get; set; }
        public int AuthorId { get; set; }
        public int EquipmentId { get; set; }
        public int? AssigneeId { get; set; }
        public string Title { get; set; } = string.Empty;//заголовок заявки
        public string? Description { get; set; }
        public Priority Priority { get; set; }//перечисления лежат в файле Enums.cs
        public Status Status { get; set; }//перечисления лежат в файле Enums.cs
        public DateTimeOffset CreatedAt { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string EquipmentName { get; set; } = string.Empty;
        public string AssigneeName { get; set; } = string.Empty;
        public List<StatusHistory> StatusHistory { get; set; } = new();//Список истории изменения статусов для этой заявки
        //вычисляемое свойство
        //Оно не хранится в базе данных, каждый раз, когда программа
        //хочет показать «Дедлайн» оно автоматически создает
        //SlaCalculator и считает срок 
        public DateTimeOffset SlaDeadline
        {
            get
            {
                var calculator = new SlaCalculator();
                return calculator.CalculateSlaDeadline(CreatedAt, Priority);
            }
        }
    }

    public class StatusHistory//модель записи истории
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public Status? FromStatus { get; set; }
        public Status ToStatus { get; set; }
        public DateTimeOffset ChangedAt { get; set; }
        public int ChangedBy { get; set; }
    }
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class Position
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
