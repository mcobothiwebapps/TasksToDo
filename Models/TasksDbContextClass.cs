using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace TasksToDo.Models
{
    public class TasksDbContextClass:DbContext
    {
        public TasksDbContextClass():base("TasksToDoDb")
        {

        }
        public virtual DbSet<TaskItem> Tasks { get; set;}
        public virtual DbSet<User> Users { get; set; }

    }
}