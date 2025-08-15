using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bugeto_Store.Aplication.Interfaces.Context;
using Bugeto_Store.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace Bugeto_Store.Persistence.Context
{
    public class DataBaseContext:DbContext , IDataBaseContext
    {
        public DataBaseContext(DbContextOptions options) : base(options)
        {
                
        }
     // moarefi entity ha 
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserInRole> UserInRoles { get; set; }
    }
}
