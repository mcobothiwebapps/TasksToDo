using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using TasksToDo.Models;
using static System.Data.Entity.Infrastructure.Design.Executor;

namespace TasksToDo.Controllers
{
    public class TaskItemController : Controller
    {
        private TasksDbContextClass _dbContextClass = new TasksDbContextClass();

        public ActionResult Create()
        {
            return View();
        }
        
        public ActionResult tasks()
        {
            //Step 1: Fetch the list of tasks from the DbContext (or in-memory list)
            var taskList = _dbContextClass.Tasks.ToList();  // Get all tasks
            return View(taskList); // Pass taskList to the view
        }
        [HttpPost]
        public ActionResult Create(TaskItem ObjTaskItem)
        {  // Step 1: Check if form data is valid
            if(ModelState.IsValid)
            {
                // Check if the Task_Deadline is within a valid range
                if (ObjTaskItem.Task_Deadline < new DateTime(1753, 1, 1))
                {
                    ObjTaskItem.Task_Deadline = DateTime.Now;  // Set to current date if invalid
                }

                //no need for the commented below because i did it on the form view
                //ObjTaskItem.Task_Id=ObjTaskItem.Task_Id;
                //ObjTaskItem.Task_Name = ObjTaskItem.Task_Name;
                //ObjTaskItem.Task_Description = ObjTaskItem.Task_Description;
                //ObjTaskItem.Task_Status = ObjTaskItem.Task_Status;
                //ObjTaskItem.Task_Priority = ObjTaskItem.Task_Priority;
                //ObjTaskItem.Task_Deadline=ObjTaskItem.Task_Deadline;

                // Step 2: Add the taskItem to your data source
                _dbContextClass.Tasks.Add(ObjTaskItem);
                _dbContextClass.SaveChanges();
                return RedirectToAction("tasks");
            }
            else
            {
                  return View(ObjTaskItem);
            }
          
        }

        [HttpGet]
        public ActionResult Edit(int Id)
        {
            // Step 1: Find the task by its ID
            var task = _dbContextClass.Tasks.Find(Id);  // Fetch the task by Id

            if (task == null)
            {
                return HttpNotFound();  // Handle case where the task is not found
            }

            // Step 2: Pass the task to the view for editing
            return View(task);
        }


        [HttpPost]
        public ActionResult Edit(TaskItem updatedTask)
        {
            // Step 1: Check if the form data is valid
            if (ModelState.IsValid)
            {
                // Step 2: Find the existing task by its ID
                var existingTask = _dbContextClass.Tasks.Find(updatedTask.Task_Id);

                if (existingTask != null)
                {
                    // Step 3: Update the task properties
                    existingTask.Task_Name = updatedTask.Task_Name;
                    existingTask.Task_Description = updatedTask.Task_Description;
                    existingTask.Task_Status = updatedTask.Task_Status;
                    existingTask.Task_Priority = updatedTask.Task_Priority;
                    existingTask.Task_Deadline = updatedTask.Task_Deadline;

                    // Step 4: Save the updated task to the database
                    _dbContextClass.SaveChanges();

                    // Step 5: Redirect to the tasks list
                    return RedirectToAction("tasks");
                }
            }

            // Step 6: If validation fails, return the view with validation errors
            return View(updatedTask);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            // Step 1: Find the task by its ID
            var task = _dbContextClass.Tasks.Find(id);
            if (task == null)
            {
                return HttpNotFound();// Task not found
            }
            // Step 2: Pass the task to the confirmation view
            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult ConfirmDelete(int id)
        {
            // Step 1: Find the task by its ID
            var task = _dbContextClass.Tasks.Find(id);

            if (task != null)
            {
                // Step 2: Remove the task from the database
                _dbContextClass.Tasks.Remove(task);

                // Step 3: Save the changes to the database
                _dbContextClass.SaveChanges();

                // Step 4: Redirect to the tasks list
                return RedirectToAction("tasks");  // Correctly redirect to the "tasks" action
            }

            // Task not found, return HTTP 404
            return HttpNotFound();
        }

        //ASSIGN TASK
        //[HttpGet]
        //public ActionResult AssignToUser(int Task_Id)
        //{
        //    // Log the Task_Id value
        //    System.Diagnostics.Debug.WriteLine("Task_Id received in HttpGet for: " + Task_Id);

        //    // Step 1: Find the task by its ID
        //    var task = _dbContextClass.Tasks.Find(Task_Id);
        //    if (task == null)
        //    {
        //        return HttpNotFound();  // Return 404 if task is not found
        //    }

        //    // Step 2: Get the list of users
        //    var userList = _dbContextClass.Users.ToList();

        //    // Step 3: Create the ViewModel and pass it to the view
        //    var model = new AssignTaskToUserViewModel
        //    {
        //        Task = task,
        //        UserList = new SelectList(userList, "User_Id", "User_Name")  // Populate the dropdown with available users
        //    };

        //    return View(model);
        //}
        [HttpGet]
        public ActionResult AssignToUser(int Task_Id)
        {
            // Log the Task_Id value
            System.Diagnostics.Debug.WriteLine("Task_Id received in HttpGet for: " + Task_Id);

            // Find the task by its ID
            var task = _dbContextClass.Tasks.Find(Task_Id);
            if (task == null)
            {
                return HttpNotFound();  // Return 404 if task is not found
            }

            // Get the list of users
            var userList = _dbContextClass.Users.ToList();

            // Create the ViewModel and pass the task and users
            var model = new AssignTaskToUserViewModel
            {
                Task = task,
                UserList = new SelectList(userList, "User_Id", "User_Name")
            };

            // Log the Task_Id in the ViewModel before returning the view
            System.Diagnostics.Debug.WriteLine("Task_Id in ViewModel: " + model.Task.Task_Id);

            return View(model);
        }

        //[HttpPost]
        //public ActionResult AssignToUser(int Task_Id, int selectedUserId)
        //{
        //    var task = _dbContextClass.Tasks.Find(Task_Id);  // Find the task by Task_Id
        //    var user = _dbContextClass.Users.Find(selectedUserId);  // Find the user by selectedUserId

        //    if (task == null || user == null)
        //    {
        //        return HttpNotFound();  // Return 404 if task or user is not found
        //    }

        //    task.AssignedUserId = user.User_Id;  // Assign the task to the user
        //    _dbContextClass.SaveChanges();  // Save changes to the database

        //    return RedirectToAction("tasks");  // Redirect to the task list
        //}

        [HttpPost]
        public ActionResult AssignToUser(int Task_Id, int selectedUserId)
        {
            System.Diagnostics.Debug.WriteLine("Task_Id received in POST: " + Task_Id);
            System.Diagnostics.Debug.WriteLine("SelectedUserId received in POST: " + selectedUserId);

            var task = _dbContextClass.Tasks.Find(Task_Id);
            var user = _dbContextClass.Users.Find(selectedUserId);

            if (task == null || user == null)
            {
                return HttpNotFound();  // Return 404 if task or user is not found
            }

            task.AssignedUserId = user.User_Id;
            _dbContextClass.SaveChanges();

            System.Diagnostics.Debug.WriteLine("Task assigned to User and changes saved.");
            return RedirectToAction("tasks");
        }

        //tracking task
   

        public ActionResult TasksOverview()
        {
             var tasks = _dbContextClass.Tasks
            .Include("AssignedUser") // Using string for EF6
            .ToList();

            return View(tasks);
         }

    }
}