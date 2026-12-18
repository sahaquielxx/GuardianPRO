using Microsoft.VisualBasic;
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

namespace GuardianPRO.Department
{
    /// <summary>
    /// Логика взаимодействия для DepartWindow.xaml
    /// </summary>
    public partial class DepartWindow : Window
    {
        private HttpClient _http = new HttpClient { BaseAddress = new Uri("http://localhost:5000/api/") };
        private DeptEmployeeDto _emp;
        private List<RequestDto> _deptRequests = new();

        public DepartWindow(DeptEmployeeDto emp)
        {
            InitializeComponent();
            _emp = emp;
            UserText.Text = $"Подразделение: {emp.DepartmentName} | Сотрудник: {emp.Surname} {emp.Name}";
            LoadData();
        }

        private async void LoadData()
        {
            var list = await _http.GetFromJsonAsync<List<RequestDto>>("Requests");
            if (list != null)
            {
                // проверка одобрено+подразделение 
                _deptRequests = list.Where(r =>
                    r.Status.Trim().Equals("Одобрена", StringComparison.OrdinalIgnoreCase) &&
                    r.DepartmentId == _emp.IdDepartment
                ).ToList();

                ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            if (RequestsGrid == null) return;

            if (DateFilter.SelectedDate.HasValue)
            {
                string dateStr = DateFilter.SelectedDate.Value.ToString("yyyy-MM-dd");
                RequestsGrid.ItemsSource = _deptRequests.Where(r => r.VisitDate == dateStr).ToList();
            }
            else
            {
                RequestsGrid.ItemsSource = _deptRequests;
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => LoadData();
        private void DateFilter_Changed(object sender, SelectionChangedEventArgs e) => ApplyFilter();
        private void ClearFilter_Click(object sender, RoutedEventArgs e) => DateFilter.SelectedDate = null;

        private async void DeptEntry_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsGrid.SelectedItem is not RequestDto selected)
            {
                MessageBox.Show("Выберите заявку в таблице!");
                return;
            }

            var res = await _http.PutAsync($"Requests/{selected.Id}/dept-access?isEntry=true&maxMinutes={selected.MaxTravelMinutes}", null);
            string text = await res.Content.ReadAsStringAsync();
            MessageBox.Show(text);
            LoadData();
        }

        private async void DeptExit_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsGrid.SelectedItem is not RequestDto selected)
            {
                MessageBox.Show("Выберите заявку в таблице!");
                return;
            }

            var res = await _http.PutAsync($"Requests/{selected.Id}/dept-access?isEntry=false&maxMinutes={selected.MaxTravelMinutes}", null);
            string text = await res.Content.ReadAsStringAsync();
            MessageBox.Show(text);
            LoadData();
        }

        private async void Blacklist_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsGrid.SelectedItem is not RequestDto selected || selected.Visitors.Count == 0)
            {
                MessageBox.Show("Выберите заявку с посетителем!");
                return;
            }

            var visitor = selected.Visitors[0];
            string reason = Interaction.InputBox($"Укажите причину добавления в черный список для {visitor.Surname} {visitor.Name}:", "Черный список", "");

            if (string.IsNullOrWhiteSpace(reason)) return;

            var res = await _http.PutAsync($"Requests/blacklist/{visitor.Id}?reason={Uri.EscapeDataString(reason)}", null);
            MessageBox.Show(await res.Content.ReadAsStringAsync());
            LoadData();
        }
    }

    public class RequestDto
    {
        public int Id { get; set; }
        public string VisitDate { get; set; } = "";
        public string RequestType { get; set; } = "";
        public string Status { get; set; } = "";
        public int? DepartmentId { get; set; }
        public int MaxTravelMinutes { get; set; }
        public DateTime? EntryTime { get; set; }
        public DateTime? DeptEntryTime { get; set; }
        public DateTime? DeptExitTime { get; set; }
        public List<VisitorDto> Visitors { get; set; } = new();

        public string VisitorInfo => Visitors.Count > 0
            ? $"{Visitors[0].Surname} {Visitors[0].Name}"
            : "Нет данных";
    }

    public class VisitorDto
    {
        public int Id { get; set; }
        public string Surname { get; set; } = "";
        public string Name { get; set; } = "";
    }
}