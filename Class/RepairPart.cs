using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepairWPF.Class
{
    [Table("RepairParts")]
    public class RepairPart
    {
        [Key]
        public int PartID { get; set; }
        [Required]
        public string PartName { get; set; }
        public string PartDescription { get; set; }
    }
}
