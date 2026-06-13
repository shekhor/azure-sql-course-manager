using Microsoft.AspNetCore.Mvc;
using sqlApp.Models;
using sqlApp.Services;

namespace sqlApp.Controllers;

public class CoursesController : Controller
{
    private readonly CourseService _courseService;

    public CoursesController(CourseService courseService)
    {
        _courseService = courseService;
    }

    public async Task<IActionResult> Index()
    {
        var courses = await _courseService.GetAllAsync();
        return View(courses);
    }

    public async Task<IActionResult> Details(int id)
    {
        var course = await _courseService.GetByIdAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        return View(course);
    }

    public IActionResult Create()
    {
        return View(new Course());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        if (string.IsNullOrWhiteSpace(course.CourseName))
        {
            ModelState.AddModelError(nameof(Course.CourseName), "Course name is required.");
        }

        if (!ModelState.IsValid)
        {
            return View(course);
        }

        await _courseService.CreateAsync(course);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var course = await _courseService.GetByIdAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course course)
    {
        if (id != course.CourseID)
        {
            return BadRequest();
        }

        if (string.IsNullOrWhiteSpace(course.CourseName))
        {
            ModelState.AddModelError(nameof(Course.CourseName), "Course name is required.");
        }

        if (!ModelState.IsValid)
        {
            return View(course);
        }

        var updated = await _courseService.UpdateAsync(course);
        if (!updated)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var course = await _courseService.GetByIdAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        return View(course);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _courseService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
