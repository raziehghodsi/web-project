using BE;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace DAL
{
    public class daorder
    {
        public void Create(Order order)
        {
            db db = new db();
            db.Orders.Add(order);
            db.SaveChanges();
        }
        public List<Order> getall()
        {
            db db = new db();
            var q = from i in db.Orders select i;
            return q.ToList();
        }
        public int gettotal()
        {
            db db = new db();
            return db.Orders.Count();
        }
        public List<Order> getskip(int t)
        {
            int c = t * 10;
            db db = new db();
            var q =db.Orders.Skip(c).Take(10);
            return q.ToList();
        }
        public Order searchbyid(int id)
        {
            db db = new db();
            var q = from i in db.Orders where (i.id == id) select i;
            return q.SingleOrDefault();
        }
    }
}
