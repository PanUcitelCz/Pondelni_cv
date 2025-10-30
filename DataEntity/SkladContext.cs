using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity
{
    public class SkladContext : DbContext
    {

        public DbSet<Material> Materialy { get; set; }

        public DbSet<MernaJednotka> MerneJednotky { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=(localdb)\\MSSQLLocalDB;" +
                    "Initial Catalog=Sklad2025;" +
                    "Integrated Security=True;" +
                    "TrustServerCertificate=True").UseLazyLoadingProxies();
            }


        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{

        //    modelBuilder.Entity<MernaJednotka>().HasData(
        //        new MernaJednotka {  MernaJednotkaId=0, Popis = "ks" },
        //        new MernaJednotka {  MernaJednotkaId=1, Popis = "kg" },
        //        new MernaJednotka {  MernaJednotkaId=2, Popis = "m3" }
        //    );
        //}


    }
}
