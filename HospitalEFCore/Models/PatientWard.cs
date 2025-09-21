using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalEFCore.Models
{
    [Table("PatientWards")]
    internal class PatientWard
    {
        [Key,Column(Order = 0)]
        public int P_ID { get; set; }
        public Patient Patient { get; set; } = null!;
        [Key, Column(Order = 1)]
        public int W_ID { get; set; }
        public Ward Ward { get; set; } = null!;
    }
}
