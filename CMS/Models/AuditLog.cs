using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CMS.Models
{
    public class AuditLog
    {
        [Key]
        public int AuditLogId { get; set; }
        [Display(Name = "User")]
        public string UserId { get; set; }
        [Display(Name = "Action")]
        public string ActionType { get; set; }
        [Display(Name = "Affected Table")]
        public string AffectedTable { get; set; }
        [Display(Name = "Old Value")]
        public string OldValue { get; set; }
        [Display(Name = "New Value")]
        public string NewValue { get; set; }
        public string Status { get; set; }
        [Display(Name = "Created")]
        public DateTime CreatedAt { get; set; }

    }
}