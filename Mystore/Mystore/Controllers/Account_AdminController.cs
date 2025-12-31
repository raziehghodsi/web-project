using BE;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mystore.Models;
using System.Threading.Tasks;

namespace Mystore.Controllers
{
    public class Account_AdminController : Controller
    {
        private RoleManager<IdentityRole> roleManager;
        private UserManager<UserApp> userManager;
        private SignInManager<UserApp> signInManager;

        //public AccountController(SignInManager<UserApp> signInManager)
        public Account_AdminController(UserManager<UserApp> userManager, SignInManager<UserApp> signInManager, RoleManager<IdentityRole> roleManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        public async Task<IActionResult> RegisterAdmin()
        {
            return View();
        }
        [HttpPost] 
       // [Authorize(Roles ="Admin")]
        public async Task<IActionResult> RegisterAdmin(RegisterModel model)
        {
            var user =await userManager.FindByNameAsync(model.username);

            if (user!=null)
            {
                ModelState.AddModelError("","نام کاربری موجود میباشد");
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
               
            
            return RedirectToAction("PanelAdmin","Home");
        }

        public async Task<IActionResult> LoginAdmin()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        //[Authorize(Roles ="Admin")]
        public async Task<IActionResult> LoginAdmin(RegisterModel model)
        {
            var user = await userManager.FindByNameAsync(model.username);

            if (user==null)
            {
                ModelState.AddModelError("", "کاربری با این نام پیدا نشد");
                return View(model);
            }
          
            var signInResult = await signInManager.PasswordSignInAsync(user, model.password, true, false);
            
            if (!signInResult.Succeeded)
            {
                ModelState.AddModelError("", "کاربری با این نام و پسورد پیدا نشد");
                return View(model);
            }
            else 
            {
                return RedirectToAction("PanelAdmin", "Home");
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
