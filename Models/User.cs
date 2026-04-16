using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace TasksToDo.Models
{
    public class TaskItem
    {
        [Key]
        public int Task_Id { get; set; }
        public string Task_Name { get; set; }
        public string Task_Description { get; set; }
        public string Task_Status { get; set; }
        public string Task_Priority { get; set; }
        public DateTime Task_Deadline { get; set; }
        public DateTime Task_CreatedDate { get; set; } = DateTime.Now;
        public DateTime? Task_UpdatedDate { get; set; }
        public int Task_EstimatedDuration { get; set; } // Estimated in hours or days
        public TimeSpan? Task_ActualDuration { get; set; } // Exact duration between start and completion
        public DateTime? Task_StartDate { get; set; } // Nullable for tasks not yet started
        public DateTime? Task_CompletionDate { get; set; } // Nullable for tasks not yet completed

        // Relationship to User
        // Foreign Key to User (this will be the user to whom the task is assigned)
        public int? AssignedUserId { get; set; }  // Renamed to be more meaningful

        // Navigation Property to User
        [ForeignKey("AssignedUserId")]
        public virtual User AssignedUser { get; set; }
    }

    public enum Roles_List
    {
        User, Admin
    }
    public class User
    {
        [Key]
        public int User_Id { get; set; }
        [Required(ErrorMessage = "The User Name field is required.")]
        public string User_Name { get; set; }
        [Required(ErrorMessage = "The User Surname field is required.")]
        public string User_Surname { get; set; }
        [Required(ErrorMessage = "The User Email field is required.")]
        [EmailAddress]
        public string User_Email { get; set; }
        [Required(ErrorMessage = "The User Password field is required.")]
        public string User_Password { get; set; }
        [Required(ErrorMessage = "The User Profession field is required.")]
        public string User_Profession { get; set; }
        
        [Required]
        public Roles_List User_Role { get; set; } // Role (e.g., "Admin", "User")
        public DateTime User_RegistrationDate { get; set; } = DateTime.Now;
        public string User_ContactNumber { get; set; }
        public string User_Bio { get; set; }

        // Tasks assigned to the user
        public virtual List<TaskItem> Tasks { get; set; }
    }


    public class AssignTaskViewModel
    {
        public User User { get; set; }  // User to whom the task will be assigned
        public SelectList TaskList { get; set; }  // Dropdown list of available tasks
        public int SelectedTaskId { get; set; }  // ID of the selected task
    }

    public class AssignTaskToUserViewModel
    {
        public TaskItem Task { get; set; }
        public SelectList UserList { get; set; }  // List of users for the dropdown
        public int SelectedUserId { get; set; }  // ID of the selected user
    }


}