using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GuardianPRO.Api.Models;

public partial class GuardianProContext : DbContext
{
    public GuardianProContext()
    {
    }

    public GuardianProContext(DbContextOptions<GuardianProContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Request> Requests { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server= DESKTOP-NGTS65Q\\SQLEXPRESS;Database=GuardianPRO;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3213E83FDFBCDEBB");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Employee__3213E83FF05DFCDE");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.IdDepartment).HasColumnName("idDepartment");
            entity.Property(e => e.IdSection).HasColumnName("idSection");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Patronymic)
                .HasMaxLength(100)
                .HasColumnName("patronymic");
            entity.Property(e => e.Surname)
                .HasMaxLength(100)
                .HasColumnName("surname");

            entity.HasOne(d => d.IdDepartmentNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.IdDepartment)
                .HasConstraintName("FK__Employees__idDep__4F7CD00D");

            entity.HasOne(d => d.IdSectionNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.IdSection)
                .HasConstraintName("FK__Employees__idSec__5070F446");
        });

        modelBuilder.Entity<Request>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Requests__3213E83F0DA18B6F");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DeptEntryTime)
                .HasColumnType("datetime")
                .HasColumnName("deptEntryTime");
            entity.Property(e => e.DeptExitTime)
                .HasColumnType("datetime")
                .HasColumnName("deptExitTime");
            entity.Property(e => e.EntryTime)
                .HasColumnType("datetime")
                .HasColumnName("entryTime");
            entity.Property(e => e.ExitTime)
                .HasColumnType("datetime")
                .HasColumnName("exitTime");
            entity.Property(e => e.IdEmployee).HasColumnName("idEmployee");
            entity.Property(e => e.IdStatus)
                .HasDefaultValue(1)
                .HasColumnName("idStatus");
            entity.Property(e => e.Purpose)
                .HasMaxLength(500)
                .HasColumnName("purpose");
            entity.Property(e => e.RejectionReason)
                .HasMaxLength(500)
                .HasColumnName("rejectionReason");
            entity.Property(e => e.RequestType)
                .HasMaxLength(20)
                .HasColumnName("requestType");
            entity.Property(e => e.VisitDate).HasColumnName("visitDate");

            entity.HasOne(d => d.IdEmployeeNavigation).WithMany(p => p.Requests)
                .HasForeignKey(d => d.IdEmployee)
                .HasConstraintName("FK__Requests__idEmpl__5441852A");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.Requests)
                .HasForeignKey(d => d.IdStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Requests__idStat__5535A963");
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sections__3213E83FA51416E0");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Statuses__3213E83FFDFA5816");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3213E83FF6E8BE6F");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Birth).HasColumnName("birth");
            entity.Property(e => e.BlacklistReason).HasColumnName("blacklistReason");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.IdRequest).HasColumnName("idRequest");
            entity.Property(e => e.IsBlacklisted).HasColumnName("isBlacklisted");
            entity.Property(e => e.Login)
                .HasMaxLength(100)
                .HasColumnName("login");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Note)
                .HasMaxLength(500)
                .HasColumnName("note");
            entity.Property(e => e.Organization)
                .HasMaxLength(200)
                .HasColumnName("organization");
            entity.Property(e => e.PassportNumber)
                .HasMaxLength(6)
                .HasColumnName("passportNumber");
            entity.Property(e => e.PassportScanPath)
                .HasMaxLength(500)
                .HasColumnName("passportScanPath");
            entity.Property(e => e.PassportSeries)
                .HasMaxLength(4)
                .HasColumnName("passportSeries");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("passwordHash");
            entity.Property(e => e.Patronymic)
                .HasMaxLength(100)
                .HasColumnName("patronymic");
            entity.Property(e => e.Phone)
                .HasMaxLength(25)
                .HasColumnName("phone");
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(500)
                .HasColumnName("photoPath");
            entity.Property(e => e.Surname)
                .HasMaxLength(100)
                .HasColumnName("surname");

            entity.HasOne(d => d.IdRequestNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRequest)
                .HasConstraintName("FK__Users__idRequest__5AEE82B9");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
