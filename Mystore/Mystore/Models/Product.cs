using BE;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Mystore.Models
{
    public class Product
    {

        public int id { get; set; }
        public string name { get; set; }
        public string category { get; set; }
        public int price { get; set; }
        public IFormFile pic { get; set; }
        public List<product_compani> product_Companis { get; set; }


    }
}
