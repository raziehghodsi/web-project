using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Mystore
{
    public class Uploadfile
    {
        public readonly IWebHostEnvironment _webhostenviroment;

        public Uploadfile()
        {
        }

        public Uploadfile(IWebHostEnvironment webhostenviroment)
        {
            _webhostenviroment = webhostenviroment;
        }
        public string Upload(IFormFile file)
        {
            if (file == null) return "";
            var path = _webhostenviroment.WebRootPath + "\\images\\product\\" + file.FileName;
            using var f = System.IO.File.Create(path);
            file.CopyTo(f);
            return file.FileName;


        }
      
        public string uploadvideos(IFormFile file)
        {
            if (file == null) return "";
            var path = _webhostenviroment.WebRootPath + "\\videos\\compani\\" + file.FileName;
            using var f = System.IO.File.Create(path);
            file.CopyTo(f);


            path = path.Split("wwwroot")[1];

            return path;

        }

    }
}
