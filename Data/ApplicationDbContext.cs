using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentMSA.Models;

namespace StudentMSA.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

public DbSet<StudentMSA.Models.Student> Student { get; set; } = default!;

public DbSet<StudentMSA.Models.Dept> Dept { get; set; } = default!;

public DbSet<StudentMSA.Models.StdDeptAs> StdDeptAs { get; set; } = default!;
}
