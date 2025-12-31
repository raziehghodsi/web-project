using BE;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;



namespace DAL
{
    public class daproduct
    {
        public void create(Product p)
        {
            db db = new db();
            db.Products.Add(p);
            db.SaveChanges();

        }
        public List<Product> getall()
        {
            db db = new db();
            var p = from i in db.Products select i;
            return p.ToList();
        }
        public List<Product> getallbycompani()
        {
            db db = new db();
            var p = from i in db.Products
                    .Include(s=>s.product_Companis).ThenInclude(s=>s.compani)
                    select i;
            return p.ToList();
        }

        public Product readbyid(int id)
        {
            db db = new db();
            var q = from i in db.Products                   
                    where i.id == id
                    select i;
            return q.SingleOrDefault();
        }
        public List<Product> SearchByIds(List<int> ids)
        {
            db db = new db();
            var q = from i in db.Products where ids.Contains(i.id) select i;
            return q.ToList();
        }

        public List<Product> Search(string tages)
        {
            List<Product> pro=new List<Product>();        
            foreach(var item in tages)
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
     
        public void update(Product p)
        {
            db db = new db();
            var pro = from i in db.Products where i.id == p.id select i;
            Product pn = new Product();
            pn = pro.Single();
            pn.name = p.name;
            pn.category = p.category;
            pn.price = p.price;
            pn.pic = p.pic;
            db.SaveChanges();
        } 
        public int gettotal()
        {
            db db = new db();
            return db.Products.Count();
        }
        public List<Product> getskip(int c)
        {
            int t = c * 10;
            db db = new db();
            var q = db.Products.Skip(t).Take(10);
            return q.ToList();
        }
     
       public void delete(int id)
        {
            db db = new db();
            Product pro = db.Products.Find(id);
            if(pro!=null)
            db.Products.Remove(pro); 
            db.SaveChanges();
           
            
        }
        public Product Detailsproduct(int id)
        {
            db db = new db();
            var q = (from i in db.Products where (i.id == id) select i).SingleOrDefault();
            return new Product
            {
                id=q.id,
                name=q.name,
                category=q.category,
                pic=q.pic,
                price=q.price,
                product_Companis=q.product_Companis
            };
        }
        public Product detailsproductbycompani(int id)
        {
            db db = new db();
            var p = (from i in db.Products
                     .Include(s => s.product_Companis).ThenInclude(s => s.compani)
                    select i).Single();
            return p;
        }
    }

}
