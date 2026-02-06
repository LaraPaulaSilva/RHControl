using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RHControl.Models;

namespace RHControl.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Funcionario> Funcionarios { get; set; } = default!;
    public DbSet<Cargo> Cargos { get; set; } = default!;

}
