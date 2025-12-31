using Microsoft.AspNetCore.Mvc;
using BE;
using BLL;
using DAL;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System;
using Mystore.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace Mystore.Controllers.Admin
{
    public class ProductController : Controller
    {

        private IWebHostEnvironment Environment;



        public ProductController(IWebHostEnvironment _environment)
        {
            Environment = _environment;


        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult create()
        {

            return View();
        }

        [HttpPost]
        public void create(Models.Product product)
        {

            bllproduct blp = new bllproduct();
            BE.Product p = new BE.Product();
            p.name = product.name;
            p.category = product.category;
            p.price = product.price;

            Uploadfile uf = new Uploadfile(Environment);
            p.pic = uf.Upload(product.pic);
            blp.create(p);

        }


        //public IActionResult Create(ProductViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        // Handle the file
        //        if (model.Pic != null && model.Pic.Length > 0)
        //        {
        //            using (var stream = new MemoryStream())
        //            {
        //                model.Pic.CopyTo(stream);
        //                var fileBytes = stream.ToArray();
        //                // Save the fileBytes to the database or file system
        //            }
        //        }
        //        // Save other product details
        //    }
        //    return View(model);
        //}


        public IActionResult showall()
        {
            bllproduct blp = new bllproduct();
            db db = new db();
            return View(blp.getskip(0));
        }
        public IActionResult getskip(int c)
        {
            bllproduct blp = new bllproduct();

            return View("showall", blp.getskip(c));
        }

        public IActionResult Search(string searchpro)
        {
            bllproduct blp = new bllproduct();
            List<BE.Product> p = blp.Search(searchpro);
            ViewBag.products = p;
            return View("Search");
        }

        public List<BE.Product> getall()
        {
            bllproduct blp = new bllproduct();
            return blp.getall();
        }
        public List<BE.Product> getallbycompani()
        {
            bllproduct blp = new bllproduct();
            ViewBag.productbycompani = blp.getallbycompani();
            return blp.getallbycompani();
        }
        public BE.Product readbyid(int id)
        {
            bllproduct blp = new bllproduct();
            ViewBag.product = blp.readbyid(id);
            return readbyid(id);
        }
        public void update(Models.Product pro)
        {
            bllproduct bll = new bllproduct();

            BE.Product p = new BE.Product();

            p.id = pro.id;
            p.name = pro.name;
            p.category = pro.category;
            p.price = pro.price;
            Uploadfile upf = new Uploadfile(Environment);
            p.pic = upf.Upload(pro.pic);
            bll.update(p);

        }
        //[Authorize]
        public IActionResult DetailsProduct(int id)
        {
            db db = new db();
            var product = db.Products.Find(id);           
            ViewBag.productbyid = product;

            return View(product);
        }
        public IActionResult product(int id)
        {
            var model = new daproduct().readbyid(id);
            return View("DetailsProduct",model);
        }
        public IActionResult delete(int id)
        {
            db db = new db();
            bllproduct blp = new bllproduct();
            blp.delete(id);
            db.SaveChanges();
            return RedirectToAction("showall");
        }
        //public IActionResult ProductDetails(int id)
        //{
        //    var model = productripository.GetProductById(id);
        //    ViewBag.ID = id;
        //    return View(model);

        //}
        //public IActionResult ProducDetails(int id)
        //{
        //    return View("ProductDetails", new { id = id });
        //}


       



    }
}