using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EstudoGuias
{
    public class Repository : DbContext
    {
        public static readonly String _connectionParams = @"server=127.0.0.1;port=3307;uid=root;pwd=;database=EstudoGuias";

        public DbSet<Usuario> Usuarios {  get; set; }

        public Repository() => this.Database.EnsureCreated();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseMySQL(_connectionParams);
        }
    }
}
