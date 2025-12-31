using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BLL;

namespace Mystore.ViewComponents
{
    public class BannerViewComponent:ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            blcompani blc = new blcompani();
            return View(blc.readall());

        }
    }
}
