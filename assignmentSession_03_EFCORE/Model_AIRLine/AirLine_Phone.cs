using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmentSession_03_EFCORE.AirlineDBcontext
{
    [PrimaryKey(nameof(Id),nameof(Phone))]
    internal class AirLine_Phone
    {
        [ForeignKey("Air_phone")]
        public int Id { get; set; }
      
        public AirLine Air_phone { get; set; } = null!;
        [Phone]
        public int Phone { get; set; }


    }
}
