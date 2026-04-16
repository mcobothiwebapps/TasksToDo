using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.Mvc;
using TasksToDo.Models;

namespace TasksToDo.Controllers
{
    public class ProfileController : Controller
    {
        private TasksDbContextClass _dbContextClass = new TasksDbContextClass();

        // GET: User tasks
        public ActionResult MyTasks(int? userId)
        {
            if (!userId.HasValue)
            {
                return HttpNotFound(); // or return a custom error view
            }

            var user = _dbContextClass.Users.Find(userId);
            if (user == null)
            {
                return HttpNotFound(); // or return a custom error view
            }

            var userTasks = _dbContextClass.Tasks
                .Where(t => t.AssignedUserId == userId)
                .ToList();

            return View(userTasks);
        }
        // View a single task
        public ActionResult ViewSingleTask(int? Task_Id)
        {
            if (!Task_Id.HasValue)
            {
                return HttpNotFound();
            }

            var task = _dbContextClass.Tasks.Find(Task_Id);
            if (task == null)
            {
                return HttpNotFound();
            }

            return View(task);
        }

        // Start Task
        [HttpPost]
        public ActionResult StartTask(int Task_Id)
        {
            var task = _dbContextClass.Tasks.Find(Task_Id);
            if (task != null && task.Task_StartDate == null) // Ensure the task hasn't already been started
            {
                task.Task_StartDate = DateTime.Now;
                task.Task_Status = "In Progress";
                _dbContextClass.SaveChanges();
            }
            return RedirectToAction("ViewSingleTask", new { Task_Id });
        }

        [HttpPost]
        public ActionResult CompleteTask(int Task_Id)
        {
            var task = _dbContextClass.Tasks.Find(Task_Id);
            if (task != null && task.Task_StartDate.HasValue)
            {
                task.Task_CompletionDate = DateTime.Now;
                task.Task_ActualDuration = task.Task_CompletionDate - task.Task_StartDate;
                task.Task_Status = "Completed";
                _dbContextClass.SaveChanges();
            }

            return RedirectToAction("TasksOverview");
        }




    }
}