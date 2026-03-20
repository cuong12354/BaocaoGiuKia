using Buoi7.Data;
using Buoi7.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Buoi7.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Câu 1 & Câu 8: Hiển thị danh sách, tìm kiếm và phân trang
        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            int pageSize = 5; // Yêu cầu đề bài: mỗi trang 5 học phần 
            var coursesQuery = _context.Courses.AsQueryable();


            if (!string.IsNullOrEmpty(searchString))
            {
                coursesQuery = coursesQuery.Where(c => c.Name.Contains(searchString));
            }

            // Tính toán phân trang
            int totalItems = await coursesQuery.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Đảm bảo trang hiện tại hợp lệ
            page = page < 1 ? 1 : page;

            var courses = await coursesQuery
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Truyền dữ liệu sang View bằng ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;

            return View(courses);
        }
    }
}