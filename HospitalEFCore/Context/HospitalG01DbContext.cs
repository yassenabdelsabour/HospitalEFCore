using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalEFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalEFCore.Context
{
    internal class HospitalG01DbContext:DbContext
    {
        public HospitalG01DbContext(): base()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-T8S46TQ;Database=HospitalG01Db;Trusted_Connection=True;TrustServerCertificate = true ");
        }
        public DbSet<Models.Patient> Patients { get; set; }
        public DbSet<Models.Consultant> Consultants { get; set; }
        public DbSet<Models.Nurse> Nurses { get; set; }
        public DbSet<Models.Ward> Wards { get; set; }
        public DbSet<Models.Drug> Drugs { get; set; }
        public DbSet<Models.PatientConsultant> PatientConsultants { get; set; }
        public DbSet<Models.PatientWard> PatientWards { get; set; }
        public DbSet<Models.PatientNurseDrug> PatientNurseDrugs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PatientConsultant>()
                .HasKey(PC=> new { PC.P_ID, PC.C_ID });
            modelBuilder.Entity<PatientWard>()
                .HasKey(PW => new { PW.P_ID, PW.W_ID });
            modelBuilder.Entity<PatientNurseDrug>()
                .HasKey(PND => new { PND.P_ID, PND.N_Name, PND.D_Code });
        }
    }
}
