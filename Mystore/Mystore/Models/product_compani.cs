using Mystore.Models;

namespace Mystore.Models
{
    public class product_compani
    {
        public int id { get; set; }
        public Product product { get; set; }
        public compani compani { get; set; }
    }
}
