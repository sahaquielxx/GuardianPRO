using System.Net.Http.Json;

namespace GuardianPRO.Mobile
{
    public partial class MainPage : ContentPage
    {
        private HttpClient _http = new HttpClient { BaseAddress = new Uri("http://localhost:5000/api/") };
        private List<MobileRequestDto> _approvedList = new();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Login_Clicked(object sender, EventArgs e)
        {
            if (!int.TryParse(CodeEntry.Text, out int code))
            {
                await DisplayAlert("Ошибка", "Введите числовой код сотрудника", "ОК");
                return;
            }

            var response = await _http.PostAsync($"Auth/employee-login?code={code}&sectionId=2", null);
            if (!response.IsSuccessStatusCode)
            {
                await DisplayAlert("Ошибка", "Неверный код или нет доступа к терминалу охраны", "ОК");
                return;
            }

            var emp = await response.Content.ReadFromJsonAsync<EmpDto>();
            GuardNameLabel.Text = $"Охрана: {emp?.Surname} {emp?.Name}";

            LoginBlock.IsVisible = false;
            WorkBlock.IsVisible = true;
            LoadRequests();
        }

        private async void LoadRequests()
        {
            var all = await _http.GetFromJsonAsync<List<MobileRequestDto>>("Requests");
            if (all != null)
            {
                _approvedList = all.Where(r => r.Status.Trim().Equals("Одобрена", StringComparison.OrdinalIgnoreCase)).ToList();
                ApplySearch();
            }
        }

        private void Refresh_Clicked(object sender, EventArgs e) => LoadRequests();
        private void Search_TextChanged(object sender, TextChangedEventArgs e) => ApplySearch();

        private void ApplySearch()
        {
            string q = SearchEntry.Text?.Trim().ToLower() ?? "";
            RequestsList.ItemsSource = _approvedList
                .Where(r => string.IsNullOrEmpty(q) || r.VisitorInfo.ToLower().Contains(q))
                .ToList();
        }

        private async void Entry_Clicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var req = (MobileRequestDto)btn.BindingContext;

            var res = await _http.PutAsync($"Requests/{req.Id}/access?isEntry=true", null);
            if (res.IsSuccessStatusCode)
            {
                Console.Beep(800, 400);
                await DisplayAlert("Успех", "Вход разрешен!", "ОК");
                LoadRequests();
            }
        }

        private async void Exit_Clicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var req = (MobileRequestDto)btn.BindingContext;

            var res = await _http.PutAsync($"Requests/{req.Id}/access?isEntry=false", null);
            if (!res.IsSuccessStatusCode)
            {
                await DisplayAlert("Внимание", await res.Content.ReadAsStringAsync(), "ОК");
                return;
            }

            await DisplayAlert("Успех", "Убытие зафиксировано!", "ОК");
            LoadRequests();
        }
    }

    public class EmpDto { public string Surname { get; set; } = ""; public string Name { get; set; } = ""; }

    public class MobileRequestDto
    {
        public int Id { get; set; }
        public string VisitDate { get; set; } = "";
        public string RequestType { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime? EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
        public List<VisitorDto> Visitors { get; set; } = new();

        public string TitleText => $"Заявка №{Id} | {VisitDate} ({RequestType})";
        public string VisitorInfo => Visitors.Count > 0
            ? $"{Visitors[0].Surname} {Visitors[0].Name} ({Visitors[0].PassportSeries} {Visitors[0].PassportNumber})"
            : "Посетитель не указан";
        public string TimeInfo => $"Вход: {(EntryTime?.ToString("HH:mm") ?? "—")} | Выход: {(ExitTime?.ToString("HH:mm") ?? "—")}";
    }

    public class VisitorDto
    {
        public string Surname { get; set; } = "";
        public string Name { get; set; } = "";
        public string PassportSeries { get; set; } = "";
        public string PassportNumber { get; set; } = "";
    }
}
