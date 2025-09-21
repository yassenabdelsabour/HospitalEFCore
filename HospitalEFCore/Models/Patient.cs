using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalEFCore.Models
{
    [Table("Patients")]
    internal class Patient
    {
        [Key]
        public int PatientID { get; set; }
        [Required, StringLength(50, MinimumLength = 5, ErrorMessage = "Name Must be Less than 51 char and Must be More than 5 char")]
        public string Name { get; set; }=null!;
        [Column(TypeName = "date")]
        public DateTime DOB { get; set; }
        [ForeignKey(nameof(Consultant))]
        public int? C_ID { get; set; }
        public Consultant Consultant { get; set; }= null!;
        public ICollection<PatientConsultant> PatientConsultants { get; set; } = new HashSet<PatientConsultant>();
        public ICollection<PatientWard> PatientWards { get; set; } = new HashSet<PatientWard>();
        public ICollection<PatientNurseDrug> PatientNurseDrugs { get; set; } = new HashSet<PatientNurseDrug>();

    }
}
