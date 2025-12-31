using BLL;
using Microsoft.AspNetCore.Mvc;
using Mystore.Models;
using System.Threading.Tasks;
using Mystore.Models;

namespace Mystore.ViewComponents
{
    //public class ProductDetailsViewComponent:ViewComponent
    //{
    //    private readonly ProductRipository _productRipository;
    //    public ProductDetailsViewComponent(ProductRipository productRipository)
    //    {
    //        _productRipository = ProductRipository;
    //    }
    //    public async Task<IViewComponentResult>InvokeAsync(int id)
    //    {
    //        ViewBag.ID = id;
    //        var pro = _productRipository.GetProductById(id);
    //        return View(pro);

    //    }
    //}


    public class DetailsProductViewComponent : ViewComponent
    {

        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            bllproduct blp = new bllproduct();
            var pro = blp.Detailsproduct(id);
            return View(pro);

        }
    }
}
