using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using My_New_Ecommerc.Models; 


namespace My_New_Ecommerc.DataBaseWork
{
    public class UserpannalDataBaseWork
    {
        public bool UserRagister(UserDetails data)
        {
            using (var context = new EcommerceEntities2())
            {
                var finlaData = new UserDetail()
                {
                    RoleType = data.RoleType.ToString(),
                    Name = data.Name,
                    Email = data.Email,
                    Password = data.Password,
                    Pincode = data.Pincode,
                    PrimaryMobile = data.PrimaryMobile,
                    SecondaryMobile = data.SecondaryMobile,
                    Address = data.Address,
                };
                context.UserDetails.Add(finlaData);
                var result = context.SaveChanges();
                return result > 0;

            }
        }
        public int UserLogin(string userName, string password)
        {
            using (var context = new EcommerceEntities2())
            {
                var datachek = context.UserDetails.FirstOrDefault(x => x.Name == userName && x.Password == password);
                if (datachek != null)
                {
                    return datachek.UserId;
                }
                return 0;
            }
        }
        public bool AddToCart(int userId, int productId)
        {
            using (var context = new EcommerceEntities2())
            {
                var data = new Cart()
                {
                    ProductId = productId,
                    UserId = userId
                };
                context.Carts.Add(data);
                var result = context.SaveChanges();
                return result > 0;
            }
        }
        public int GetCountCart(int userId)
        {
            using (var context = new EcommerceEntities2())
            {
                var data = context.Carts.ToList();
                var count = data.Where(x => x.UserId == userId).ToList().Count;
                return count;
            }
        }


        public List<Product> GetCartProduct(int userId)
        {
            var data = new List<Product>();
            using (var context = new EcommerceEntities2())
            {
                var dataOfCart = context.Carts.ToList().Where(x => x.UserId == userId).ToList();
                if (dataOfCart != null && dataOfCart.Count > 0)
                {
                    foreach (var item in dataOfCart)
                    {
                        var productId = item.ProductId;
                        var productData = context.Products.FirstOrDefault(x => x.ProductId == productId);
                        data.Add(productData);
                    }
                }
                return data;
            }
        }




        public ProductBuy GetProductForBuy(int productId, int userId)
        {
            using (var context = new EcommerceEntities2())
            {
                var productdata = context.Products.FirstOrDefault(x => x.ProductId == productId);
                var userDetails = context.UserDetails.FirstOrDefault(x => x.UserId == userId);

                if (userDetails != null && productdata != null)
                {
                    var data = new ProductBuy()
                    {
                        ProductId = productId,
                        ProductDescriptioon = productdata.ProductDescription,
                        ProductName = productdata.ProductName,
                        ProductPrice = productdata.ProductPrice.ToString(),
                        ProductPostedDate = productdata.ProductPostedDate.ToString(),
                        ProductQuentity = productdata.ProductQuantity.ToString(),
                        ProductCompany = productdata.ProductCompany,
                        ProductColour = productdata.ProductColour,
                        Address = userDetails.Address,
                        ImageName = productdata.ImageName,
                        PrimaryMobile = userDetails.PrimaryMobile,
                        SecondaryMobile = userDetails.SecondaryMobile,
                        Pincode = userDetails.Pincode,
                        UserId = productId,
                        Email = userDetails.Email,
                        Password= userDetails.Password,
                        Name = userDetails.Name


                    };
                    return data;
                }
                return new ProductBuy();
            }
        }


        public List<UserDetail> ViewProfile(int userId)
        {
            var data = new List<UserDetail>();
            using (var context = new EcommerceEntities2())
            {
                var profile = context.UserDetails.ToList().Where(x => x.UserId == userId).ToList();
                if (profile != null && profile.Count > 0)
                {
                    foreach (var item in profile)
                    {
                        var userID = item.UserId;
                        var profiledata = context.UserDetails.FirstOrDefault(x => x.UserId == userID);
                        data.Add(profiledata);
                    }
                }
                return data;
            }
        }

        public UserDetail GetUserById(string id)
        {
            var userId = Convert.ToInt32(id);
            using (var context = new EcommerceEntities2())
            {
                var data = context.UserDetails.FirstOrDefault(x => x.UserId == userId);
                return data;
            }
        }

        public bool Updateprofile(UserDetail updatedData)
        {
            using (var context = new EcommerceEntities2())
            {
                var data = context.UserDetails.FirstOrDefault(x => x.UserId == updatedData.UserId);
                if (data != null)
                {
                    data.Email = updatedData.Email;
                    data.Name = updatedData.Name;
                    data.Address = updatedData.Address;
                    data.Pincode = updatedData.Pincode;
                    data.PrimaryMobile = updatedData.PrimaryMobile;
                    data.SecondaryMobile = updatedData.SecondaryMobile;
                    data.Password = updatedData.Password;

                    context.UserDetails.AddOrUpdate(data);
                    var result = context.SaveChanges();
                    return result > 0;
                    //return true;
                }
                return false;
            }
        }


        public bool RemoveFromCart(int userId, int productId)
        {
            using (var context = new EcommerceEntities2())
            {
                // Find the cart item by userId and productId
                var cartItem = context.Carts
                    .FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);

                if (cartItem != null)
                {
                    // If the item exists, remove it from the cart
                    context.Carts.Remove(cartItem);
                    var result = context.SaveChanges();
                    return result > 0; // Return true if the removal was successful
                }

                // If the item doesn't exist in the cart, return false
                return false;
            }
        }















        public bool InsertOrderSuccessPurchase(ProductBuy purchaseData)
        {
            if (purchaseData == null)
            {
                throw new ArgumentNullException(nameof(purchaseData), "Purchase data cannot be null.");
            }

            using (var context = new EcommerceEntities2())
            {
                try
                {
                    // ProductBuy को OrderSuccess में मैप करें
                    var orderSuccess = new OrderSuccess
                    {
                        ProductId = purchaseData.ProductId,
                        ProductName = purchaseData.ProductName,
                        ProductCompany = purchaseData.ProductCompany,
                        ProductDescription = purchaseData.ProductDescriptioon,
                        ProductColour = purchaseData.ProductColour,
                        ProductPostedDate = string.IsNullOrEmpty(purchaseData.ProductPostedDate)
                     ? (DateTime?)null
                        : Convert.ToDateTime(purchaseData.ProductPostedDate),

                        ProductQuantity = int.Parse(purchaseData.ProductQuentity),
                        ImageName = purchaseData.ImageName,
                        ProductPrice = Convert.ToDecimal(purchaseData.ProductPrice),
                        UserId = purchaseData.UserId,
                        Name = purchaseData.Name,
                        Email = purchaseData.Email,
                        Password = purchaseData.Password,
                        Address = purchaseData.Address,
                        Pincode = purchaseData.Pincode,
                        PrimaryMobile = purchaseData.PrimaryMobile,
                        SecondaryMobile = purchaseData.SecondaryMobile
                    };

                    // नए ऑर्डर को संदर्भ में जोड़ें
                    context.OrderSuccesses.Add(orderSuccess);

                    // परिवर्तनों को डेटाबेस में सहेजें
                    var result = context.SaveChanges();

                    // यदि डेटा सफलतापूर्वक सहेजा गया हो तो true लौटाएं
                    return result > 0;
                }
                catch (Exception ex)
                {
                    // डेटाबेस ऑपरेशन के दौरान हुई किसी भी त्रुटि को लॉग करें
                    Console.Error.WriteLine("Error inserting purchase data: " + ex.ToString());
                    return false;
                }
            }
        }

    }
}










   


        





    


