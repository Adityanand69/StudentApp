using Microsoft.AspNetCore.Mvc;
using StudentApp.Models;
namespace StudentApp.Controllers;
public class StudentController : Controller
{
    static List<Student> students = new();
    static int nextId = 1;

    public IActionResult Index() => View(students);

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Student s)
    {
        if (!ModelState.IsValid) return View(s);
        s.Id = nextId++;
        students.Add(s);
        return RedirectToAction("Index");
    }

    public IActionResult Details(int id)
    {
        var s = students.FirstOrDefault(x => x.Id == id);
        if (s == null) return NotFound();
        return View(s);
    }
}
