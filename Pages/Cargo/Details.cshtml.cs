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
    public class DetailsModel : PageModel
    {
        private readonly RHControl.Data.ApplicationDbContext _context;

        public DetailsModel(RHControl.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Cargo Cargo { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cargo = await _context.Cargos.FirstOrDefaultAsync(m => m.IdCargo == id);

            if (cargo is not null)
            {
                Cargo = cargo;

                return Page();
            }

            return NotFound();
        }
    }
}
