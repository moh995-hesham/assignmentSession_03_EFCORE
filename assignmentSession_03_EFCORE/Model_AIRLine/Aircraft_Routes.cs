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
    [PrimaryKey(nameof(Ac_Id),nameof(Route_id))] 
    internal class Aircraft_Routes
    {
        [ForeignKey("AIR_l")]
        public int Ac_Id { get; set; }
        [InverseProperty(nameof(Aircraft.Routes_Airctaft))]
        public Aircraft AIR_l { get; set; } = null!;
        [Required]
        [ForeignKey("Route_l")]
        public int Route_id { get; set; }
        [InverseProperty(nameof(Route.Aircraft_ROute))]
        public Route Route_l{ get; set; } = null!;
        [Required]
        public string Departure { get; set; } = null!;
        [Required]
        public int Num_of_PAss {  get; set; }

        public decimal price { get; set; }

        public string Arrival { get; set; } = null!;



    }
}
