using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskApp.DAL;
using TaskApp.Model;

namespace TaskApp.Service
{
    public class TaskService
    {
        public readonly TaskApplicationContext instanceTaskApplicationConext;

        public TaskService(TaskApplicationContext _context)
        {
           instanceTaskApplicationConext = _context;
        }
       public List<TaskModel> GetTasksInPage(int pageIndex, int pageSize)
        {
            var tasks = new List<TaskModel>();
            /// pageIndex = 0; pageSize = 10 0-10
            /// pageIndex = 10; pageSize = 10 11 - 10
            tasks = instanceTaskApplicationConext.Tasks.Skip(pageIndex).Take(pageSize).ToList();
            return tasks;
        }

       public async Task<List<TaskModel>> GetAllAsync()
        {
            return await instanceTaskApplicationConext.Tasks.AsNoTracking().ToListAsync();
        }


    }
}
