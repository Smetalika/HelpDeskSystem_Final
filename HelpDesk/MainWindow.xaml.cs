using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;
using HelpDesk.Core.Services;
using System;
using System.Linq;
using System.Windows;

namespace HelpDesk
{
    public partial class MainWindow : Window
    {
        private readonly ITicketRepository _ticketRepo;
        private readonly TicketService _ticketService;
        private readonly IEmployeeRepository _employeeRepo; 
        private readonly IEquipmentRepository _equipmentRepo;

        public MainWindow(ITicketRepository ticketRepo, TicketService ticketService, IEmployeeRepository employeeRepo, IEquipmentRepository equipmentRepo)
        {
            InitializeComponent();
            _ticketRepo = ticketRepo;
            _ticketService = ticketService;
            _employeeRepo = employeeRepo;
            _equipmentRepo = equipmentRepo;

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadTicketsAsync();

            try
            {
                CmbAuthor.ItemsSource = await _employeeRepo.GetAllAsync();
                CmbEquipment.ItemsSource = await _equipmentRepo.GetAllAsync();

                if (CmbAuthor.Items.Count > 0)
                {
                    CmbAuthor.SelectedIndex = 0;
                }

                if (CmbEquipment.Items.Count > 0)
                {
                    CmbEquipment.SelectedIndex = 0;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task LoadTicketsAsync()
        {
            try
            {
                StatusText.Text = "Загрузка...";
                var tickets = (await _ticketRepo.GetAllAsync()).ToList();
                TicketsGrid.ItemsSource = tickets;
                StatusText.Text = $"Загружено заявок: {tickets.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadTicketsAsync();
        }

        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CmbAuthor.SelectedItem is not Employee selectedAuthor)
                {
                    MessageBox.Show("Выберите автора заявки!");
                    return;
                }
                if (CmbEquipment.SelectedItem is not Equipment selectedEquipment)
                {
                    MessageBox.Show("Выберите оборудование!");
                    return;
                }

                Priority selectedPriority = Priority.Normal;
                if (CmbPriority.SelectedItem is System.Windows.Controls.ComboBoxItem item)
                {
                    Enum.TryParse(item.Content.ToString(), out selectedPriority);
                }

                var newTicket = new Ticket
                {
                    AuthorId = selectedAuthor.Id,          
                    EquipmentId = selectedEquipment.Id,     
                    Title = TxtTitle.Text,
                    Description = TxtDescription.Text,
                    Priority = selectedPriority
                };

                await _ticketService.CreateTicketAsync(newTicket);
                await LoadTicketsAsync();
                MessageBox.Show("Заявка успешно создана!");

                TxtTitle.Text = "";
                TxtDescription.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void BtnChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (TicketsGrid.SelectedItem is not Ticket selectedTicket)
            {
                MessageBox.Show("Выберите заявку в таблице!");
                return;
            }

            if (CmbStatus.SelectedItem is not System.Windows.Controls.ComboBoxItem statusItem)
            {
                MessageBox.Show("Выберите новый статус из списка!");
                return;
            }

            try
            {
                Enum.TryParse(statusItem.Content.ToString(), out Status newStatus);
                await _ticketService.ChangeStatusAsync(selectedTicket.Id, newStatus, 1);
                await LoadTicketsAsync();
                MessageBox.Show($"Статус заявки изменен на {newStatus}!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка смены статуса: {ex.Message}");
            }
        }
        private async void BtnShowHistory_Click(object sender, RoutedEventArgs e)
        {
            if (TicketsGrid.SelectedItem is not Ticket selectedTicket)
            {
                MessageBox.Show("Выберите заявку в таблице!");
                return;
            }

            try
            {
                var history = await _ticketRepo.GetStatusHistoryAsync(selectedTicket.Id);

                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"История изменений заявки #{selectedTicket.Id} ({selectedTicket.Title}):\n");

                if (!history.Any())
                {
                    sb.AppendLine("История пуста.");
                }
                else
                {
                    foreach (var item in history)
                    {
                        string from = item.FromStatus?.ToString() ?? "Создана";
                        sb.AppendLine($"{item.ChangedAt:dd.MM.yyyy HH:mm} : {from} -> {item.ToStatus} (Сотрудник ID: {item.ChangedBy})");
                    }
                }

                MessageBox.Show(sb.ToString(), "История заявки", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории: {ex.Message}");
            }
        }
        private async void BtnOverdue_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusText.Text = "Поиск просроченных...";
                var overdue = (await _ticketRepo.GetOverdueTicketsAsync()).ToList();
                TicketsGrid.ItemsSource = overdue;
                StatusText.Text = $"Просроченных заявок: {overdue.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}