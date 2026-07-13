using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_New_Ecommerc.Models
{
    public class Login
    {
        public int UserId { get; set; }
        [Required (ErrorMessage = "UserName is Required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password Required")]
        public string Password { get; set; }

        public int RoleId { get; set; }

        public bool RememberMe { get; set; }
    }
}