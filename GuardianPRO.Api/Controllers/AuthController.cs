using GuardianPRO.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace GuardianPRO.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly GuardianProContext _db;

        public AuthController(GuardianProContext db)
        {
            _db = db;
        }

        // хэширование пароля в MD5
        private string GetMd5(string text)
        {
            byte[] bytes = MD5.HashData(Encoding.UTF8.GetBytes(text));
            return Convert.ToHexString(bytes).ToLower();
        }

        // вход пользователя
        [HttpPost("login")]
        public IActionResult Login(string login, string password)
        {
            string hash = GetMd5(password);
            var user = _db.Users.FirstOrDefault(u => (u.Login == login || u.Email == login) && u.PasswordHash == hash);

            if (user == null)
                return BadRequest("Неверный логин или пароль");

            return Ok(user);
        }

        // регистрация пользователя
        [HttpPost("register")]
        public IActionResult Register(string surname, string name, string? patronymic, string email, string login, string password, DateOnly birth, string passportSeries, string passportNumber)
        {
            // проверка сложности пароля
            if (password.Length < 8 || !password.Any(char.IsDigit) || !password.Any(char.IsUpper) || !password.Any(char.IsLower) || password.All(char.IsLetterOrDigit))
                return BadRequest("Пароль должен содержать минимум 8 символов, цифру, спецсимвол, заглавную и строчную буквы");

            if (_db.Users.Any(u => u.Login == login || u.Email == email))
                return BadRequest("Пользователь с таким логином или email уже существует");

            var newUser = new User
            {
                Surname = surname,
                Name = name,
                Patronymic = patronymic,
                Email = email,
                Login = login,
                PasswordHash = GetMd5(password),
                Birth = birth,
                PassportSeries = passportSeries,
                PassportNumber = passportNumber
            };

            _db.Users.Add(newUser);
            _db.SaveChanges();

            return Ok(newUser);
        }

        // получить все подразделения
        [HttpGet("departments")]
        public IActionResult GetDepartments()
        {
            return Ok(_db.Departments.ToList());
        }

        // получить сотрудников выбранного подразделения
        [HttpGet("employees")]
        public IActionResult GetEmployees(int departmentId)
        {
            var list = _db.Employees.Where(e => e.IdDepartment == departmentId).ToList();
            return Ok(list);
        }

        // вход сотрудника для wpf
        [HttpPost("employee-login")]
        public IActionResult EmployeeLogin(int code, int sectionId)
        {
            var emp = _db.Employees.FirstOrDefault(e => e.Code == code && e.IdSection == sectionId);
            if (emp == null)
                return BadRequest("Неверный код сотрудника или нет доступа к этому терминалу");

            return Ok(emp);
        }

        // вход сотрудника подразделения
        [HttpPost("dept-login")]
        public IActionResult DepartmentLogin(int code)
        {
            var emp = _db.Employees
                .Include(e => e.IdDepartmentNavigation)
                .FirstOrDefault(e => e.Code == code && e.IdDepartment != null);

            if (emp == null)
                return BadRequest("Сотрудник подразделения не найден");

            return Ok(new
            {
                emp.Id,
                emp.Surname,
                emp.Name,
                emp.IdDepartment,
                DepartmentName = emp.IdDepartmentNavigation?.Name ?? ""
            });
        }
    }
}
