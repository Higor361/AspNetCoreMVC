using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PROG21_C_.Models;

namespace PROG21_C_.Data
{
    public class PROG21_C_Context : DbContext
    {
        public PROG21_C_Context (DbContextOptions<PROG21_C_Context> options)
            : base(options)
        {
        }

        public DbSet<PROG21_C_.Models.Livro> Livro { get; set; } = default!;
    }
}
