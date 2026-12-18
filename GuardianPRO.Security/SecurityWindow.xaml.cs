using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace GuardianPRO.Security
{
    /// <summary>
    /// Логика взаимодействия для SecurityWindow.xaml
    /// </summary>
    public partial class SecurityWindow : Window
    {
        private HttpClient _http = new HttpClient { BaseAddress = new Uri("http://localhost:5000/api/") };
        private List<RequestDto> _approvedRequests = new();

        public SecurityWindow(EmployeeDto emp)
        {
            InitializeComponent();
            UserText.Text = $"Сотрудник охраны: {emp.Surname} {emp.Name}";
            LoadData();
        }

        private async void LoadData()
        {
            var list = await _http.GetFromJsonAsync<List<RequestDto>>("Requests");
            if (list != null)
            {
                // только ОДОБРЕННЫЕ заявки
                _approvedRequests = list.Where(r => r.Status.Trim().Equals("Одобрена", StringComparison.OrdinalIgnoreCase)).ToList();
                ApplyFilters();
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => LoadData();
        private void Filter_Changed(object sender, EventArgs e) => ApplyFilters();

        private void ApplyFilters()
        {
            if (RequestsGrid == null) return;

            string search = SearchBox.Text.Trim().ToLower();
            string type = (TypeBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Все";

            RequestsGrid.ItemsSource = _approvedRequests.Where(r =>
                (type == "Все" || r.RequestType.Trim().Equals(type, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(search) || r.VisitorInfo.ToLower().Contains(search))
            ).ToList();
        }

        // разрешить доступ
        private async void Entry_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsGrid.SelectedItem is not RequestDto selected)
            {
                MessageBox.Show("Выберите заявку в таблице!");
                return;
            }

            await _http.PutAsync($"Requests/{selected.Id}/access?isEntry=true", null);
            MessageBox.Show("Доступ разрешен! Время входа зафиксировано.");
            LoadData();
        }

        // зафиксировать выход
        private async void Exit_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsGrid.SelectedItem is not RequestDto selected)
            {
                MessageBox.Show("Выберите заявку в таблице!");
                return;
            }

            await _http.PutAsync($"Requests/{selected.Id}/access?isEntry=false", null);
            MessageBox.Show("Убытие зафиксировано!");
            LoadData();
        }
    }

    public class RequestDto
    {
        public int Id { get; set; }
        public string VisitDate { get; set; } = "";
        public string RequestType { get; set; } = "";
        public string Status { get; set; } = "";
        public string Employee { get; set; } = "";
        public DateTime? EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
        public List<VisitorDto> Visitors { get; set; } = new();

        // фио и паспорт для таблицы и поиска
        public string VisitorInfo => Visitors.Count > 0
            ? $"{Visitors[0].Surname} {Visitors[0].Name} ({Visitors[0].PassportSeries} {Visitors[0].PassportNumber})"
            : "Нет данных";
    }

    public class VisitorDto
    {
        public string Surname { get; set; } = "";
        public string Name { get; set; } = "";
        public string PassportSeries { get; set; } = "";
        public string PassportNumber { get; set; } = "";
    }
}