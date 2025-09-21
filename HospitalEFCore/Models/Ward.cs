using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalEFCore.Models
{
    [Table("Wards")]
    internal class Ward
    {
        [Key]
        public int ID { get; set; }
        [Required, StringLength(50, MinimumLength = 5, ErrorMessage = "Name Must be Less than 51 char and Must be More than 5 char")]
        public string Name { get; set; }= null!;
        public int N_Num { get; set; }
        public ICollection<Nurse> Nurses { get; set; } = new HashSet<Nurse>();
        public ICollection<PatientWard>PatientWards { get; set; }= new HashSet<PatientWard>();

    }
}
