using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace My_New_Ecommerc.Models
{
    public class Admin_Details
    {
       
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Pincode { get; set; }
        public string PrimaryMobile { get; set; }
        public string SecondaryMobile { get; set; }
    }
}