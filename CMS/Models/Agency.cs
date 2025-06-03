using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CMS.Models
{
    public class Agency
    {
        [Key]
        public int? AgencyID { get; set; }

        [Required]
        [Display(Name = "Agency/Contact Office")]
        public string AgencyName { get; set; }

        [Required]
        [RegularExpression(@"^\+233[0-9]{9}$", ErrorMessage = "Phone number must start with +233 and be followed by 9 digits.")]
        [Display(Name = "Contact")]
        public string AgencyContact { get; set; }

      
        [RegularExpression(@"^\+233[0-9]{9}$", ErrorMessage = "Phone number must start with +233 and be followed by 9 digits.")]
        [Display(Name = "Secondary Contact")]
        public String SecondaryContact { get; set; } // Optional

        [Display(Name = "Branch")]
        [Required]
        public int BranchID { get; set; } // Foreign key
        [Display(Name = "Branch")]
        public virtual Branch Branch { get; set; } // Navigation property


        public DateTime? CreatedAt { get; set; }


    }
}