using assignmentSession_03_EFCORE.AirlineDBcontext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmentSession_03_EFCORE.Model_AIRLine
{
    [Owned]
    internal class Crew
    {
        [ForeignKey("Aircraft_tot")]
        [Key]
        public int air_to {  get; set; }
        public string? Assistant { get; set; }
        [AllowNull]
        public string Host1 { get; set; }
        [AllowNull]
        public string Host2 { get; set; }
        [InverseProperty(nameof(Aircraft.Crew_Tot))]
        public Aircraft Aircraft_tot { get; set; } = null!;


    }
}
