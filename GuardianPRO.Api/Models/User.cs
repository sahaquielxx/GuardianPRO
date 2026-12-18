using System;
using System.Collections.Generic;

namespace GuardianPRO.Api.Models;

public partial class User
{
    public int Id { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Patronymic { get; set; }

    public string? Phone { get; set; }

    public string Email { get; set; } = null!;

    public DateOnly Birth { get; set; }

    public string PassportSeries { get; set; } = null!;

    public string PassportNumber { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int? IdRequest { get; set; }

    public string? Organization { get; set; }

    public string? Note { get; set; }

    public string? PhotoPath { get; set; }

    public string? PassportScanPath { get; set; }

    public bool IsBlacklisted { get; set; }

    public string? BlacklistReason { get; set; }

    public virtual Request? IdRequestNavigation { get; set; }
}
