using System.Collections.Generic;
using DAL;
using BE;

namespace BLL
{
    public class blcompani
    {
        public void create(compani compani)
        {
            dacompani dac = new dacompani();
            dac.create(compani);
        }
        public List<compani> readall()
        {
            dacompani dac = new dacompani();
            return dac.readall();
        }
        public List<compani> readallbyproduct()
        {
            dacompani dac = new dacompani();
            return dac.readallbyproduct();
        }
        public List<compani> getskip(int c)
        {
            dacompani dac = new dacompani();
            return dac.getskip(c);
            
        }
        public List<compani> searchcompani(string s)
        {
            dacompani dac = new dacompani();
            return dac.searchcompani(s);
        }
        public compani searchbyid(int id)
        {
            dacompani dac = new dacompani();
            return dac.searchbyid(id);
        }
        public List<compani> searchbyids(List<int> ids)
        {
            dacompani dac = new dacompani();
            return dac.searchbyids(ids);
        }
        public int gettotal()
        {
            dacompani dac = new dacompani();
            return dac.gettotal();
        }
        public void update(compani c)
        {
            dacompani dac = new dacompani();
            dac.update(c);
        }
        public compani pricecompani(int price)
        {
            dacompani dac = new dacompani();

            return dac.pricecompani(price);

        }
    }
}
