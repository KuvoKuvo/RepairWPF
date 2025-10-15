using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepairWPF.Class
{
    [Table("Devices")]
    public class Device
    {
        [Key]
        public int DeviceID { get; set; }
        [Required]
        public string DeviceType { get; set; }
        [Required]
        public string DeviceModel { get; set; }
    }
}
