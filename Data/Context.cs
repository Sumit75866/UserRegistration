using Microsoft.EntityFrameworkCore;
using UserRegistration.Models;

namespace UserRegistration.Data.Context
{
    public class Context:DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<User_Registration_Model> user_Registrations { get; set; }
        public DbSet<Employee_Model> employees { get; set; }
        public DbSet<Bank_Model> banks { get; set; }
        public DbSet<Roll_Model> rolls { get; set; }
    }
}
