using GuardianPRO.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GuardianPRO.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestsController : ControllerBase
    {
        private readonly GuardianProContext _db;

        public RequestsController(GuardianProContext db)
        {
            _db = db;
        }

        // посмотреть все заявки
        [HttpGet]
        public IActionResult GetAllRequests()
        {
            var list = _db.Requests
                .Include(r => r.IdEmployeeNavigation)
                .ThenInclude(e => e!.IdDepartmentNavigation)
                .Include(r => r.IdStatusNavigation)
                .Select(r => new
                {
                    r.Id,
                    r.VisitDate,
                    r.RequestType,
                    r.Purpose,
                    Status = r.IdStatusNavigation.Name,
                    r.RejectionReason,
                    r.EntryTime,
                    r.ExitTime,
                    r.DeptEntryTime,
                    r.DeptExitTime,
                    DepartmentId = r.IdEmployeeNavigation != null ? r.IdEmployeeNavigation.IdDepartment : null,
                    MaxTravelMinutes = 15,
                    Employee = r.IdEmployeeNavigation != null
                        ? $"{r.IdEmployeeNavigation.Surname} {r.IdEmployeeNavigation.Name}"
                        : "Не указан",
                    Visitors = _db.Users.Where(u => u.IdRequest == r.Id).Select(u => new
                    {
                        u.Id,
                        u.Surname,
                        u.Name,
                        u.Patronymic,
                        u.PassportSeries,
                        u.PassportNumber,
                        u.IsBlacklisted
                    }).ToList()
                })
                .ToList();

            return Ok(list);
        }

        // посмотреть заявки конкретного пользователя
        [HttpGet("user/{userId}")]
        public IActionResult GetUserRequests(int userId)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null || user.IdRequest == null)
                return Ok(new List<object>());

            var req = _db.Requests
                .Include(r => r.IdStatusNavigation)
                .Where(r => r.Id == user.IdRequest)
                .Select(r => new
                {
                    r.Id,
                    r.VisitDate,
                    r.RequestType,
                    r.Purpose,
                    Status = r.IdStatusNavigation.Name,
                    r.RejectionReason
                })
                .ToList();

            return Ok(req);
        }

        // оформить личную заявку
        [HttpPost("personal")]
        public IActionResult CreatePersonalRequest(
            DateOnly visitDate, int employeeId, string purpose,
            string surname, string name, string? patronymic, string? phone,
            string email, DateOnly birth, string passportSeries, string passportNumber,
            string? organization, string? note)
        {
            // проверка возраста (не моложе 16)
            if (birth > DateOnly.FromDateTime(DateTime.Today.AddYears(-16)))
                return BadRequest("Посетитель должен быть не моложе 16 лет");

            // создаем заявку со статусом 1 (проверка)
            var request = new Request
            {
                VisitDate = visitDate,
                IdEmployee = employeeId,
                RequestType = "Личная",
                Purpose = purpose,
                IdStatus = 1
            };
            _db.Requests.Add(request);
            _db.SaveChanges();

            // создаем посетителя к этой заявке
            var visitor = new User
            {
                Surname = surname,
                Name = name,
                Patronymic = patronymic,
                Phone = phone,
                Email = email,
                Birth = birth,
                PassportSeries = passportSeries,
                PassportNumber = passportNumber,
                Login = email,
                PasswordHash = "guest",
                Organization = organization,
                Note = note,
                IdRequest = request.Id
            };
            _db.Users.Add(visitor);
            _db.SaveChanges();

            return Ok(new { Message = "Заявка успешно оформлена", RequestId = request.Id });
        }

        // изменить статус заявки
        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, int statusId, string? rejectionReason)
        {
            var request = _db.Requests.FirstOrDefault(r => r.Id == id);
            if (request == null)
                return NotFound("Заявка не найдена");

            request.IdStatus = statusId;
            request.RejectionReason = rejectionReason;
            _db.SaveChanges();

            return Ok(request);
        }
        // проверка и смена статуса заявки (общий отдел)
        [HttpPut("{id}/verify")]
        public IActionResult VerifyRequest(int id, int statusId, string? reason)
        {
            var req = _db.Requests.FirstOrDefault(r => r.Id == id);
            if (req == null) return NotFound("Заявка не найдена");

            req.IdStatus = statusId; // 2 = одобрена, 3 = не одобрена
            req.RejectionReason = reason;

            // отказ по 194-ФЗ (недостоверные данные) — проверяем повторное нарушение для черного списка
            if (statusId == 3 && reason != null && reason.Contains("194-ФЗ"))
            {
                var visitors = _db.Users.Where(u => u.IdRequest == id).ToList();
                foreach (var v in visitors)
                {
                    int count = _db.Users.Count(u => u.PassportSeries == v.PassportSeries
                                                  && u.PassportNumber == v.PassportNumber
                                                  && u.IdRequestNavigation.IdStatus == 3);
                    if (count >= 1) // 2-й раз -> в черный список
                        v.IsBlacklisted = true;
                }
            }

            _db.SaveChanges();
            return Ok("Статус заявки обновлен");
        }

        // фиксация входа и выхода (охрана)
        [HttpPut("{id}/access")]
        public IActionResult RegisterAccess(int id, bool isEntry)
        {
            var req = _db.Requests.FirstOrDefault(r => r.Id == id);
            if (req == null) return NotFound("Заявка не найдена");

            if (isEntry)
            {
                req.EntryTime = DateTime.Now;
            }
            else
            {
                // охрана не может закрыть визит, пока подразделение не отметило окончание посещения
                if (req.DeptExitTime == null)
                    return BadRequest("Ошибка: сотрудник подразделения еще не отметил окончание посещения!");

                req.ExitTime = DateTime.Now;
            }

            _db.SaveChanges();
            return Ok();
        }

        // фиксация входа и выхода в подразделении
        [HttpPut("{id}/dept-access")]
        public IActionResult RegisterDeptAccess(int id, bool isEntry, int maxMinutes)
        {
            var req = _db.Requests.FirstOrDefault(r => r.Id == id);
            if (req == null) return NotFound("Заявка не найдена");

            if (isEntry)
            {
                // нельзя отметить вход в подразделение, если охрана не пустила на проходной
                if (req.EntryTime == null)
                    return BadRequest("Ошибка: сотрудник охраны еще не разрешил доступ на проходной!");

                req.DeptEntryTime = DateTime.Now;

                // проверка превышения времени перемещения от проходной до подразделения
                double minutesPassed = (req.DeptEntryTime.Value - req.EntryTime.Value).TotalMinutes;
                if (minutesPassed > maxMinutes)
                    return Ok($"ВНИМАНИЕ! Превышено время перемещения от проходной ({Math.Round(minutesPassed)} мин вместо {maxMinutes} мин). Оповещение отправлено!");
            }
            else
            {
                if (req.DeptEntryTime == null)
                    return BadRequest("Сначала зафиксируйте время прихода в подразделение!");

                req.DeptExitTime = DateTime.Now;
            }

            _db.SaveChanges();
            return Ok("Время успешно зафиксировано!");
        }

        // добавление посетителя в черный список из терминала подразделения
        [HttpPut("blacklist/{userId}")]
        public IActionResult AddToBlacklist(int userId, string reason)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound("Посетитель не найден");

            user.IsBlacklisted = true;
            user.BlacklistReason = reason;
            _db.SaveChanges();

            return Ok("Посетитель добавлен в черный список!");
        }
    }
}
