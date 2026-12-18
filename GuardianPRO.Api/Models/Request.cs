using System;
using System.Collections.Generic;

namespace GuardianPRO.Api.Models;

public partial class Request
{
    public int Id { get; set; }

    public DateOnly VisitDate { get; set; }

    public int? IdEmployee { get; set; }

    public string RequestType { get; set; } = null!;

    public string? Purpose { get; set; }

    public int IdStatus { get; set; }

    public string? RejectionReason { get; set; }

    public DateTime? EntryTime { get; set; }

    public DateTime? ExitTime { get; set; }

    public DateTime? DeptEntryTime { get; set; }

    public DateTime? DeptExitTime { get; set; }

    public virtual Employee? IdEmployeeNavigation { get; set; }

    public virtual Status IdStatusNavigation { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
