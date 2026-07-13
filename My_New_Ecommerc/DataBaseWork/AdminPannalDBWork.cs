using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using My_New_Ecommerc.Models;

namespace My_New_Ecommerc.DataBaseWork
{
    public class AdminPannalDBWork
    {
        public bool InsertProduct(ProductDetails data, string fileName)
        {
            using (var context = new EcommerceEntities2())
            {
                var insertData = new Product()
                {
                    ProductName = data.ProductName,
                    ProductColour = data.ProductColour,
                    ProductCompany = data.ProductCompany,
                    ProductPostedDate = data.ProductPostedDate.ToString(),
                    ProductQuantity = int.Parse(data.ProductQuentity),
                    ProductDescription = data.ProductDescriptioon,
                    ProductPrice = Convert.ToDecimal(data.ProductPrice),
                    ImageName = fileName,
                };
                context.Products.Add(insertData);
                var result = context.SaveChanges();
                return result > 0;
            }
        }
        public List<Product> SelectAllProduct()
        {
            using (var context = new EcommerceEntities2())
            {

                var data = context.Products.ToList();
                return data;
            }

        }
        public Product GetProductById(string id)
        {
            var productId = Convert.ToInt32(id);
            using (var context = new EcommerceEntities2())
            {
                var data = context.Products.FirstOrDefault(x => x.ProductId == productId);
                return data;
            }
        }
        public bool UpdateProduct(Product updatedData)
        {
            using (var context = new EcommerceEntities2())
            {
                var data = context.Products.FirstOrDefault(x => x.ProductId == updatedData.ProductId);
                if (data != null)
                {
                    data.ProductName = updatedData.ProductName;
                    data.ProductQuantity = updatedData.ProductQuantity;
                    data.ProductColour = updatedData.ProductColour;
                    data.ProductPrice = updatedData.ProductPrice;
                    data.ProductPostedDate = updatedData.ProductPostedDate;
                    data.ProductDescription = updatedData.ProductDescription;
                    data.ProductCompany = updatedData.ProductCompany;

                    context.Products.AddOrUpdate(data);
                    var result = context.SaveChanges();
                    return result > 0;
                }
                return false;
            }
        }
        public bool DeletePruduct(string id)
        {
            var productId = Convert.ToInt32(id);
            using (var context = new EcommerceEntities2())
            {
                var data = context.Products.FirstOrDefault(x => x.ProductId == productId);
                if (data != null)
                {
                    context.Products.Remove(data);
                    var result = context.SaveChanges();
                    return result > 0;

                }
                return false;
            }

        }
        //public int AdminLogin(string username, string password)
        //{
        //    using (var context = new EcommerceEntities2())
        //    {

        //        var admin = context.Admin_Details.FirstOrDefault(x => x.Email == username);


        //        if (admin != null && admin.Password == password) 
        //        {
        //            return admin.AdminId;
        //        }

        //        return 0; 
        //    }
        //}



        public int AdminLogin(string userName, string password)
        {
            using (var context = new EcommerceEntities2())
            {
                var datachek = context.Admin_Details.FirstOrDefault(x => x.Email == userName && x.Password == password);
                if (datachek != null)

                {
                    return datachek.AdminId;
                }
                return 0;
            }
        }

    }
}