using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BLL;
using Microsoft.AspNetCore.Identity;
using BE;
using DAL;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mystore.Controllers
{
    public class PaymentController : Controller
    {
        private UserManager<UserApp> usermanager;
        public IActionResult Index()
        {
            return View();

        }
        public PaymentController(UserManager<UserApp> userManager)
        {
            this.usermanager = userManager;
        }

        public async Task<IActionResult> Payment(List<Product> products)
        {
            db db = new db();
            var ProductIds = new List<int>();

            if (HttpContext.Session.GetString("basket") != null)
            {
                ProductIds =
                 JsonConvert.DeserializeObject<List<int>>(HttpContext.Session.GetString("basket")).ToList();
            }

            bllproduct blp = new bllproduct();
            var Products = blp.SearchByIds(ProductIds);

            var user = await usermanager.FindByNameAsync(User.Identity.Name);

            blorder blo = new blorder();

            var orderproduct = new List<Order_Product>();

            foreach (var item in products)
            {
                orderproduct.Add(new Order_Product { ProductId = item.id });
            }

            blo.Create(new Order
            {

                Order_Products = orderproduct,
                totalprice = products.Sum(s => s.price),

                UserId = user.Id


            });
            // return RedirectToAction("Payment", "Payment", new { message = "پرداخت با موفقیت انجام شد" });
            return View();
        }
    }

}
//        public class OrderByCount
//        {
//            public int Id { get; set; }

//            [NotMapped] // این ویژگی در دیتابیس ذخیره نمی‌شود
//            public Dictionary<int, int> BasketItems { get; set; } = new Dictionary<int, int>();

//            public string BasketItemsJson
//            {
//                get => JsonConvert.SerializeObject(BasketItems);
//                set => BasketItems = string.IsNullOrEmpty(value) ? new Dictionary<int, int>() : JsonConvert.DeserializeObject<Dictionary<int, int>>(value);
//            }
//        }

//        public IActionResult ShowBasket()
//        {
//            db db = new db();


//            var basketlist = new Dictionary<int, int>();

//            if (HttpContext.Session.GetString("basket") != null)
//            {
//                basketlist = JsonConvert.DeserializeObject<Dictionary<int, int>>(HttpContext.Session.GetString("basket"));
//            }

//            // فرض کنیم مدل `Product` داریم که اطلاعات محصول را نگه می‌دارد
//            var products = db.Products
//                           .Where(p => basketlist.Keys.Contains(p.id))
//                           .Select(p => new
//                           {
//                               p.id,
//                               p.name,
//                               p.price,
//                               Quantity = basketlist[p.id]
//                           })
//                           .ToList();

//            return View("ProfileCustomer");
//        }

//    }
//}
