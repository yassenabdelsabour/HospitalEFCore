using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalEFCore.Models
{
    [Table("Nurses")]
    internal class Nurse
    {
        [Key]
        public int N_Num { get; set; }
        [Required, StringLength(50, MinimumLength = 5, ErrorMessage = "Name Must be Less than 51 char and Must be More than 5 char")]
        public string Name { get; set; } = null!;
        [Required, StringLength(50, MinimumLength = 5, ErrorMessage = "Address Must be Less than 51 char and Must be More than 5 char")]
        public string Address { get; set; }= null!;
        [ForeignKey(nameof(Ward))]
        public int W_ID { get; set; }
        public Ward Ward { get; set; } = null!;
        public ICollection<PatientNurseDrug> PatientNurseDrugs { get; set; } = new HashSet<PatientNurseDrug>();


    }
}
