using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuranCenters.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<User> Users => Set<User>();
    public DbSet<QuranCenter> QuranCenters => Set<QuranCenter>();
    public DbSet<Circle> Circles => Set<Circle>();
}

[Table("branches")]
public class Branch
{
    [Key]
    [Column("branch_code")]
    public string BranchCode { get; set; } = null!;

    [Column("branch_name")]
    public string BranchName { get; set; } = null!;

    [Column("city")]
    public string? City { get; set; }

    [Column("address")]
    public string? Address { get; set; }

    [Column("phone")]
    public string? Phone { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }
}

[Table("users")]
public class User
{
    [Key]
    [Column("user_code")]
    public string UserCode { get; set; } = null!;

    [Column("branch_code")]
    public string BranchCode { get; set; } = null!;

    [Column("full_name")]
    public string FullName { get; set; } = null!;

    [Column("phone")]
    public string? Phone { get; set; }

    [Column("email")]
    public string? Email { get; set; }

    [Column("password_hash")]
    public string PasswordHash { get; set; } = null!;

    [Column("role")]
    public string Role { get; set; } = null!;

    [Column("attendance_mode")]
    public string AttendanceMode { get; set; } = null!;

    [Column("is_active")]
    public bool IsActive { get; set; }
}

[Table("quran_centers")]
public class QuranCenter
{
    [Key]
    [Column("center_code")]
    public string CenterCode { get; set; } = null!;

    [Column("branch_code")]
    public string BranchCode { get; set; } = null!;

    [Column("center_name")]
    public string CenterName { get; set; } = null!;

    [Column("latitude")]
    public decimal? Latitude { get; set; }

    [Column("longitude")]
    public decimal? Longitude { get; set; }

    [Column("allowed_radius_meters")]
    public int AllowedRadiusMeters { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }
}

[Table("circles")]
public class Circle
{
    [Key]
    [Column("circle_code")]
    public string CircleCode { get; set; } = null!;

    [Column("center_code")]
    public string CenterCode { get; set; } = null!;

    [Column("teacher_code")]
    public string? TeacherCode { get; set; }

    [Column("circle_name")]
    public string CircleName { get; set; } = null!;

    [Column("gender_type")]
    public string GenderType { get; set; } = null!;

    [Column("shift_or_distinction")]
    public string? ShiftOrDistinction { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }
}