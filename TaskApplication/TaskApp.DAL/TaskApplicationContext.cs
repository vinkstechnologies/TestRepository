using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskApp.Model;

namespace TaskApp.DAL
{
    public class TaskApplicationContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=TaskTodo;Trusted_Connection=True;");
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Task;Trusted_Connection=True;");
        //}
        public TaskApplicationContext(DbContextOptions<TaskApplicationContext> options) : base(options)
        {

        }
        public TaskApplicationContext() { }
        public DbSet<TaskModel> Tasks { get; set; }
        public DbSet<UserModel> Users { get; set; }
        public DbSet<CategoryModel> Categories { get; set; }

        //FluentAPI -- Relationships. 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<TaskModel>()
            //    .HasOne(t => t.User)
            //    .WithOne(t => t.tas)
        }
    }
}
