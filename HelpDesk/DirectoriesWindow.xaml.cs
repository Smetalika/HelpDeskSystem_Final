using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;
using HelpDesk.Core.Services;
using HelpDesk.Data.Repositories;
using System.Collections.Generic;
using System.Windows;

namespace HelpDesk
{
    public partial class DirectoriesWindow : Window
    {
        private readonly IEmployeeRepository _employeeRepo;
        private readonly IEquipmentRepository _equipmentRepo;
        private readonly TicketService _ticketService;
        private readonly DirectoryRepository _dirRepo;

        //конструктор, сюда DI передает репозитории
        public DirectoriesWindow(IEmployeeRepository employeeRepo, IEquipmentRepository equipmentRepo, TicketService ticketService, DirectoryRepository dirRepo)
        {
            InitializeComponent();
            _employeeRepo = employeeRepo;
            _equipmentRepo = equipmentRepo;
            _ticketService = ticketService;
            _dirRepo = dirRepo;
            LoadData();
        }

        //метод для обновления таблиц и списков
        private async void LoadData()
        {
            //загружаем сотрудников в таблицу
            var employees = await _employeeRepo.GetAllAsync();
            GridEmployees.ItemsSource = employees;
            //загружаем оборудование в таблицу
            var equipment = await _equipmentRepo.GetAllAsync();
            GridEquipment.ItemsSource = equipment;
            //загружаем отделы
            var depts = await _dirRepo.GetDepartmentsAsync();
            //для сотрудников
            CmbEmpDept.ItemsSource = depts;
            if (CmbEmpDept.Items.Count > 0)
            {
                CmbEmpDept.SelectedIndex = 0;
            }
            //для оборудования
            CmbEqDept.ItemsSource = depts;
            if (CmbEqDept.Items.Count > 0)
            {
                CmbEqDept.SelectedIndex = 0;
            }
            //загружаем должности
            var positions = await _dirRepo.GetPositionsAsync();
            CmbEmpPos.ItemsSource = positions;
            if (CmbEmpPos.Items.Count > 0)
            {
                CmbEmpPos.SelectedIndex = 0;
            }
        }
        //кнопка добавить сотрудника
        private async void BtnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            //берем выбранный отдел и должность из ComboBox
            var dept = CmbEmpDept.SelectedItem as Department;
            var pos = CmbEmpPos.SelectedItem as Position;

            if (dept == null)
            {
                return;
            }
            if (pos == null)
            {
                return;
            }

            //создаем нового сотрудника
            var emp = new Employee();
            emp.FullName = TxtEmpName.Text;
            emp.DepartmentId = dept.Id;
            emp.PositionId = pos.Id;

            await _employeeRepo.CreateAsync(emp);
            LoadData();
        }

        //кнопка удалить сотрудника
        private async void BtnDeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            //берем выбранного в таблице
            var selected = GridEmployees.SelectedItem as Employee;
            if (selected == null)
            {
                return;
            }

            //вызываем сервис (он проверит наличие незакрытых заявок)
            await _ticketService.SoftDeleteEmployeeAsync(selected.Id);
            LoadData();
        }

        //кнопка добавить оборудование
        private async void BtnAddEquipment_Click(object sender, RoutedEventArgs e)
        {
            //берем выбранный отдел из ComboBox
            var dept = CmbEqDept.SelectedItem as Department;
            if (dept == null)
            {
                return;
            }

            //создаем новое оборудование
            var eq = new Equipment();
            eq.InventoryNumber = TxtEqInv.Text;
            eq.Name = TxtEqName.Text;
            eq.DepartmentId = dept.Id; //берем ID из выпадающего списка

            await _equipmentRepo.CreateAsync(eq);
            LoadData();
        }

        //кнопка удалить оборудование
        private async void BtnDeleteEquipment_Click(object sender, RoutedEventArgs e)
        {
            var selected = GridEquipment.SelectedItem as Equipment;
            if (selected == null)
            {
                return;
            }

            await _equipmentRepo.SoftDeleteAsync(selected.Id);
            LoadData();
        }
    }
}