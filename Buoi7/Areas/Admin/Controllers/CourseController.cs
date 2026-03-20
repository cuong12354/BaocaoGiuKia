using Buoi7.Data;
using Buoi7.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Buoi7.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
public class CourseController : Controller
{
    private readonly ApplicationDbContext _context;

    public CourseController(ApplicationDbContext context)
    {
        _context = context;
    }

    // CREATE
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Course c)
    {
        _context.Courses.Add(c);
        _context.SaveChanges();
        return Redirect("/Course"); // quay về user
    }

    // EDIT
    public IActionResult Edit(int id)
    {
        return View(_context.Courses.Find(id));
    }

    [HttpPost]
    public IActionResult Edit(Course c)
    {
        _context.Courses.Update(c);
        _context.SaveChanges();
        return Redirect("/Course");
    }

    // DELETE
    public IActionResult Delete(int id)
    {
        var c = _context.Courses.Find(id);
        _context.Courses.Remove(c);
        _context.SaveChanges();

        return Redirect("/Course");
    }
}
}