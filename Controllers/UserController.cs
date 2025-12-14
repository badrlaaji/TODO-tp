using Microsoft.AspNetCore.Mvc;
using TODO_tp.ViewModels;

namespace TODO_tp.Controllers
{
    public class UserController : Controller
    {
        public IActionResult LoginForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LoginForm(UserVM u)
        {
            if (ModelState.IsValid)
            {
                string password = new string(u.Password.Reverse().ToArray());
                if (u.Login == password)
                {
                    HttpContext.Session.SetString("isAuth", "");
                    return RedirectToAction("Index", "Home");
                }
            }
            return View("LoginForm");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("LoginForm");
         }








    }
}
