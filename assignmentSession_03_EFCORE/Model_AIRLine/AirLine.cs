using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmentSession_03_EFCORE.AirlineDBcontext
{
    internal class AirLine
    {
        [Key]

        public int Id_AIRLine { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public string Address { get; set; } = null!;
        [Required]
        public int CONT_Person { get; set; }
        [InverseProperty(nameof(Employee.AirLine_EMP))]
        public ICollection<Employee> EmployeesBYAIRLIn { get; set; } = new HashSet<Employee>();
        [InverseProperty(nameof(Transaction.AirLine_work))]
        public ICollection<Transaction> Transactions_WORk {  get; set; } = new HashSet<Transaction>();

        [InverseProperty(nameof(Aircraft.AirLine_OWN))]
        public ICollection<Aircraft> Aircraft_Owm { get; set; }= new HashSet<Aircraft>();
       
        public AirLine_Phone AirLine_Phone_o = null!;



    }
}
