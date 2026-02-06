using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RHControl.Data;
using RHControl.Models;

namespace RHControl.Pages_Cargo
{
    public class IndexModel : PageModel
    {
        private readonly RHControl.Data.ApplicationDbContext _context;

        public IndexModel(RHControl.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Cargo> Cargo { get; set; } = new List<Cargo>();

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Order { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Cargos
                .Include(f => f.Funcionarios)
                .AsQueryable();

            // Pesquisa
            if (!string.IsNullOrWhiteSpace(Search))
            {
                query = query.Where(f =>
                    f.NomeCargo.Contains(Search));
            }

            // Ordenação
            query = Order == "desc"
                ? query.OrderByDescending(f => f.NomeCargo)
                : query.OrderBy(f => f.NomeCargo);

            Cargo = await query.ToListAsync();
        }
    }
}