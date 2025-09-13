using Customer.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace webApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
        }
        public DbSet<State> States => Set<State>();
        public DbSet<Lga> Lgas => Set<Lga>();
        public DbSet<Customers> Customers => Set<Customers>();
        public DbSet<Otp> OtpCodes => Set<Otp>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.Entity<Customers>()
              .HasIndex(c => c.PhoneNumber).IsUnique();

            // seed example (IDs fixed so tests predictable):
            mb.Entity<State>().HasData(
             new State { Id = 1, Name = "Lagos" },
             new State { Id = 2, Name = "Kogi" },
             new State { Id = 3, Name = "Kano" },
             new State { Id = 4, Name = "Kaduna" },
             new State { Id = 5, Name = "Kebbi" },
             new State { Id = 6, Name = "Ibadan" },
             new State { Id = 7, Name = "Ekiti" },
             new State { Id = 8, Name = "Enugu" }
 );

            mb.Entity<Lga>().HasData(
                // Lagos
                new Lga { Id = 1, Name = "Ikeja", StateId = 1 },
                new Lga { Id = 2, Name = "Surulere", StateId = 1 },
                new Lga { Id = 3, Name = "Epe", StateId = 1 },

                // Kogi
                new Lga { Id = 4, Name = "Lokoja", StateId = 2 },
                new Lga { Id = 5, Name = "Okene", StateId = 2 },
                new Lga { Id = 6, Name = "Idah", StateId = 2 },

                // Kano
                new Lga { Id = 7, Name = "Nassarawa", StateId = 3 },
                new Lga { Id = 8, Name = "Fagge", StateId = 3 },
                new Lga { Id = 9, Name = "Dala", StateId = 3 },

                // Kaduna
                new Lga { Id = 10, Name = "Zaria", StateId = 4 },
                new Lga { Id = 11, Name = "Kafanchan", StateId = 4 },
                new Lga { Id = 12, Name = "Kaduna North", StateId = 4 },

                // Kebbi
                new Lga { Id = 13, Name = "Birnin Kebbi", StateId = 5 },
                new Lga { Id = 14, Name = "Argungu", StateId = 5 },
                new Lga { Id = 15, Name = "Zuru", StateId = 5 },

                // Ibadan (mock as Oyo state LGAs but tied to "Ibadan")
                new Lga { Id = 16, Name = "Ibadan North", StateId = 6 },
                new Lga { Id = 17, Name = "Ibadan South-West", StateId = 6 },
                new Lga { Id = 18, Name = "Ibadan North-East", StateId = 6 },

                // Ekiti
                new Lga { Id = 19, Name = "Ado Ekiti", StateId = 7 },
                new Lga { Id = 20, Name = "Ikere", StateId = 7 },
                new Lga { Id = 21, Name = "Oye", StateId = 7 },

                // Enugu
                new Lga { Id = 22, Name = "Nsukka", StateId = 8 },
                new Lga { Id = 23, Name = "Enugu North", StateId = 8 },
                new Lga { Id = 24, Name = "Awgu", StateId = 8 }
            );

        }

        }
}