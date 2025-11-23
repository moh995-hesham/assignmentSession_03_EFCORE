using assignmentSession_03_EFCORE.Model_AIRLine;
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
    internal class Aircraft
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        [Required]

        public int? Capacity { get; set; }
    
        [Required]
        public string? MODEL { get; set; }
        [ForeignKey("AirLine_OWN")]
        public int ID_AL { get; set; }
        [InverseProperty(nameof(AirLine.Aircraft_Owm))]
        public AirLine AirLine_OWN { get; set; } = null!;
        [InverseProperty(nameof(Crew.Aircraft_tot))]
        public Crew  Crew_Tot { get; set; }=null!;
        [InverseProperty(nameof(Aircraft_Routes.AIR_l))]
        public ICollection<Aircraft_Routes> Routes_Airctaft { get; set; }=new HashSet<Aircraft_Routes>();


    }
}
