using System;
using System.Collections.Generic;
using BE;
using DAL;

namespace BLL
{
    public class blcategory
    {
        public void Create(category ca)
        {
            dacategory da = new dacategory();
            da.Create(ca);
        }
        public List<category> showall()
        {
            dacategory da = new dacategory();
            return da.showall();
        }

        public List<category> getskip(int c)
        {
            dacategory p = new dacategory();
            return p.getskip(c);
        }
        public List<category> search(string tags)
        {
            dacategory da = new dacategory();
            return da.search(tags);
        }

       
    }
}