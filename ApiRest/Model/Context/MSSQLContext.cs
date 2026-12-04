using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ApiRest.Model.Context
{
    public class MSSQLContext : DbContext
    {
        public MSSQLContext()
        {
        }

        public MSSQLContext(DbContextOptions<MSSQLContext> options) : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; }

        
    }
}