using HelpDesk.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int PositionId { get; set; }
        public int DepartmentId { get; set; }
        public bool IsDeleted { get; set; }
    }
    public class Equipment
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public bool IsDeleted { get; set; }
    }
    public class Ticket
    {
        public int Id { get; set; }
        public int AuthorId { get; set; }
        public int EquipmentId { get; set; }
        public int? AssigneeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Priority Priority { get; set; }
        public Status Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public List<StatusHistory> StatusHistory { get; set; } = new();
        public DateTimeOffset SlaDeadline
        {
            get
            {
                var calculator = new SlaCalculator();
                return calculator.CalculateSlaDeadline(CreatedAt, Priority);
            }
        }
    }

    public class StatusHistory
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public Status? FromStatus { get; set; }
        public Status ToStatus { get; set; }
        public DateTimeOffset ChangedAt { get; set; }
        public int ChangedBy { get; set; }
    }
}
