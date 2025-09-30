using System.Data.Entity;

namespace StudentApp
{
    public class StudentContext : DbContext
    {
        public StudentContext() : base("StudentDB") { }

        public DbSet<Student> Students { get; set; }
    }
}
