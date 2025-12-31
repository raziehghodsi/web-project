using BE;
using System.Collections.Generic;

namespace Mystore.Models
{
    public class Order
    {
        public int id { get; set; }
        public int count { get; set; }
        public UserApp user { get; set; }
        public float totalprice { get; set; }
        public List<Order_Product> Order_Products { get; set; }
    }
}
