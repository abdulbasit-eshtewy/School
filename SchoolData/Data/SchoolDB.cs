using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using SchoolCore.Models;

namespace SchoolData.DataDB
{
    public class SchoolDB : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> TableOfTechers { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<LogEntry> LogEntries { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=MySchoolDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;");

        }

        public override int SaveChanges()
        {

            var enries = ChangeTracker.Entries().ToList();

            foreach (var item in enries)
            {

                if (item.State == EntityState.Added)
                {
                    (item.Entity as BaseModel).CreatedBy = "Admin";
                    (item.Entity as BaseModel).CreatedOn = DateTime.Now;
                }
                else if (item.State == EntityState.Modified)
                {

                    (item.Entity as BaseModel).ModifyedOnBy = "Admin 22";
                    (item.Entity as BaseModel).ModifyedOn = DateTime.Now;

                    foreach (var prop in item.OriginalValues.Properties)
                    {
                        var oldValue = item.OriginalValues[prop];
                        var newValue = item.CurrentValues[prop];

                        if (oldValue != newValue)
                        {
                            var log = new LogEntry()
                            {
                                
                                OldValue = oldValue?.ToString()??"",
                                NewValue = newValue?.ToString()??"",
                                ModifiedOn = DateTime.Now,
                                ModifiedBy = "Admin 22".ToString()
                            };   
                            this.LogEntries.Add(log);
                        }
                    }
                    
                }
                else if (item.State == EntityState.Deleted)
                {

                }
            }

            return base.SaveChanges();
        }
    }
}
