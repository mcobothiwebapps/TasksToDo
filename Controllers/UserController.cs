using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using TasksToDo.Models;
using static System.Data.Entity.Infrastructure.Design.Executor;

namespace TasksToDo.Controllers
{
    public class UserController : Controller
    {
        private TasksDbContextClass _dbContextClass = new TasksDbContextClass();

        public ActionResult users()
        {
            // Step 1: Fetch the list of all users from the database
            var userList = _dbContextClass.Users;
            // Step 2: Pass the list to the view for display
            return View(userList);
        }
 private string GenerateTemporaryPassword()
        {
            // Generate a random password with a mix of letters and numbers
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[8]; // Length of 8 characters
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            return new String(stringChars);
        }
        [HttpGet]
        public ActionResult Create()
        {
            // Step 1: Generate a temporary password
            string tempPassword = GenerateTemporaryPassword();

            // Step 2: Create a new User model and set the temporary password
            var newUser = new User
            {
                User_Password = tempPassword // Autofill the password field with the temp password
            };

            // Step 3: Pass the new user to the view
            return View(newUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User model)
        {
            if (ModelState.IsValid)
            {
                // Step 1: Generate a temporary password
                string tempPassword = GenerateTemporaryPassword(); // This is the plain text password

                // Step 2: Hash the temporary password
                string hashedPassword = HashPassword(tempPassword);

                // Step 3: Create a new user with the temporary password
                var newUser = new User
                {
                    User_Name = model.User_Name,
                    User_Surname = model.User_Surname,
                    User_Email = model.User_Email,
                    User_ContactNumber = model.User_ContactNumber,
                    User_Profession = model.User_Profession,
                    User_Role = model.User_Role,
                    User_Password = hashedPassword // Store the hashed temp password
                     
                };

                // Step 4: Add the new user to the database
                _dbContextClass.Users.Add(newUser);
                _dbContextClass.SaveChanges();

                // Step 5: Send the email with the temporary password
                SendEmail(newUser.User_Email, tempPassword);


                // Step 5: Redirect to a success page and pass the plain temp password for display
                return RedirectToAction("UserCreated", new { tempPassword });
            }

            // If something went wrong, redisplay the form with validation messages
            return View(model);
        }

        // Method to send email
        private void SendEmail(string toEmail, string tempPassword)
        {
            // Step 1: Create a new mail message
            MailMessage mail = new MailMessage();
            mail.To.Add(toEmail);
            mail.From = new MailAddress("youremail@gmail.com"); // Still need the sender email
            mail.Subject = "Your Temporary Password";
            mail.Body = $"Hello, your temporary password is: {tempPassword}. Please change it after logging in \nTake care,\nTasksManager Registration Team";
            mail.IsBodyHtml = true;

            // Step 2: Use SmtpClient from Web.config settings
            SmtpClient smtp = new SmtpClient();
            smtp.Send(mail); // No need to configure host, port, or credentials here.
        }



        public ActionResult UserCreated(string tempPassword)
        {
            ViewBag.TempPassword = tempPassword;
            return View();
        }



        [HttpGet]
        public ActionResult Edit(int id)
        {
            var user = _dbContextClass.Users.Find(id);
            if(user != null)
            {
                return View(user);
            }
            return HttpNotFound();
        }
        [HttpPost]
        public ActionResult Edit(User updatedUser)
        {
            // Step 1: Check if the form data is valid
            if (ModelState.IsValid)
            {
                // Step 2: Find the existing user by ID
                var existingUser = _dbContextClass.Users.Find(updatedUser.User_Id);

                // Step 3: Update the user's properties
                if (existingUser != null)
                {
                    // Update existingUser properties with updatedUser values
                    existingUser.User_Name = updatedUser.User_Name;
                    existingUser.User_Surname = updatedUser.User_Surname;
                    existingUser.User_Email = updatedUser.User_Email;
                    existingUser.User_Profession = updatedUser.User_Profession;

                    // Save changes to the database
                    _dbContextClass.SaveChanges();

                    // Redirect to the users list after successful update
                    return RedirectToAction("users");
                }

                // If the user is not found, return a 404 error
                return HttpNotFound();
            }

            // Step 4: If validation fails, return the Edit view with validation errors
            return View(updatedUser);
        }
        [HttpGet]
        public ActionResult Delete(int id)
        {
            // Step 1: Find the user by its ID
            var user = _dbContextClass.Users.Find(id);

            // Step 2: If user is found, pass it to the Delete view, else return 404
            if (user != null)
            {
                return View(user);
            }
        return HttpNotFound();
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult ConfirmDelete(int id)
        {
            // Step 1: Find the user by its ID
            var user = _dbContextClass.Users.Find(id);

            // Step 2: If user is found, remove it from the database and save changes
            if (user != null)
            {
                // Correctly remove the user from the Users DbSet
                _dbContextClass.Users.Remove(user);

                // Save changes to the database
                _dbContextClass.SaveChanges();

                // Redirect to the list of users (assuming Index is the action for listing users)
                return RedirectToAction("users");
            }

            // If user is not found, return HTTP 404
            return HttpNotFound();
        }
        //ASSIGNING TASKS
        [HttpGet]
        public ActionResult AssignTask(int id)
        {
            // Step 1: Find the user by their ID
            var user = _dbContextClass.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();  // Return 404 if user is not found
            }

            // Step 2: Get the list of tasks to assign (you could filter them if needed)
            var taskList = _dbContextClass.Tasks.ToList();

            // Step 3: Pass the user and task list to the view using a ViewModel
            var model = new AssignTaskViewModel
            {
                User = user,
                TaskList = new SelectList(taskList, "Task_Id", "Task_Name")  // Populate the dropdown with available tasks
            };

            return View(model);
        }


        [HttpPost]
        public ActionResult AssignTask(int User_Id, int selectedTaskId)
        {
            // Find the user and task by their IDs
            var user = _dbContextClass.Users.Find(User_Id);
            var task = _dbContextClass.Tasks.Find(selectedTaskId);

            if (user == null || task == null)
            {
                return HttpNotFound();  // Return 404 if user or task is not found
            }

            // Step 2: Assign the task to the user
            task.AssignedUserId = user.User_Id;

            // Save the changes to the database
            _dbContextClass.SaveChanges();

            // Step 3: Redirect to the user list or task list after assigning
            return RedirectToAction("users", "User");  // Redirect to a relevant action
        }

        //Registration
        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        // Add this method to your UserController
        public string HashPassword(string password)
        {
            // Step 1: Create a new instance of the SHA256 hashing algorithm
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                // Step 2: Convert the password to a byte array and compute the hash
                var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));

                // Step 3: Convert the byte array to a base64 string and return it as the hashed password
                return Convert.ToBase64String(bytes);
            }
        }



        public bool VerifyPassword(string enteredPassword, string storedHash)
        {
            string hashedEnteredPassword = HashPassword(enteredPassword);
            return hashedEnteredPassword == storedHash;
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Step 1: Hash the password before saving it
                string hashedPassword = HashPassword(model.Password);

                // Step 2: Create a new user from the ViewModel
                var newUser = new User
                {
                    User_Name = model.User_Name,
                    User_Surname = model.User_Surname,
                    User_Email = model.User_Email,
                    User_ContactNumber = model.User_ContactNumber,
                    User_Profession =model.User_Profession,
                    //User_Role = model.User_Role,
                    User_Password = hashedPassword // Store the hashed password
                };

                // Step 3: Add the new user to the database
                _dbContextClass.Users.Add(newUser);
                _dbContextClass.SaveChanges();

                // Step 4: Redirect to a success page or home page
                return RedirectToAction("login", "User");
            }

            // If we got this far, something failed, re-display form
            return View(model);
        }

        //Login
        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Hardcoded admin login
                if (model.Email == "admin@gmail.com" && model.Password == "AdmIn@0123!")
                {
                    return RedirectToAction("Tasks", "TaskItem");
                }
                // Step 1: Hash the password outside the LINQ query
                string hashedPassword = HashPassword(model.Password);

                // Step 2: Query the database with the hashed password
                var user = _dbContextClass.Users
                    .FirstOrDefault(u => u.User_Email == model.Email && u.User_Password == hashedPassword);

                if (user != null)
                {
                    // Check the user's role and redirect accordingly
                    if (user.User_Role == Models.Roles_List.Admin)
                    {
                        // Redirect Admin to the tasks page
                        return RedirectToAction("Tasks", "TaskItem");
                    }
                    else
                    {
                        // Redirect external users to their profile page
                        return RedirectToAction("UserProfile", "User", new { id = user.User_Id });
                    }
                }
                else
                {
                    // If login fails, show an error
                    ModelState.AddModelError("", "Invalid login attempt.");
                }
            }

            // If something went wrong, redisplay form
            return View(model);
        }


        //Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            // Clear the session to log the user out
            Session.Clear();
            return RedirectToAction("Login", "User");
        }

        //BIO
        [HttpPost]
        public ActionResult EditBio(User model)
        {
            var user = _dbContextClass.Users.Find(model.User_Id);
            if (user != null)
            {
                user.User_Bio = model.User_Bio;
                _dbContextClass.SaveChanges();
                return RedirectToAction("UserProfile", new { id = user.User_Id });
            }
            return HttpNotFound();
        }

        [HttpGet]
        public ActionResult UserProfile(int id)
        {
            // Fetch the user by their ID
            var user = _dbContextClass.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            // Pass the user object to the view
            return View(user);
        }


    }


}