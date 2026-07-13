using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace My_New_Ecommerc.Models
{
    public class OrderSuccessModel
    {

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCompany { get; set; }
        public string ProductDescriptioon { get; set; }
        public string ProductColour { get; set; }
        public string ProductPostedDate { get; set; }
        public string ProductQuentity { get; set; }
        public string ImageName { get; set; }
        public string ProductPrice { get; set; }

        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Pincode { get; set; }
        public string PrimaryMobile { get; set; }
        public string SecondaryMobile { get; set; }
    }
}