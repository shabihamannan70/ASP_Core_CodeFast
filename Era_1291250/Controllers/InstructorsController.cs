using Era_1291250.Data;
using Era_1291250.Models;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
using Era_1291250.Constants;

namespace Era_1291250.Controllers
{
    [Authorize]
    public class InstructorsController : Controller
    {
        private readonly TraineeDbContext _context;

        public InstructorsController(TraineeDbContext context) 
        { 
            _context = context; 
        }

        // GET: Instructors
        [Authorize(Policy = Permissions.Instructors.View)]
        public IActionResult Index()
        {
            // This will render the InstructorList View Component
            return View();
        }

        // GET: Instructors/Create
        [Authorize(Policy = Permissions.Instructors.Create)]
        [HttpGet]
        public IActionResult Create()
        {
            // Load courses for dropdown
            ViewBag.Courses = _context.Courses.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Permissions.Instructors.Create)]
        public async Task<IActionResult> Create([Bind("InstructorId,Name,Phone,Email,Photo,CourseId")] Instructor instructor, IFormFile photo)
        {
            if (ModelState.IsValid)
            {
                if (photo != null && photo.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Path.GetFileNameWithoutExtension(photo.FileName);
                    var extension = Path.GetExtension(photo.FileName);
                    var uniqueFileName = $"{fileName}_{DateTime.Now.Ticks}{extension}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await photo.CopyToAsync(stream);

                    instructor.Photo = uniqueFileName; // store only filename in DB
                }

                await _context.InsertInstructorAsync(instructor);
                return RedirectToAction("Index");
            }
            ViewBag.Courses = _context.Courses.ToList();
            return View(instructor);
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Instructors.Edit)]
        public async Task<IActionResult> Edit(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor == null)
            {
                return NotFound();
            }

            ViewBag.Courses = _context.Courses.ToList();
            return View(instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Permissions.Instructors.Edit)]
        public async Task<IActionResult> Edit(int id, [Bind("InstructorId,Name,Phone,Email,Photo,CourseId")] Instructor instructor, IFormFile? photo)
        {
            if (ModelState.IsValid)
            {
                if (photo != null && photo.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Delete old photo if exists
                    if (!string.IsNullOrEmpty(instructor.Photo))
                    {
                        var oldFilePath = Path.Combine(uploadsFolder, instructor.Photo);
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    // Save new photo
                    var fileName = Path.GetFileNameWithoutExtension(photo.FileName);
                    var extension = Path.GetExtension(photo.FileName);
                    var uniqueFileName = $"{fileName}_{DateTime.Now.Ticks}{extension}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await photo.CopyToAsync(stream);

                    instructor.Photo = uniqueFileName;
                }

                await _context.UpdateInstructorAsync(instructor);
                return RedirectToAction("Index");
            }

            ViewBag.Courses = _context.Courses.ToList();
            return View(instructor);
        }

        // GET: Instructors/Details/5
        [Authorize(Policy = Permissions.Instructors.View)]
        public async Task<IActionResult> Details(int? id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor == null)
            {
                return NotFound();
            }
            return View(instructor);
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Instructors.Delete)]
        public async Task<IActionResult> Delete(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor == null)
            {
                return NotFound();
            }
            return View(instructor); // shows confirmation page
        }

        // POST: Instructors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Permissions.Instructors.Delete)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor != null)
            {
                // Remove photo file if exists
                if (!string.IsNullOrEmpty(instructor.Photo))
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images");
                    var oldFilePath = Path.Combine(uploadsFolder, instructor.Photo);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // Delete instructor record from DB
                await _context.DeleteInstructorAsync(id);
            }

            return RedirectToAction("Index");
        }


    }
}
