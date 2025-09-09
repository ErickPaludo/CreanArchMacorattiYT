using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Entidades;

namespace Web.Persistence
{
    public class AppDbContext : IdentityDbContext<AplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Conta> Contas { get; set; }
        public DbSet<ContaUser> ContasUsuarios { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ContaUser>()
                .HasOne<AplicationUser>()
                .WithMany() // se você não quiser a Collection em Conta
                .HasForeignKey(cu => cu.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ContaUser>()
               .HasOne<AplicationUser>()
              .WithMany() // se você não quiser a Collection em Conta
              .HasForeignKey(cu => cu.IdConta)
              .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
