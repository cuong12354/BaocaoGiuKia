using Buoi7.Data;
using Buoi7.Extensions;
using Buoi7.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Buoi7.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ENROLL COURSE
        [Authorize]
        public IActionResult Enroll(int id)
        {
            var cart = HttpContext.Session.GetObject<List<int>>("CART") ?? new List<int>();

            if (!cart.Contains(id))
                cart.Add(id);

            HttpContext.Session.SetObject("CART", cart);

            return RedirectToAction("MyCourses");
        }

        // MY COURSES
        public IActionResult MyCourses()
        {
            var cart = HttpContext.Session.GetObject<List<int>>("CART") ?? new List<int>();

            var courses = _context.Courses
                .ToList() // 🔥 FIX LỖI WITH
                .Where(c => cart.Contains(c.Id))
                .ToList();

            return View(courses);
        }
    }
}