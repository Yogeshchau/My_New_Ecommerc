using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_New_Ecommerc.Models
{
    public class UserDetails
    {
       
        public int  RoleType { get; set; }

        [Required (ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Pincode { get; set; }
        public string PrimaryMobile { get; set; }
        public string SecondaryMobile { get; set; }
        
    }
}