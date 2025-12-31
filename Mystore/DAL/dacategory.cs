using BE;
using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class dacategory
    {
        public void Create(category ca)
        {
            db db = new db();
            db.Categories.Add(ca);
            db.SaveChanges();
        }

        public List<category> showall()
        {
            db db = new db();
            var q = from i in db.Categories select i;
            return q.ToList();
        }
        public List<category> getskip(int c)
        {
            int t = c * 10;
            db db = new db();
            var q = db.Categories.Skip(t).Take(10);
            return q.ToList();

        }
        public List<category> search(string tags)
        {
            List<category> ca = new List<category>();
            foreach(var item in tags)
            {
                db db = new db();
                var q = from i in db.Categories where 
                        i.title.Contains(tags.ToString())
                        ||
                        i.subtitle.Contains(tags.ToString())
                        select i;
                ca = ca.Concat(q.ToList()).ToList();

            }
            return ca;

        
        }
    }
}
