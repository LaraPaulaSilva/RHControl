using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RHControl.Data;
using RHControl.Models;

namespace RHControl.Pages_Funcionario
{
    public class DetailsModel : PageModel
    {
        private readonly RHControl.Data.ApplicationDbContext _context;

        public DetailsModel(RHControl.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Funcionario Funcionario { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var funcionario = await _context.Funcionarios.FirstOrDefaultAsync(m => m.IdFuncionario == id);

            if (funcionario is not null)
            {
                Funcionario = funcionario;

                return Page();
            }

            return NotFound();
        }
    }
}
