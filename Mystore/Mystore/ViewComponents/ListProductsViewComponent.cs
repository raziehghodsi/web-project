using Microsoft.AspNetCore.Mvc;
using BLL;
using System.Threading.Tasks;

namespace Mystore.ViewComponents
{
    public class ListProductsViewComponent:ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            bllproduct blp = new bllproduct();
            var pro = blp.getallbycompani();
            return View(pro);

        }
    }
}
