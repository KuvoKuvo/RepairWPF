using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepairWPF.Class
{
    [Table("Requests")]
    public class Request
    {
        [Key]
        public int RequestID { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public int DeviceID { get; set; }
        [ForeignKey("DeviceID")]
        public virtual Device Device { get; set; }
        [Required]
        public string ProblemDescription { get; set; }
        [Required]
        public int StatusID { get; set; }
        [ForeignKey("StatusID")]
        public virtual RequestsStatus RequestsStatus { get; set; }
        public DateTime? CompletionDate { get; set; }
        public int? MasterID { get; set; }
        [ForeignKey("MasterID")]
        public virtual Master Master { get; set; }
        [Required]
        public int ClientID { get; set; }
        [ForeignKey("ClientID")]
        public virtual Client Client { get; set; }
        [NotMapped]
        public string DisplayText { get; set; }
    }
}
