using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using My_New_Ecommerc.DataBaseWork;
using My_New_Ecommerc.Models;
using System.Web.Security;
using System.Runtime.Remoting.Contexts;

namespace My_New_Ecommerc.Controllers
{

    [HandleError(View = "Login")]
    public class HomeController : Controller
    {
        // GET: Home user pannal
        public ActionResult Index()
        {
            if (Session["UserLogin"] != null)
            {
                var userId = Convert.ToInt32(Session["UserLogin"]);
                var cartProductCount = new UserpannalDataBaseWork().GetCountCart(userId);
                Session["CartCount"] = cartProductCount;

            }
            var data = new AdminPannalDBWork().SelectAllProduct();
            return View(data);
        }
        [HttpGet]
        public ActionResult UserRagister()
        {
            return View();
        }

        public ActionResult UserRagisterfirst()
        {
            return View();
        }


        [HttpPost]
        public ActionResult UserDataInsert(UserDetails data)
        {
            var result = new UserpannalDataBaseWork().UserRagister(data);
            if (result)
            {
                return View("Login");
            }

            return View("UserRagister");
        }
        public ActionResult About()
        {
            return View();
        }

        [HttpGet]
        public ActionResult AddToCard(string id)
        {
            try
            {

                if (Session["UserLogin"]!= null)
                {

                    var userId = Convert.ToInt32(Session["UserLogin"]);


                    if (!int.TryParse(id, out int productId))
                    {
                        TempData["Error"] = "Invalid product ID.";
                        return RedirectToAction("Index", "Home");
                    }


                    var result = new UserpannalDataBaseWork().AddToCart(userId, productId);


                    TempData["Success"] = "Product added to cart successfully!";
                    return RedirectToAction("Index", "Home");
                }
                else
                {

                    TempData["Error"] = "Please login to add products to the cart.";
                    return RedirectToAction("UserLogin", "Crenditical");
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error in AddToCard: {ex.Message}");
                TempData["Error"] = "Something went wrong. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }


        //public ActionResult AddToCard(string id)
        //{
        //    if (Session["UserLogin"] != null)
        //    {
        //        var userId = Convert.ToInt32(Session["UserLogin"]);
        //        var result = new UserpannalDataBaseWork().AddToCart(userId, Convert.ToInt32(id));
        //        return RedirectToAction("Index", "Home");
        //    }
        //    return View("UserLogin", "Crenditical");
        //}

        public ActionResult ViewCartProduct()
        {
            if (Session["UserLogin"] != null)
            {
                if (Session["CartCount"] != null)
                {
                    var userId = Convert.ToInt32(Session["UserLogin"]);
                    var data = new UserpannalDataBaseWork().GetCartProduct(userId);
                    if (data.Count > 0)
                    {
                        return View(data);
                    }
                }
            }
            return View();
         //   return RedirectToAction("UserLogin", "Crenditical");
            
        }

        public ActionResult ProductBuy(string id)
        {
            if (Session["UserLogin"] != null)
            {

                int productId = Convert.ToInt32(id);
                int userId = Convert.ToInt32(Session["UserLogin"]);
                var data = new UserpannalDataBaseWork().GetProductForBuy(productId, userId);
                return View(data);
            }
            return RedirectToAction("UserLogin", "Crenditical");
        }


        public ActionResult ContectUs()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ContectUs(User_Contect data)
        {
            var db = new EcommerceEntities2();
            db.User_Contect.Add(data);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Your contact has been posted successfully!";

            Int64 id = data.Id;
            ModelState.Clear();
            return RedirectToAction("ContectUs");
        }

        //public ActionResult UserProfile()
        //{
        //    var db = new EcomEntities();
        //    var Profile = db.UserDetails.ToList();
        //    return View(Profile);
           
        //}
        public ActionResult UserProfile()
        {
            if (Session["UserLogin"] != null)
            {
                var userId = Convert.ToInt32(Session["UserLogin"]);
                var data = new UserpannalDataBaseWork().ViewProfile(userId);
                if (data.Count > 0)
                {
                    return View(data);
                }

            }
            return RedirectToAction("UserLogin", "Crenditical");

        }
        public ActionResult userProfileEdit(string id)
        {
            var data = new UserpannalDataBaseWork().GetUserById(id);
            return View(data);
        }

        [HttpPost]
        public ActionResult UpdateProfile(UserDetail newUpdatedata)
        {
            var resultofUpdate = new UserpannalDataBaseWork().Updateprofile(newUpdatedata);
            return RedirectToAction("UserProfile");
        }


        public ActionResult DeleteFromCart(string id)
        {
            try
            {
                if (Session["UserLogin"] != null)
                {
                    var userId = Convert.ToInt32(Session["UserLogin"]);
                    if (!int.TryParse(id, out int productId))
                    {
                        TempData["Error"] = "Invalid product ID.";
                        return RedirectToAction("ViewCartProduct");
                    }
                    var result = new UserpannalDataBaseWork().RemoveFromCart(userId, productId);
                    if (result)
                    {
                        TempData["Success"] = "Product removed from cart successfully!";
                    }
                    else
                    {
                        TempData["Error"] = "Failed to remove product from cart.";
                    }
                    return RedirectToAction("ViewCartProduct");
                }
                else
                {
                    TempData["Error"] = "Please login to manage your cart.";
                    return RedirectToAction("UserLogin", "Crenditical");
                }
            }
            catch (Exception ex)
            {
                // Log the exception (for debugging or monitoring purposes)
                Console.WriteLine($"Error in DeleteFromCart: {ex.Message}");
                TempData["Error"] = "Something went wrong. Please try again.";
                return RedirectToAction("ViewCartProduct");
            }
        }










        // Method to display the product purchase page
        public ActionResult BuyProduct(int id, int user)
        {
            // Retrieve the purchase data using the provided product ID and user ID
            var purchaseData = new UserpannalDataBaseWork().GetProductForBuy(id, user);


            // Insert the purchase data into the database
            var success =  new UserpannalDataBaseWork().InsertOrderSuccessPurchase(purchaseData);

            // Check if the insert operation was successful
            if (success)
            {
                TempData["SuccessMessage"] = "Order placed successfully!";
                return View();
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to place order. Please try again!";
                return RedirectToAction("ProductBuy", new { id = id, user = user });
            }
        }

        

      

    }

}

