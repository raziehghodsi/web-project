//using Microsoft.AspNet.Identity.EntityFramework;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using BE;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNet.Identity;
//using Mystore.Models;

//namespace Mystore.Controllers.Admin
//{
//    public class ManageRoleController : Controller
//    {
//        private RoleManager<AdminApp> _roleManager;
//        public ManageRoleController(RoleManager<AdminApp> roleManager)
//        {
//            _roleManager = roleManager;
//        }
//        // GET: ManageRoleController
//        public ActionResult Index()
//        {
//            var roles = _roleManager.Roles.ToList();
//            return View(roles);
//        }

//        // GET: ManageRoleController/Details/5
//        public ActionResult Details(int id)
//        {
//            return View();
//        }

//        // GET: ManageRoleController/Create
//        public ActionResult AddRole()
//        {
//            return View();
//        }

//        // POST: ManageRoleController/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> AddRole(AddRoleModel model)
//        {
//            //if (string.IsNullOrEmpty(name)) return NotFound();
//            //var role = new IdentityUser(name);
//            //var result = await _roleManager.CreateAsync(role);
//            //if (result.succeeded) return RedirectToAction("Index");
//            //foreach (var error in result.Errors)
//            //{
//            //    ModelState.AddModelError(string.Empty, error.Description);
//            //}
//            //return View();
//            var admin = await UserManager.FindByNameAsync(model.username);

//            if (admin != null)
//            {
//                ModelState.AddModelError("", "نام کاربری موجود میباشد");
//                return View(model);
//            }

         
//            var usernew = new AdminApp
//            {
//                Name = model.name,
//                Email = model.email
//            };

//            var result = await userManager.CreateAsync(usernew, model.password);


//            return RedirectToAction("Index", "Home");
//        }

//        // GET: ManageRoleController/Edit/5
//        public ActionResult Edit(int id)
//        {
//            return View();
//        }

//        // POST: ManageRoleController/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Edit(int id, IFormCollection collection)
//        {
//            try
//            {
//                return RedirectToAction(nameof(Index));
//            }
//            catch
//            {
//                return View();
//            }
//        }

//        // GET: ManageRoleController/Delete/5
//        public ActionResult Delete(int id)
//        {
//            return View();
//        }

//        // POST: ManageRoleController/Delete/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Delete(int id, IFormCollection collection)
//        {
//            try
//            {
//                return RedirectToAction(nameof(Index));
//            }
//            catch
//            {
//                return View();
//            }
//        }
//    }
//}
