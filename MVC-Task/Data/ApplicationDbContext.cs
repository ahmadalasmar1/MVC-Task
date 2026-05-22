using Microsoft.EntityFrameworkCore;
using MVC_Task.Models;

namespace MVC_Task.Data
{
    public class ApplicationDbContext :DbContext
    {
            public DbSet<User> Users { get; set; }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;database=MVC-Task;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
    }
}
