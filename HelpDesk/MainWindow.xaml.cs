using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;
using HelpDesk.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HelpDesk
{
    public partial class MainWindow : Window
    {
        private readonly ITicketRepository _ticketRepo;
        private readonly TicketService _ticketService;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly IEquipmentRepository _equipmentRepo;

        //список всех заявок, чтобы фильтровать их в памяти
        private List<Ticket> _allTickets = new List<Ticket>();

        //конструктор, сюда DI передает все нужные репозитории
        public MainWindow(ITicketRepository ticketRepo, TicketService ticketService, IEmployeeRepository employeeRepo, IEquipmentRepository equipmentRepo)
        {
            InitializeComponent();
            _ticketRepo = ticketRepo;
            _ticketService = ticketService;
            _employeeRepo = employeeRepo;
            _equipmentRepo = equipmentRepo;

            //при запуске окна сразу грузим данные
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await RefreshAllDataAsync();
        }

        //метод для обновления всех данных
        private async System.Threading.Tasks.Task RefreshAllDataAsync()
        {
            //автор и оборудование 
            var employees = await _employeeRepo.GetAllAsync();
            CmbAuthor.ItemsSource = employees;
            if (CmbAuthor.Items.Count > 0) CmbAuthor.SelectedIndex = 0;

            var equipment = await _equipmentRepo.GetAllAsync();
            CmbEquipment.ItemsSource = equipment;
            if (CmbEquipment.Items.Count > 0) CmbEquipment.SelectedIndex = 0;

            //исполнители 
            CmbAssignee.ItemsSource = employees;
            if (CmbAssignee.Items.Count > 0) CmbAssignee.SelectedIndex = 0;

            await LoadTicketsAsync();
        }

        private async System.Threading.Tasks.Task LoadTicketsAsync()
        {
            //получаем все заявки и справочники
            _allTickets = (await _ticketRepo.GetAllAsync()).ToList();
            var employees = (await _employeeRepo.GetAllAsync()).ToList();
            var equipment = (await _equipmentRepo.GetAllAsync()).ToList();

            //привязываем имена к заявкам
            foreach (var ticket in _allTickets)
            {
                var author = employees.FirstOrDefault(emp => emp.Id == ticket.AuthorId);
                if (author != null)
                {
                    ticket.AuthorName = author.FullName;
                }
                else
                {
                    ticket.AuthorName = "ID " + ticket.AuthorId;
                }

                var eq = equipment.FirstOrDefault(e => e.Id == ticket.EquipmentId);
                if (eq != null)
                {
                    ticket.EquipmentName = eq.Name;
                }
                else
                {
                    ticket.EquipmentName = "ID " + ticket.EquipmentId;
                }
                if (ticket.AssigneeId != null)
                {
                    var assignee = employees.FirstOrDefault(emp => emp.Id == ticket.AssigneeId);
                    if (assignee != null)
                    {
                        ticket.AssigneeName = assignee.FullName;
                    }
                    else
                    {
                        ticket.AssigneeName = "ID " + ticket.AssigneeId;
                    }
                }
                else
                {
                    ticket.AssigneeName = "Не назначен";
                }
            }

            ApplyFilters();
            StatusText.Text = "Загружено заявок: " + _allTickets.Count;
        }

        //метод для фильтрации таблицы
        private void ApplyFilters()
        {
            var filtered = _allTickets.AsEnumerable();

            //фильтр по статусу
            var statusItem = CmbFilterStatus.SelectedItem as System.Windows.Controls.ComboBoxItem;
            if (statusItem != null)
            {
                string statusText = statusItem.Content.ToString();
                if (statusText != "Все")
                {
                    filtered = filtered.Where(t => t.Status.ToString() == statusText);
                }
            }

            //фильтр по приоритету
            var priorityItem = CmbFilterPriority.SelectedItem as System.Windows.Controls.ComboBoxItem;
            if (priorityItem != null)
            {
                string priorityText = priorityItem.Content.ToString();
                if (priorityText != "Все")
                {
                    filtered = filtered.Where(t => t.Priority.ToString() == priorityText);
                }
            }

            TicketsGrid.ItemsSource = filtered.ToList();
        }

        private void Filter_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (_allTickets != null)
            {
                if (_allTickets.Count > 0)
                {
                    ApplyFilters();
                }
            }
        }

        //кнопка обновить список
        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await RefreshAllDataAsync();
        }

        //кнопка создать заявку
        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            var author = CmbAuthor.SelectedItem as Employee;
            var equipment = CmbEquipment.SelectedItem as Equipment;

            if (author == null)
            {
                return;
            }
            if (equipment == null)
            {
                return;
            }

            var newTicket = new Ticket();
            newTicket.AuthorId = author.Id;
            newTicket.EquipmentId = equipment.Id;
            newTicket.Title = TxtTitle.Text;
            newTicket.Description = TxtDescription.Text;

            var priorityItem = CmbPriority.SelectedItem as ComboBoxItem;
            if (priorityItem != null)
            {
                Priority p;//перечисление из Enums
                if (System.Enum.TryParse(priorityItem.Content.ToString(), out p))//получаем через контент строку типа Low
                {
                    newTicket.Priority = p;
                }
            }

            await _ticketService.CreateTicketAsync(newTicket);
            await LoadTicketsAsync();

            TxtTitle.Text = "";
            TxtDescription.Text = "";
        }

        //кнопка смены статуса
        private async void BtnChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            var selected = TicketsGrid.SelectedItem as Ticket;
            if (selected == null)
            {
                return;
            }

            var statusItem = CmbStatus.SelectedItem as System.Windows.Controls.ComboBoxItem;
            if (statusItem == null)
            {
                return;
            }

            Status newStatus;
            if (System.Enum.TryParse(statusItem.Content.ToString(), out newStatus))
            {
                await _ticketService.ChangeStatusAsync(selected.Id, newStatus, 1);
                await LoadTicketsAsync();
            }
        }

        //кнопка показа истории
        private async void BtnShowHistory_Click(object sender, RoutedEventArgs e)
        {
            var selected = TicketsGrid.SelectedItem as Ticket;
            if (selected == null)
            {
                return;
            }

            var history = await _ticketRepo.GetStatusHistoryAsync(selected.Id);

            string text = "История заявки #" + selected.Id + ":\n\n";
            if (history.Count() == 0)
            {
                text += "История пуста.";
            }
            else
            {
                foreach (var item in history)
                {
                    string from = "Создана";
                    if (item.FromStatus != null)
                    {
                        from = item.FromStatus.ToString();
                    }
                    text += item.ChangedAt.ToString("dd.MM.yyyy HH:mm") + " : " + from + " -> " + item.ToStatus + "\n";
                }
            }

            MessageBox.Show(text);
        }

        //кнопка открытия справочников
        private async void BtnOpenDirectories_Click(object sender, RoutedEventArgs e)
        {
            var dirWindow = App.ServiceProvider.GetService(typeof(DirectoriesWindow)) as DirectoriesWindow;
            if (dirWindow != null)
            {
                dirWindow.ShowDialog();
                await RefreshAllDataAsync();
            }
        }

        //кнопка отчета 
        private async void BtnReport_Click(object sender, RoutedEventArgs e)
        {
            string report = await _ticketService.GetStatisticsAsync();
            MessageBox.Show(report, "Статистика заявок");
        }

        //кнопка просроченные заявки
        private async void BtnOverdue_Click(object sender, RoutedEventArgs e)
        {
            var overdue = await _ticketRepo.GetOverdueTicketsAsync();
            TicketsGrid.ItemsSource = overdue;
            StatusText.Text = "Просроченных заявок: " + overdue.Count();
        }
        //кнопка назначения исполнителя
        private async void BtnAssignExecutor_Click(object sender, RoutedEventArgs e)
        {
            //берем выбранную заявку
            var selected = TicketsGrid.SelectedItem as Ticket;
            if (selected == null)
            {
                MessageBox.Show("Выберите заявку в таблице!");
                return;
            }
            //берем выбранного сотрудника из выпадающего списка 
            var executor = CmbAssignee.SelectedItem as Employee;
            if (executor == null)
            {
                MessageBox.Show("Выберите исполнителя из списка!");
                return;
            }

            await _ticketService.AssignExecutorAsync(selected.Id, executor.Id);
            await LoadTicketsAsync();
            MessageBox.Show("Исполнитель назначен!");
        }
    }
}