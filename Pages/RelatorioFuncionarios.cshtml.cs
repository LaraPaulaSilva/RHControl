using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RHControl.Data;
using RHControl.Models;
namespace RHControl.Pages;

public class RelatorioFuncionariosModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public RelatorioFuncionariosModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Models.Funcionario> Funcionarios { get; set; } = new();

    public void OnGet()
    {
        Funcionarios = _context.Funcionarios
            .Include(f => f.Cargo)
            .ToList();
    }
}
