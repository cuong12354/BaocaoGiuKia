using Buoi7.Data;
using Buoi7.Extensions;
using Buoi7.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Buoi7.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var courses = _context.Courses.ToList();
            return View(courses);



        }
    }
}