using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CMS.Models
{
    public class Branch
    {
        [Key]
        public int? BranchID { get; set; }

        [Required]
        [Display(Name = "Branch")]
        public string BranchName { get; set; }

        [Required]
        [RegularExpression(@"^\+233[0-9]{9}$", ErrorMessage = "Phone number must start with +233 and be followed by 9 digits.")]
        [Display(Name = "Contact")]
        public string BranchContact { get; set; }



        [RegularExpression(@"^\+233[0-9]{9}$", ErrorMessage = "Phone number must start with +233 and be followed by 9 digits.")]
        [Display(Name = "Secondary Contact")]
        public String SecondaryContact { get; set; } // Secondary Contact

        public DateTime? CreatedAt { get; set; }



        //public virtual ICollection<Staff> Staffs { get; set; }
        public virtual ICollection<Agency> Agencies { get; set; }



    }
}