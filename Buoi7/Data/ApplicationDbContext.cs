using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Buoi7.Models;

namespace Buoi7.Data
{

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<Category> Categories { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().HasData(
        new Category { Id = 1, Name = "Công nghệ thông tin" },
        new Category { Id = 2, Name = "Ngoại ngữ" }
    );

            // Lưu ý: CategoryId phải khớp với Id ở trên
            builder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "Lập trình ASP.NET Core MVC", Credits = 3, Lecturer = "Nguyễn Văn A", CategoryId = 1, Image = "hq720.jpg" },
                new Course { Id = 2, Name = "Cấu trúc dữ liệu và Giải thuật", Credits = 4, Lecturer = "Trần Thị B", CategoryId = 1, Image = "download.jpg" },
                new Course { Id = 3, Name = "Tiếng Anh chuyên ngành IT", Credits = 2, Lecturer = "Lê Văn C", CategoryId = 2, Image = "tu-vung-tieng-anh-chuyen-nganh-it.jpg" },
                new Course { Id = 4, Name = "Lập trình Python cơ bản", Credits = 3, Lecturer = "Phạm Văn D", CategoryId = 1, Image = "Python.png" },
                new Course { Id = 5, Name = "Cơ sở dữ liệu SQL Server", Credits = 3, Lecturer = "Hoàng Thị E", CategoryId = 1, Image = "sql.png" },
                new Course { Id = 6, Name = "Phát triển ứng dụng di động", Credits = 4, Lecturer = "Đặng Văn F", CategoryId = 1, Image = "download (1).jpg" }
            );
        }
    }
}