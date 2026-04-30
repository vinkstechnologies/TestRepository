using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskApp.DAL
{
    public class Class1:IDesignTimeDbContextFactory<TaskApplicationContext>
    {
        public TaskApplicationContext CreateDbContext(string[] args)
        {
        int a = 10;
            var optionsBuilder = new DbContextOptionsBuilder<TaskApplicationContext>();
            optionsBuilder.UseSqlServer("server=(localdb)\\MSSQLLocalDB;Database=Task1;Trusted_Connection=True;");

            return new TaskApplicationContext(optionsBuilder.Options);
        }

    }
}
