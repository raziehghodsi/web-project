using BLL;
using Microsoft.AspNetCore.Mvc;
using BE;
using DAL;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;
using Mystore.Models;



namespace Mystore.Controllers.Admin
{
    public class CompaniController : Controller
    {
        private IWebHostEnvironment Environment;
        public CompaniController(IWebHostEnvironment _environment)
        {
            Environment = _environment;
        }

        public ActionResult Index()
        {        
            return View();
        }

        // GET: CompaniController/Details/5
        public IActionResult showall()
        {
            blcompani blc = new blcompani();
            db db = new db();
            return View(blc.getskip(0));
        }
    
        public IActionResult getskip(int c)
        {
            blcompani blc = new blcompani();         
            return View("showall", blc.getskip(c));
        }
        public IActionResult Search(string s)
        {
            blcompani blc = new blcompani();

            List<BE.compani> ll = blc.searchcompani(s);
            ViewBag.companis = ll;

            return View("getall");
        }
    
      
        public ActionResult create()
        {
            bllproduct blp = new bllproduct();
            ViewBag.products = blp.getall();

            return View("create");
        }
        public IActionResult getall()
        {      
            blcompani blc = new blcompani();
            ViewBag.companis = blc.readall();
            return View("getall");
        }
      
        [HttpPost]
        public void create(Models.compani com)
        {
            blcompani blc = new blcompani();
            BE.compani c = new BE.compani();
            c.name = com.name;
            c.codetejari = com.codetejari;
            c.workexprience =com.workexprience;
          
            Uploadfile upf = new Uploadfile(Environment);
            c.pic = upf.Upload(com.pic);
            c.videointro =upf.uploadvideos(com.videointro);
            blc.create(c);
                
        }
   
        public void update(Models.compani com)
        {
            blcompani blc = new blcompani();
            BE.compani c = new BE.compani();
            c.name = com.name;
            c.codetejari = com.codetejari;
            c.workexprience = com.workexprience;

            Uploadfile upf = new Uploadfile(Environment);

            if (com.pic != null)
                c.pic = upf.Upload(com.pic);

            Uploadfile upf1 = new Uploadfile(Environment);

            if (com.videointro != null)
            c.videointro = upf1.uploadvideos(com.videointro);
            blc.update(c);
        }
        public IActionResult edit(int id)
        {
            blcompani blc = new blcompani();
            var becompani = blc.searchbyid(id);

            bllproduct blp= new bllproduct();
            ViewBag.products = blp.getall();

            var modelcompani = new Models.compani
            {
                name = becompani.name,
                codetejari = becompani.codetejari,
                workexprience = becompani.workexprience,
                id = becompani.id,               
               
                videourl = becompani.videointro,
                products = becompani.product_Companis.Select(i => i.product.id).ToList()
            };

            return View(modelcompani);
        }
        //public IActionResult details(int id)
        //{
        //    dacompani dac = new dacompani();
        //    compani cc = new compani();
        //    cc = dac.searchbyid(id);            
            
        //    return View(cc);
        //}
        public IActionResult pricecompani(int price)
        {
            dacompani dac = new dacompani();
            return (IActionResult)dac.pricecompani(price);
        }
       


    }
}
