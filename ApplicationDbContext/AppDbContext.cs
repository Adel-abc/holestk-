using final_revision.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace final_revision.ApplicationDbContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }

        public DbSet<StudentModel> Students { get; set; }
        public DbSet<TeacherModel> Teachers { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Laptop> Laptops { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StudentModel>().HasMany(x => x.teachers).WithMany(x => x.students);
            modelBuilder.Entity<StudentModel>().HasOne(x => x.laptop).WithOne(x => x.Student);
            modelBuilder.Entity<TeacherModel>().HasOne(x => x.Subject).WithMany(x => x.teachers);

            modelBuilder.Entity<StudentModel>().HasData
            (
                new StudentModel { StudentID = 1, StudentName = "Osama", StudentEmail = "Osama@gmail.com" },
                new StudentModel { StudentID = 2, StudentName = "Mina", StudentEmail = "aflskdj@gmail.com" },
                new StudentModel { StudentID = 3, StudentName = "Mohamed", StudentEmail = "sjkgf@gmail.com" },
                new StudentModel { StudentID = 4, StudentName = "Adel", StudentEmail = "sdfjkn@gmail.com" }
            );

            modelBuilder.Entity<Laptop>().HasData
            (
                new Laptop { Id = 1, Model = "HP zBook", StudentID = 1},
                new Laptop { Id = 2, Model = "HP zBook", StudentID = 2},
                new Laptop { Id = 3, Model = "HP zBook", StudentID = 3},
                new Laptop { Id = 4, Model = "HP zBook", StudentID = 4}
            );
        }


    }
}
