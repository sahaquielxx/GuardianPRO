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
    /// Логика взаимодействия для VerifyWindow.xaml
    /// </summary>
    public partial class VerifyWindow : Window
    {
        private HttpClient _http = new HttpClient { BaseAddress = new Uri("http://localhost:5000/api/") };
        private RequestDto _req;

        public VerifyWindow(RequestDto req)
        {
            InitializeComponent();
            _req = req;
            TitleText.Text = $"Заявка №{req.Id} от {req.VisitDate}";

            bool isBlacklisted = false;
            foreach (var v in req.Visitors)
            {
                VisitorsList.Items.Add($"{v.Surname} {v.Name} | Паспорт: {v.PassportSeries} {v.PassportNumber}");
                if (v.IsBlacklisted) isBlacklisted = true;
            }

            if (isBlacklisted)
            {
                BlacklistText.Foreground = Brushes.Red;
                BlacklistText.Text = "ВНИМАНИЕ: Посетитель в ЧЕРНОМ СПИСКЕ! Заявка отклонена по 187-ФЗ.";
                ApproveBtn.IsEnabled = false;
                ReasonBox.SelectedIndex = 0;
                AutoReject();
            }
            else
            {
                BlacklistText.Foreground = Brushes.Green;
                BlacklistText.Text = "Проверка пройдена: нарушений по черному списку нет.";
            }
        }

        private async void AutoReject()
        {
            string reason = (ReasonBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";
            await _http.PutAsync($"Requests/{_req.Id}/verify?statusId=3&reason={Uri.EscapeDataString(reason)}", null);
        }

        private async void Approve_Click(object sender, RoutedEventArgs e)
        {
            await _http.PutAsync($"Requests/{_req.Id}/verify?statusId=2", null);
            MessageBox.Show($"Заявка одобрена! Дата: {_req.VisitDate}, время: {TimeBox.Text}");
            Close();
        }

        private async void Reject_Click(object sender, RoutedEventArgs e)
        {
            if (ReasonBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите причину отказа!");
                return;
            }
            string reason = (ReasonBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";
            await _http.PutAsync($"Requests/{_req.Id}/verify?statusId=3&reason={Uri.EscapeDataString(reason)}", null);
            MessageBox.Show("Заявка отклонена!");
            Close();
        }
    }
}