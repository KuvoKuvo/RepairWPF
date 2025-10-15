using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepairWPF.Class
{
    [Table("Comments")]
    public class Comment
    {
        [Key]
        public int CommentID { get; set; }
        [Required]
        public string Message { get; set; }
        [Required]
        public int MasterID { get; set; }
        [ForeignKey("MasterID")]
        public virtual Master Master { get; set; }
        [Required]
        public int RequestID { get; set; }
        [ForeignKey("RequestID")]
        public virtual Request Request { get; set; }
    }
}
