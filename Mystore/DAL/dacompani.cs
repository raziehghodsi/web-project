using System.Collections.Generic;
using System.Linq;
using BE;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class dacompani
    {
        public void create(compani c)
        {
            db db = new db();
            db.companis.Add(c);
            db.SaveChanges();
        }
        public List<compani> readall()
        {          
            db db = new db();
            var q = from i in db.companis select i;           

            return q.ToList();
        }
        public List<compani> readallbyproduct()
        {
            db db = new db();
            var q = from i in db.companis
                    .Include(i => i.product_Companis)
                    .ThenInclude(i => i.product)
                    select i;
            return q.ToList();
        }
       
        public List<compani> getskip(int c)
        {
            int t = c * 10;

            db db = new db();
            var s = db.companis.Skip(c).Take(10);
            return s.ToList();
        }
        //public product details(int id)
        //{
        //    daproduct dap = new daproduct();
           
        //    return dap.details(id);
        //}
        public List<compani> searchcompani(string tags)
        {
            int n = 0;
            db db = new db();
            
                var s = from i in db.companis where i.name.Contains(tags.ToString()) || (int.TryParse(tags,out n)?i.workexprience == n:false) select i;

            
            return s.ToList();
        }
        public compani searchbyid(int id)
        {
            db db = new db();
            var q = from i in db.companis
                    .Include(i => i.product_Companis).ThenInclude(i => i.product)
                    where i.id == id
                    select i;
            return q.SingleOrDefault();
        }
        public List<compani> searchbyids(List<int> ids)
        {
            db db = new db();
            var q = from i in db.companis
                    where ids.Contains(i.id)
                    select i;
            return q.ToList();
        }

        public int gettotal()
        {
            db db = new db();
            return db.companis.Count();            
        }
      
        public void update(compani c)
        {
            db db = new db();
            var d = from i in db.companis
                    where i.id == c.id
                    select i;
            var q = d.Single();
            q.name = c.name;
            q.codetejari = c.codetejari;
            q.workexprience = c.workexprience;
            q.pic = c.pic;
            q.videointro = c.videointro;

            db.SaveChanges();
        }
        public compani pricecompani(int price)
        {
            db db = new db();
            var q = from i in db.companis.Include(i=>i.product_Companis)
                    .ThenInclude(i => i.product.price)
                    select i;
            
            return q.SingleOrDefault();

        }
       
    }
}
