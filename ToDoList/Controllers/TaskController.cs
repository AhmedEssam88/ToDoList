using Microsoft.AspNetCore.Mvc;
using ToDoList.Data;
using ToDoList.Models;
using ToDoList.Models.viewModels;


namespace ToDoList.Controllers
{
    public class TaskController : Controller
    {
            private ApplicationDbContext _dbContext = new ApplicationDbContext();
            public IActionResult Index()
            {
                var user = _dbContext.Users.OrderBy(e => e.Id).LastOrDefault();
                var tasks = _dbContext.Tasks.ToList();

                indexVM m = new indexVM() { Tasks = tasks, User = user };
                return View(m);
            }


            public IActionResult CreateUser()
            {
                return View();
            }
            [HttpPost]
            public IActionResult CreateUser(string UserName)
            {
                User user = new User() { Name = UserName };
                _dbContext.Users.Add(user);
                _dbContext.SaveChanges();
                return RedirectToAction("index");
            }


            public IActionResult Create()
            {
                return View();
            }

            [HttpPost]
            public IActionResult Create(ToDoTask task, IFormFile file22)
            {

                if (file22 is not null)
                {
                       
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file22.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets", fileName);
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        file22.CopyTo(stream);
                    }

                    task.File = fileName;
                }
                _dbContext.Tasks.Add(task);
                _dbContext.SaveChanges();
                return RedirectToAction("index");
            }


            public IActionResult Delete(int id)
            {
                var task = _dbContext.Tasks.FirstOrDefault(x => x.Id == id);
                _dbContext.Tasks.Remove(task);
                _dbContext.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

        }
    }


