using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGeneration.Contracts.Messaging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mystore.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        public IActionResult Index(string ShowBasket, string message = null)
        {
            ViewData["ShowBasket"] = ShowBasket;
            if (!string.IsNullOrWhiteSpace(message))
            {

                ViewBag.SuccessPayment = message;
            }
            //ViewBag.SuccessPayment = message;

            return View();
        }

        //public IActionResult Profile(string ShowBasket,string message=null)
        //{
        //    ViewBag.ShowBasket = ShowBasket;
        //    if (!string.IsNullOrWhiteSpace(message))
        //    {

        //        ViewBag.SuccessPayment = message;
        //    }
        //    return View();
        //}

       
    }
}
