using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CMS.Models
{

    //Model for Generating Towing Stickers
    public class TowingSticker
    {

        [Key]
        public int Id { get; set; } //PK for the Id  

        [Index(IsUnique = true)] 
        [Required]
        [StringLength(100)] // Setting the Number of characters to 100
        [Display(Name ="Towing Number")]
        public String TowingNumber { get; set; } // Making the towing number Unique
        [Required]
        [Display(Name = "Vehicle Number")]
        public String  VehicleNumber { get; set; } // String for the Vehicle Number as field
        [Required]
        [Display(Name = "Insured Name")]
        public String  InsuredName { get; set; } // String for the Insured Name as a field
        [Required]
        [Display(Name = "Policy Number")]
        public String  PolicyNumber { get; set; } //String for the Policy Number as field 

        public DateTime ? CreatedDate { get; set; } = DateTime.Now;
        public DateTimeOffset? CreatedAt { get; internal set; }
    }
}