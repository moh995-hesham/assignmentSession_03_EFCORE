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
    internal class Transaction
    {
        [Key ]
        public int Id { get; set; }
        [AllowNull]
        public double Amount { get; set; }

        [Required]
        public string Description { get; set; } = null!;
        public DateTime Date { get; set; }
        [Required]
        [ForeignKey(nameof(AirLine_work))]
        public int AIrLine_Id { get; set; }
        [InverseProperty(nameof(AirLine.Transactions_WORk))]
        public AirLine AirLine_work { get; set; }=null!;


    }
}
