using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmentSession_03_EFCORE.AirlineDBcontext
{
    [PrimaryKey(nameof(Emp_ID),nameof(Qualification))]
    internal class Emp_Qualification
    {
        [ForeignKey("Employee")]
        public int Emp_ID { get; set; }
        [Required]
        public string Qualification { get; set; } = null!;
        [InverseProperty(nameof(Employee.Emp_Qualification_i))]
        public Employee Employee { get; set; }=null!;







    }
}
