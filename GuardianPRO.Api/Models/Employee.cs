using System;
using System.Collections.Generic;

namespace GuardianPRO.Api.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Patronymic { get; set; }

    public int? IdDepartment { get; set; }

    public int? IdSection { get; set; }

    public int? Code { get; set; }

    public virtual Department? IdDepartmentNavigation { get; set; }

    public virtual Section? IdSectionNavigation { get; set; }

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();
}
