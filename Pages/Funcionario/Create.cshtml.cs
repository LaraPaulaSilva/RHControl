using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RHControl.Data;
using RHControl.Models;

namespace RHControl.Pages_Funcionario
{
    public class CreateModel : PageModel
    {
        private readonly RHControl.Data.ApplicationDbContext _context;

        public CreateModel(RHControl.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["IdCargo"] = new SelectList(_context.Cargos, "IdCargo", "NomeCargo");
            return Page();
        }

        [BindProperty]
        public Funcionario Funcionario { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Funcionarios.Add(Funcionario);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
