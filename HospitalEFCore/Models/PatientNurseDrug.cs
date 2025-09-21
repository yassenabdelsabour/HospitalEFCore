using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalEFCore.Models
{
    [Table("PatientNurseDrugs")]
    internal class PatientNurseDrug
    {
        [Key,Column(Order =0)]
        public int P_ID { get; set; }
        public Patient Patient { get; set; } = null!;
        [Key, Column(Order = 1)]
        public string N_Name { get; set; }= null!;
        public Nurse Nurse { get; set; } = null!;
        [Key,Column(Order = 2)]
        public int D_Code { get; set; }
        public Drug Drug { get; set; } = null!;
        [Required]
        public string Dosage { get; set; } = null!;
        [Column(TypeName = "date")]
        public DateTime Date { get; set; }
        [Column(TypeName = "time")]
        public TimeSpan Time { get; set; }
    }
}
