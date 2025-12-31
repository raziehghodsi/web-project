using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace Mystore.Models
{
    public class compani
    {
        public int id { get; set; }
        public string name { get; set; }
        public string codetejari { get; set; }
        public int workexprience { get; set; }
        public IFormFile? videointro { get; set; }
        public IFormFile pic { get; set; }
        public string videourl { get; set; }
        public List<int> products { get; set; }

    }
   

}
