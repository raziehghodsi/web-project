using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BLL;


namespace Mystore.ViewComponents
{
    public class MainSliderViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            bllproduct blp = new bllproduct();
            return View(blp.getallbycompani());
        }
    }
}
