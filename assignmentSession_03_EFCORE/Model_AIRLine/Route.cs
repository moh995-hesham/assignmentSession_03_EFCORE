using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmentSession_03_EFCORE.AirlineDBcontext
{
    internal class Route
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public double Distance { get; set; }


        [Required]
        public string Distination { get; set; } = null!;
        public string Origin { get; set; } = null!;

        public string Classification { get; set; } = null!;
        [InverseProperty(nameof(Aircraft_Routes.Route_l))]
        public ICollection<Aircraft_Routes> Aircraft_ROute { get; set; }=new HashSet<Aircraft_Routes>();


    }
}
