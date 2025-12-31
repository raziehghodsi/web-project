using System;
using System.Collections.Generic;
using System.Text;
using BE;
using DAL;

namespace BLL
{
    public class blorder
    {
        public void Create(Order order)
        {
            daorder dao =new daorder();
            dao.Create(order);        

        }
        public List<Order> getall()
        {
            daorder dao = new daorder();
            return dao.getall();
        }
        public int gettotal()
        {
            daorder dao = new daorder();
            return dao.gettotal();

        }
        public List<Order> getskip(int t)
        {
            daorder dao = new daorder();
            return dao.getskip(t);
        }
        public Order searchbyid(int id)
        {
            daorder dao = new daorder();
            return dao.searchbyid(id);

        }
    }
}
