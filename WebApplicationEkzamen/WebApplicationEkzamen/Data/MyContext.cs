using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using WebApplicationEkzamen.Data.Entities.Identity;

namespace WebApplicationEkzamen.Data;

public class MyContext : IdentityDbContext<UserEntity, RoleEntity, int>
{
    //Шаблони для створення екземплярів DbContext
    //із впровадженням залежностей або без нього
    //також керування такими екземплярами
    public MyContext(DbContextOptions<MyContext> contextOptions)
        : base(contextOptions)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // identity 
        modelBuilder.Entity<UserRoleEntity>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId);

        modelBuilder.Entity<UserRoleEntity>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);

    }
}