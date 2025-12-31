using BE;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mystore.Models;
using System.Threading.Tasks;

namespace Mystore.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<UserApp> userManager;
        private readonly SignInManager<UserApp> signInManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public AccountController(UserManager<UserApp> userManager, SignInManager<UserApp> signInManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.roleManager = roleManager;
        }
        public async Task<IActionResult> Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            var user = await userManager.FindByNameAsync(model.username);

            if (user != null)
            {
                ModelState.AddModelError("", "نام کاربری موجود میباشد");
                return View(model);
            }

            if (model.password != model.passwordtwo)
            {
                ModelState.AddModelError("", "پسورد همسان نیست");
                return View(model);
            }
            var usernew = new UserApp
            {
                UserName = model.username,
                firstname = model.firstname,
                lastname = model.lastname,
                Email = model.email
            };

            var result = await userManager.CreateAsync(usernew, model.password);


            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> Login()
        {
            return View();
        }
        //[HttpPost]

        //public async Task<IActionResult> Login(RegisterModel model)
        //{
        //    var user = await userManager.FindByNameAsync(model.username);

        //    if (user == null)
        //    {
        //        ModelState.AddModelError("", "کاربری با این نام پیدا نشد");
        //        return View(model);
        //    }
        //    var signInResult = await signInManager.PasswordSignInAsync(user, model.password, true, false);

        //    if (!signInResult.Succeeded)
        //    {
        //        ModelState.AddModelError("", "کاربری با این نام و پسورد پیدا نشد");
        //        return View(model);
        //    }
        //    else
        //    {
        //        return RedirectToAction("Payment", "Payment");
        //    }

        //}





        [HttpPost]
        public async Task<IActionResult> Login(RegisterModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await userManager.FindByNameAsync(model.username);
            if (user == null)
            {
                ModelState.AddModelError("", "کاربری با این نام یافت نشد");
                return View(model);
            }

            var signInResult = await signInManager.PasswordSignInAsync(user, model.password, true, false);

            if (!signInResult.Succeeded)
            {
                ModelState.AddModelError("", "نام کاربری یا رمز عبور اشتباه است");
                return View(model);
            }

            // اگر returnUrl مقدار داشت، به همان صفحه هدایت شود، در غیر این صورت به صفحه پرداخت برود
            return RedirectToLocal(returnUrl ?? Url.Action("Payment", "Payment"));
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home"); // در صورت نامعتبر بودن URL، به صفحه اصلی هدایت می‌شود
            }
        }



        public async Task<IActionResult> Logout()
        {

            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");

        }

        public IActionResult Index()
        {
            return View();
        }

    }
}
