using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalEFCore.Models
{
    [Table("PatientConsultants")]
    internal class PatientConsultant
    {
        [Key,Column(Order =0)]
        public int P_ID { get; set; }
        public Patient Patient { get; set; } = null!;
        [Key, Column(Order = 1)]
        public int C_ID { get; set; }
        public Consultant Consultant { get; set; } = null!;


    }
}
