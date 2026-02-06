using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RHControl.Data;
using RHControl.Models;

namespace RHControl.Pages_Funcionario
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Funcionario> Funcionario { get; set; } = new List<Funcionario>();

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Order { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Funcionarios
                .Include(f => f.Cargo)
                .AsQueryable();

            // Pesquisa
            if (!string.IsNullOrWhiteSpace(Search))
            {
                query = query.Where(f =>
                    f.NomeFuncionario.Contains(Search));
            }

            // Ordenação
            query = Order == "desc"
                ? query.OrderByDescending(f => f.NomeFuncionario)
                : query.OrderBy(f => f.NomeFuncionario);

            Funcionario = await query.ToListAsync();
        }
    }
}