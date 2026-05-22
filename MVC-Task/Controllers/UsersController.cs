using Microsoft.AspNetCore.Mvc;
using MVC_Task.Data;
using MVC_Task.Models;

namespace MVC_Task.Controllers
{
    public class UsersController : Controller
    {
        public ApplicationDbContext context=new ApplicationDbContext();
        public IActionResult Index()
        {
            var users = context.Users.ToList();
            return View("Index", users);
        }
        public IActionResult Details(int id)
        {
            var user = context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return View("Details", user);
        }
        public IActionResult Create()
        {
            return View("Create", new User());
        }
        public IActionResult Store(User request)
        {
            if (ModelState.IsValid)
            {
                context.Users.Add(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create", request);
        }
        public IActionResult Edit(int id)
        {
            var user = context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return View("Edit", user);
        }
        public IActionResult Update(User request)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", request);
            }

            var data = context.Users.Find(request.Id);

            if (data == null)
            {
                return NotFound();
            }

            data.Name = request.Name;
            data.Age = request.Age;
            data.City = request.City;

            context.SaveChanges();

            return RedirectToAction("Details", new { id = request.Id });
        }
        public IActionResult Delete(int id)
            {
                var user = context.Users.Find(id);
                if (user == null)
                {
                    return NotFound();
                }
                context.Users.Remove(user);
                context.SaveChanges();
                return RedirectToAction("Index");
        }


    }
}
