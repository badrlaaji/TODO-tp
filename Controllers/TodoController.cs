using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TODO_tp.Mappers;
using TODO_tp.Models;
using TODO_tp.Services;
using TODO_tp.ViewModels;
using TODO_tp.Controllers;


namespace TODO_tp.Controllers
{
    public class TodoController : Controller
    {
        ISessionManagerService session;

        public TodoController(ISessionManagerService session)
        {
            this.session = session;
        }
        public IActionResult Index()
        {
            if(HttpContext.Session.GetString("isAuth") == null)
            {
                return RedirectToAction("LoginForm", "UserController");
            }
            List < Todo > listTodo= session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = listTodo.Count;
            return View();
        }

        public IActionResult Add()
        {
                return View();
        }
        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                 return View();
            }

            List<Todo> listTodo;

            if (HttpContext.Session.GetString("todos") == null)
            {
                listTodo = new List<Todo>();
            }
            else {

                listTodo = session.Get<List<Todo>>("todos", HttpContext);

            }
                Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);

            listTodo.Add(todo);
            //Couplage faible - une classe Xdoit etre capable d'utiliser une classe sans l'appeler,sans utiliser son nom

            //D = Injection de dependence + liason avec les abstracion (interfaces)

            session.Add("todos",listTodo,HttpContext);

                 return RedirectToAction(nameof(Index));

        }
    }
}
