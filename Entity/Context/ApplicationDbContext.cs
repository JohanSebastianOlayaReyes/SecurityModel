using Microsoft.EntityFrameworkCore;
using Entity.Model;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Runtime.Intrinsics.X86;

namespace Entity.Context
{
    public class ApplicationDbContext : DbContext
    {
        //costructor basio
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
            //entidades principales
            public DbSet<Form> forms { get; set; }
            public DbSet<FormModule> formModules { get; set; }
            public DbSet<Module> modules { get; set; }
            public DbSet<Permission> permissions { get; set; }
            public DbSet<Person> persons { get; set; }
            public DbSet<Rol> rols { get; set; }
            public DbSet<RolFormPermission> rolFormPermissions { get; set; }
            public DbSet<User> users { get; set; }
            public DbSet<UserRol> userrols { get; set; }
            public DbSet<RefreshToken> RefreshTokens { get; set; }

        //sobreescribiendo metodo de EntityFrameworkCore

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            /*relaciones entre entidades 
            Relacion de uno a uno */
            modelBuilder.Entity<User>()
            .HasOne(u => u.person)
            .WithOne(p => p.users)
            .HasForeignKey<User>(u => u.PersonId);//llave foranea 

            //Relaccion de mucho a muchos
            modelBuilder.Entity<UserRol>()
            .HasKey(ur => new { ur.UserId, ur.RolId }); // llave compuesta

            modelBuilder.Entity<UserRol>()
            .HasOne(ur => ur.user)
            .WithMany(U => U.userrols)
            .HasForeignKey(Ur => Ur.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserRol>()
            .HasOne(ur => ur.rol)
            .WithMany(r => r.userrols)
            .HasForeignKey(ur => ur.RolId)
            .OnDelete(DeleteBehavior.Restrict);

            //relcion de mucho a muchos (N-N-N)
            modelBuilder.Entity<RolFormPermission>()
            .HasKey(rfp => new { rfp.RolId, rfp.FormId, rfp.PermissionId });

            modelBuilder.Entity<RolFormPermission>()
            .HasOne(rfp => rfp.rol)
            .WithMany(r => r.rolFormPermissions)
            .HasForeignKey(rfp => rfp.RolId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolFormPermission>()
            .HasOne(rfp => rfp.form)
            .WithMany(f => f.rolFormPermissions)
            .HasForeignKey(rfp => rfp.FormId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolFormPermission>()
            .HasOne(rfp => rfp.permission)
            .WithMany(p => p.rolFormPermissions)
            .HasForeignKey(rfp => rfp.PermissionId)
            .OnDelete(DeleteBehavior.Restrict);

            //relacion de mucho a muchos
            modelBuilder.Entity<FormModule>()
            .HasKey(fm => new { fm.FormId, fm.ModuleId });

            modelBuilder.Entity<FormModule>()
            .HasOne(fm => fm.form)
            .WithMany(f => f.formModules)
            .HasForeignKey(fm => fm.FormId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FormModule>()
            .HasOne(fm => fm.module)
            .WithMany(m => m.formModules)
            .HasForeignKey(fm => fm.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

            // Relación RefreshToken con User
            modelBuilder.Entity<RefreshToken>()
            .HasOne(rt => rt.User)
            .WithMany()
            .HasForeignKey(rt => rt.UserId);
        }
    }
}