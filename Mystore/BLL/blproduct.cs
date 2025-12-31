using BE;
using DAL;
using System.Linq;
using System.Collections.Generic;
using System;

namespace BLL
{
    public class bllproduct
    {
        public void create(Product product)
        {
            daproduct p = new daproduct();

            p.create(product);

        }
        public List<Product> getall()
        {
            daproduct dap = new daproduct();
            return dap.getall();

        }
        public List<Product> getallbycompani()
        {
            daproduct dap = new daproduct();
            return dap.getallbycompani();

        }

       
        public Product readbyid(int id)
        {
            daproduct dap = new daproduct();
            return dap.readbyid(id);
        }
     
        public List<Product> SearchByIds(List<int> ids)
        {
            daproduct dap = new daproduct();
            return dap.SearchByIds(ids);
        }

        public void update(Product p)
        {
            daproduct dal = new daproduct();
            dal.update(p);
        }
        public int gettotal()
        {
            daproduct p = new daproduct();
            return p.gettotal();
        }
        public List<Product> getskip(int c)
        {
            daproduct p = new daproduct();
            return p.getskip(c);
        }

        public List<Product> Search(string tags)
        {
            daproduct pr = new daproduct();
            List<Product> pe = pr.Search(tags);
           
            return pe.ToList();
        }
        public void delete(int id)
        {
            daproduct dal = new daproduct();
            dal.delete(id);
        }
        public Product Detailsproduct(int id)
        {
            daproduct dap = new daproduct();
            return dap.Detailsproduct(id);
        }
        public Product detailsproductbycompani(int id)
        {
            daproduct dap = new daproduct();
            return dap.detailsproductbycompani(id);
        }


    }
}
