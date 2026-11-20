using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;
using HelpDesk.Core.Services;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HelpDesk
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private readonly ITicketRepository _ticketRepo;
        private readonly TicketService _ticketService;

        // Конструктор, в который через DI (в App.xaml.cs) передаются репозиторий и сервис
        public MainWindow(ITicketRepository ticketRepo, TicketService ticketService)
        {
            InitializeComponent();
            _ticketRepo = ticketRepo;
            _ticketService = ticketService;

            // При загрузке окна сразу загружаем заявки
            Loaded += MainWindow_Loaded;
        }
        
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadTicketsAsync();
        }

        private async System.Threading.Tasks.Task LoadTicketsAsync()
        {
            try
            {

                StatusText.Text = "Загрузка...";
                var tickets = (await _ticketRepo.GetAllAsync()).ToList();
                var firstTicket = tickets.FirstOrDefault();
                if (firstTicket != null)
                {
                    var fakeAssignee = firstTicket.AssigneeId;
                }
                TicketsGrid.ItemsSource = tickets.ToList();
                StatusText.Text = $"Загружено заявок: {tickets.Count()}";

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
                var newTicket = new Ticket
                {
                    AuthorId = 1,
                    EquipmentId = 1,
                    Title = "Новая заявка (из интерфейса)",
                    Description = "Описание проблемы...",
                    Priority = Priority.Normal
                };

                await _ticketService.CreateTicketAsync(newTicket);
                await LoadTicketsAsync();
                MessageBox.Show("Заявка создана!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания: {ex.Message}");
            }
        }

        private async void BtnChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (TicketsGrid.SelectedItem is not Ticket selectedTicket)
            {
                MessageBox.Show("Выберите заявку в списке!");
                return;
            }

            try
            {
                // Простейшая логика: если New -> InProgress
                if (selectedTicket.Status == Status.New)
                {
                    await _ticketService.ChangeStatusAsync(selectedTicket.Id, Status.InProgress, 1);
                    await LoadTicketsAsync();
                    MessageBox.Show($"Статус заявки {selectedTicket.Id} изменен на InProgress!");
                }
                else
                {
                    MessageBox.Show("Для теста можно менять только New -> InProgress.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка смены статуса: {ex.Message}");
            }
        }
    }
}