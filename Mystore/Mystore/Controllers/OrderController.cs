using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mystore.Models;
using BE;
using System;

namespace Mystore.Controllers
{
    public class OrderController : Controller
    {
        public async Task<IActionResult> Addtobasketlist(int productId)
        {
            var basketlist = new List<int>();

            if (HttpContext.Session.GetString("basket") != null)
            {
                basketlist =
                 JsonConvert.DeserializeObject<List<int>>(HttpContext.Session.GetString("basket")).ToList();
            }
            basketlist.Add(productId);

            HttpContext.Session.SetString("basket", JsonConvert.SerializeObject(basketlist));
            return RedirectToAction("DetailsProduct", "Product", new { id = productId });

        }

        //public async Task<IActionResult> AddToBasketListByCount(int Id, int Count = 1)
        //{
        //    var basketList = new List<OrderItem>();
        //    // var basketList = new List<OrderItem>(Id = Convert.ToInt32(Id) ); // مقدار را به صورت دستی تنظیم کنید


        //    // بازیابی لیست از سشن
        //    if (HttpContext.Session.GetString("basket") != null)
        //    {
        //        basketList = JsonConvert.DeserializeObject<List<OrderItem>>(HttpContext.Session.GetString("basket"));
        //    }

        //    // بررسی وجود محصول در لیست
        //    var existingItem = basketList.FirstOrDefault(x => x.id == Id);
        //    if (existingItem != null)
        //    {
        //        existingItem.count += Count; // افزایش تعداد
        //    }
        //    else
        //    {
        //        basketList.Add(new OrderItem
        //        {
        //            id = Id,
        //            count = Count
        //        });
        //    }

        //    // ذخیره لیست در سشن
        //    HttpContext.Session.SetString("basket", JsonConvert.SerializeObject(basketList));

        //    return RedirectToAction("Payment", "Payment", new OrderItem { id = Id });
        //}

        public async Task<IActionResult> AddToBasketListByCount(int id)
        {
            // سبد خرید را از سشن دریافت کنیم
            var basketlist = new Dictionary<int, int>();

            if (HttpContext.Session.GetString("basket") != null)
            {
                basketlist = JsonConvert.DeserializeObject<Dictionary<int, int>>(HttpContext.Session.GetString("basket"));
            }

            // اگر محصول در سبد خرید موجود است، تعداد آن را افزایش بده
            if (basketlist.ContainsKey(id))
            {
                basketlist[id]++;
            }
            else
            {
                basketlist.Add(id, 1); // در غیر این صورت مقدار اولیه ۱ بده
            }

            // ذخیره سبد خرید در سشن
            HttpContext.Session.SetString("basket", JsonConvert.SerializeObject(basketlist));

            return RedirectToAction("DetailsProduct", "Product", new { id = id });
        }





    }
}
