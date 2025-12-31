using BE;
using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class daproductBase
    {
        public List<Product> Search(List<string> tages)
        {
            List<Product> pro = new List<Product>();
            foreach (var item in tages)
            {
                db db = new db();
                var s = from i in db.Products
                        where i.name.Contains(item.ToString()) ||
                        i.category.Contains(item.ToString())
                        select i;
                pro = pro.Concat(s.ToList()).ToList();
            }
            return pro;
        }
    }
}