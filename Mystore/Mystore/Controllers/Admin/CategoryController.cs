using Microsoft.AspNetCore.Mvc;
using BE;
using BLL;
using DAL;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;
using System;




namespace Mystore.Controllers.Admin
{
    public class CategoryController : Controller
    {
        private IWebHostEnvironment Environment;
        public CategoryController(IWebHostEnvironment _environment)
        {
            Environment = _environment;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
;       }
        [HttpPost]
        public IActionResult Create(category category)
        {
            blcategory ba = new blcategory();
            category c = new category();


            c.title = category.title;
            c.subtitle = category.subtitle;

            ba.Create(c);
            return View();
        }
        public IActionResult showall()
        {
            blcategory blp = new blcategory();
            db db = new db();
            ViewBag.category = blp;
            return View(blp.getskip(0));
        }
        public IActionResult Search(string searchcategory)
        {
            blcategory blc = new blcategory();
            List<category> lc = blc.search(searchcategory);
            ViewBag.category = lc;
            return View("search");
        }
      
    }
}
