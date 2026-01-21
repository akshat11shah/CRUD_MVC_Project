using CRUD_API_APP.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CRUD_API_APP.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Department> Department { get; set; }
        public DbSet<User> User { get; set; }
    }
}
