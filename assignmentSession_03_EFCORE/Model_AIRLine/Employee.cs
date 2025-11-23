using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmentSession_03_EFCORE.AirlineDBcontext
{
    internal class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public string Address { get; set; } = null!;
        [Required]
        public string Gender { get; set; } = null!;
        [AllowNull]
        public string Position { get; set; }
        public DateTime BD_Year { get; set; }
        public string BD_Month { get; set; } = null!;
        public string BD_Day { get; set; } = null!;

        [ForeignKey("AirLine_EMP")]
        public int AirLine_id { get; set; }
        [InverseProperty(nameof(AirLine.EmployeesBYAIRLIn))]
        public AirLine AirLine_EMP { get; set; } = null!;
        public Emp_Qualification Emp_Qualification_i { get; set; } = null!;



    }
}
