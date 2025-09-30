using DiaryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DiaryApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {
            
        
        }
        /*
        The first part creates a database helper, and the second part (program.cs file line no. 8) registers that helper with your application so it can be used throughout your program.It's like setting up a dedicated database assistant that everyone in your app can use when they need to save or retrieve data.
        */

        public DbSet<DiaryEntry> DiaryEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<DiaryEntry>().HasData(
                new DiaryEntry { 
                    Id = 1,
                    Title = "Went Hiking", 
                    Content = "Went hiking with Harsh",
                    Created = new DateTime(2025, 1, 25)
                },

                new DiaryEntry { 
                    Id = 2, 
                    Title = "Went shopping",
                    Content = "Went shopping with Harsh",
                    Created = new DateTime(2025, 1, 26)
                },
                new DiaryEntry
                {
                    Id = 3,
                    Title = "Went swimming",
                    Content = "Went swimming with Harsh",
                    Created = new DateTime(2025, 1, 27)
                }

                );
        }
    }
}
