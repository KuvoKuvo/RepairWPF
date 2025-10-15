using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepairWPF.Class
{
    [Table("Manager")]
    public class Manager
    {
        [Key]
        public int ManagerID { get; set; }
        [Required]
        public string Fio { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public virtual User User { get; set; }
    }
}
