using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.JSInterop.Implementation;
using System.Collections.Generic;
using System.Text.Json;
using TodoSession.Filters;
using TodoSession.Mappers;
using TodoSession.Models;
using TodoSession.Services;
using TodoSession.ViewModels;

namespace TodoSession.Controllers
{

    [AuthFiltre]
    [ThemeFilter]
    [LogFilter]
    public class TodoController : Controller
    {
        ISessionManager session;

        public TodoController(ISessionManager session)
        {
            this.session = session;
        }

        public IActionResult Index()
        {
            var list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count;
            ViewBag.theme = HttpContext.Items["theme"];
            return View(list);
        }



        public IActionResult Add()
        {
            return View (); 
        }

        [HttpPost]
        public IActionResult Add(TodoAddVM VM)
        {
            if (!ModelState.IsValid)
                return View();

            var list = session.Get<List<Todo>>("todos", HttpContext);
            list.Add(TodoMapper.GetTodoFromTodoAddVM(VM));

            session.Add("todos", list,HttpContext);

            return RedirectToAction(nameof(Index));
        }



        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            Todo todo = list.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                TempData["Error"] = "TODO introuvable";
                return RedirectToAction(nameof(Index));
            }

            TodoEditVM vm = TodoMapper.GetTodoEditVMFromTodo(todo);
            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(TodoEditVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            Todo todo = list.FirstOrDefault(t => t.Id == vm.Id);

            if (todo == null)
            {
                TempData["Error"] = "TODO introuvable";
                return RedirectToAction(nameof(Index));
            }

            TodoMapper.UpdateTodoFromEditVM(todo, vm);
            session.Add("todos", list, HttpContext);

            TempData["Success"] = "TODO modifié avec succès";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var list = session.Get<List<Todo>>("todos", HttpContext);
            var todo = list.FirstOrDefault(t => t.Id == id);
            if (todo != null)
            {
                list.Remove(todo);
                session.Add("todos", list, HttpContext);
                TempData["Success"] = "TODO supprimé avec succès";
            }
            return RedirectToAction("Index");
        }

        public IActionResult SetTheme(string theme)
        {
            Response.Cookies.Append("theme", theme);
            return RedirectToAction("Index");
        }



    }
}
