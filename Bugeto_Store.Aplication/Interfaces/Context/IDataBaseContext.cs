using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading;
using System.Threading.Tasks;
using Bugeto_Store.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace Bugeto_Store.Aplication.Interfaces.Context
{
    public interface IDataBaseContext
    {
        
             DbSet<User> Users { get; set; }
             DbSet<Role> Roles { get; set; }
             DbSet<UserInRole> UserInRoles { get; set; }



        int SaveChanges(bool acceptAllChangesOnSuccess);
        int SaveChanges();
        Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = new CancellationToken());
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken());

    }
}
