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

namespace GuardianPRO.GeneralSection
{
    /// <summary>
    /// Логика взаимодействия для RequestsWindow.xaml
    /// </summary>
    public partial class RequestsWindow : Window
    {
        private HttpClient _http = new HttpClient { BaseAddress = new Uri("http://localhost:5000/api/") };
        private List<RequestDto> _allRequests = new();

        public RequestsWindow(EmployeeDto emp)
        {
            InitializeComponent();
            UserText.Text = $"Сотрудник общего отдела: {emp.Surname} {emp.Name}";
            LoadData();
        }

        private async void LoadData()
        {
            var list = await _http.GetFromJsonAsync<List<RequestDto>>("Requests");
            if (list != null)
            {
                _allRequests = list;
                ApplyFilters();
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => LoadData();
        private void Filter_Changed(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void ApplyFilters()
        {
            if (RequestsGrid == null) return;

            string type = (TypeBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Все";
            string status = (StatusBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Все";

            RequestsGrid.ItemsSource = _allRequests.Where(r =>
                (type == "Все" || r.RequestType == type) &&
                (status == "Все" || r.Status == status)
            ).ToList();
        }

        private void RequestsGrid_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (RequestsGrid.SelectedItem is RequestDto selected)
            {
                new VerifyWindow(selected).ShowDialog();
                LoadData();
            }
        }
    }

    public class RequestDto
    {
        public int Id { get; set; }
        public string VisitDate { get; set; } = "";
        public string RequestType { get; set; } = "";
        public string Purpose { get; set; } = "";
        public string Status { get; set; } = "";
        public string? RejectionReason { get; set; }
        public string Employee { get; set; } = "";
        public List<VisitorDto> Visitors { get; set; } = new();
    }

    public class VisitorDto
    {
        public string Surname { get; set; } = "";
        public string Name { get; set; } = "";
        public string PassportSeries { get; set; } = "";
        public string PassportNumber { get; set; } = "";
        public bool IsBlacklisted { get; set; }
    }
}