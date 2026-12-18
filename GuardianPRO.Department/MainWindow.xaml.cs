using System.Net.Http;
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

namespace GuardianPRO.Department;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private HttpClient _http = new HttpClient { BaseAddress = new Uri("http://localhost:5000/api/") };

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(CodeBox.Text, out int code))
        {
            MessageBox.Show("Введите числовой код сотрудника!", "Ошибка");
            return;
        }

        var response = await _http.PostAsync($"Auth/dept-login?code={code}", null);
        if (!response.IsSuccessStatusCode)
        {
            MessageBox.Show("Сотрудник подразделения с таким кодом не найден!", "Ошибка");
            return;
        }

        var emp = await response.Content.ReadFromJsonAsync<DeptEmployeeDto>();
        new DepartWindow(emp!).Show();
        Close();
    }
}

public class DeptEmployeeDto
{
    public string Surname { get; set; } = "";
    public string Name { get; set; } = "";
    public int IdDepartment { get; set; }
    public string DepartmentName { get; set; } = "";
}
