using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace My_New_Ecommerc.Models
{
    public class ProductDetails
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductPrice { get; set; }
        public string ProductCompany { get; set; }
        public string ProductDescriptioon { get; set; }
        public string ProductColour { get; set; }
        public string ProductPostedDate { get; set; }
        public string ProductQuentity { get; set; }
        public HttpPostedFileBase ProductImage { get; set; }
    }
}