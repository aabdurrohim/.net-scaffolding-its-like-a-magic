using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BasicCRUD.Models;

namespace BasicCRUD.Data
{
    public class BasicCRUDContext : DbContext
    {
        public BasicCRUDContext (DbContextOptions<BasicCRUDContext> options)
            : base(options)
        {
        }

        public DbSet<BasicCRUD.Models.Expense> Expense { get; set; } = default!;
    }
}
