using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalEFCore.Models
{
    [Table("Drugs")]
    internal class Drug
    {
        [Key]
        public int D_Code { get; set; }
        [Required, StringLength(50, MinimumLength = 5, ErrorMessage = "Dosage Must be Less than 51 char and Must be More than 5 char")]
        public string Dosage { get; set; } = null!;
        [Required, StringLength(50, MinimumLength = 5, ErrorMessage = "Brand Must be Less than 51 char and Must be More than 5 char")]
        public string Brand { get; set; } = null!;
        public ICollection<PatientNurseDrug> PatientNurseDrugs {  get; set; } = new HashSet<PatientNurseDrug>();
    }
}
