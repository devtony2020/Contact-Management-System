using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CMS.Models
{
    public class Staff
    {
        [Key]
        public int StaffID { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string StaffName { get; set; }

        [Required]
        [RegularExpression(@"^\+233[0-9]{9}$", ErrorMessage = "Phone number must start with +233 and followed by 9 digits.")]
        [Display(Name = "Contact")]
        public string Contact { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // Always required
        [Display(Name = "Branch")]
        public int BranchID { get; set; }
        public virtual Branch Branch { get; set; }

        // Optional, only for contact office staff
        [Display(Name = "Agency / Contact Office")]
        public int? AgencyID { get; set; }
        public virtual Agency Agency { get; set; }
        public string BranchName { get; internal set; }
    }
}