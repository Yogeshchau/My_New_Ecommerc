using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Mvc;
using My_New_Ecommerc.DataBaseWork;
using My_New_Ecommerc.Models;

namespace My_New_Ecommerc.Controllers
{

    
    public class AdminPannalController : Controller
    {
        // GET: AdminPannal
        public ActionResult Index()
        {
            var data = new AdminPannalDBWork().SelectAllProduct();
            return View(data);
        }
        [HttpGet]
        public ActionResult PostNewProduct()
        {
            return View();
        }
        [HttpPost]
        public ActionResult PostNewProduct(ProductDetails data)
        {
            if (data != null)
            {
                var ImageDetails = data.ProductImage;
                var fileName = ImageDetails.FileName;
                var folderPath = Server.MapPath("~/ProductImage");
                var filePath = Path.Combine(folderPath, fileName);
                ImageDetails.SaveAs(filePath);
                var resultofInsertion = new AdminPannalDBWork().InsertProduct(data, fileName);
                if (resultofInsertion)
                {
                    TempData["SuccessMessage"] = "Product posted successfully!";
                    return RedirectToAction("PostNewProduct");
                }
            }
            return View();
        }

        [HttpGet]
        public ActionResult Edit(string id)
        {
            var data = new AdminPannalDBWork().GetProductById(id);
            return View(data);
        }
        [HttpPost]
        public ActionResult UpdateProduct(Product newUpdatedata)
        {
            var resultofUpdate = new AdminPannalDBWork().UpdateProduct(newUpdatedata);
            return RedirectToAction("Index");
        }

        public ActionResult Details(string id)
        {
            var data = new AdminPannalDBWork().GetProductById(id);
            return View(data);
        }

        public ActionResult Delete(string id)
        {
            var result = new AdminPannalDBWork().DeletePruduct(id);
            return RedirectToAction("Index");
        }      
        public ActionResult AdminContactList()
        {
            var db = new EcommerceEntities2();
            var contactList = db.User_Contect.OrderByDescending(c => c.Id).ToList(); 
            return View(contactList);
        }


        public ActionResult DeleteContact(int id)
        {
            using (var db = new EcommerceEntities2())
            {
                var contact = db.User_Contect.FirstOrDefault(c => c.Id == id);


                if (contact != null)
                {
                    db.User_Contect.Remove(contact);
                    db.SaveChanges();
                }
            }
            return RedirectToAction("AdminContactList");
        }
    //    public ActionResult AdminRagister()
    //    {
    //        return View();
    //    }
    //    [HttpPost]
    //    public ActionResult AdminRagister(Admin_Details data)
    //    {

    //        var db = new EcommerceEntities();
    //        db.Admin_Details.Add(data);
    //        db.SaveChanges();

    //        ModelState.Clear();
    //        return RedirectToAction("AdminRagister");
    //    }
    }
}
