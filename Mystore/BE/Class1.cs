using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace BE
{
    public class Product
    {
        
        public int id { get; set; }

        [Display(Name ="نام")]
        public string name { get; set; }

        public string category { get; set; }
        public int price { get; set; }
        public string pic { get; set; }
        public List<product_compani>product_Companis { get; set; }
        public List<Order_Product> Order_Products { get; set; }

       
    }
    public class compani
    {
        public int id { get; set; }
        public string name { get; set; }
        public string codetejari { get; set; }
        public int workexprience { get; set; }
        public string videointro { get; set; }
        public string pic { get; set; }
        public List<product_compani>product_Companis { get; set; }
    }
    public class product_compani
    {
        public int id { get; set; }
        public Product product { get; set; }
        public compani compani { get; set; }
    }
    public class UserApp :IdentityUser
    {
       
        public string firstname { get; set; }
        public string lastname { get; set; }

      
    }
    public class AdminApp:IdentityRole
    {

        public string firstname { get; set; }
        public string lastname { get; set; }
        public string Email { get; set; }
    }
    public class category
    {

        public int id { get; set; }        
        public string title { get; set; }
        public string subtitle { get; set; }
    }
    public class Order
    {
        public int id { get; set; }
        public string UserId { get; set; }
        public UserApp user { get; set; }
        public float totalprice { get; set; }
        public List<Order_Product> Order_Products { get; set; }
        public OrderItem OrderItem { get; set; }

    }
    public class OrderItem
    {
        public int id { get; set; }
        public int Orderid { get; set; }
        public int Productid { get; set; }
        public int count { get; set; }
        public Order order { set; get; }
    }
  
    public class Order_Product
    {
        public int id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public Order order { get; set; }
        public Product product { get; set; }
      
    }
}
