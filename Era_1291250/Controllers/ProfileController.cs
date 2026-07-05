using Era_1291250.Data;
using Era_1291250.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Era_1291250.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly TraineeDbContext _context;

        public ProfileController(TraineeDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var instructor = await _context.Instructors.FirstOrDefaultAsync(i => i.Email == email);
            if (instructor != null)
            {
                ViewBag.ProfileType = "Instructor";
                var pendingRequest = await _context.InstructorEditRequests
                    .Where(r => r.InstructorId == instructor.InstructorId && !r.IsApproved && !r.IsRejected)
                    .OrderByDescending(r => r.RequestDate)
                    .FirstOrDefaultAsync();
                ViewBag.PendingRequest = pendingRequest;
                return View("InstructorProfile", instructor);
            }

            var trainee = await _context.Trainees.FirstOrDefaultAsync(t => t.Email == email);
            if (trainee != null)
            {
                ViewBag.ProfileType = "Trainee";
                var pendingRequest = await _context.TraineeEditRequests
                    .Where(r => r.TraineeId == trainee.TraineeId && !r.IsApproved && !r.IsRejected)
                    .OrderByDescending(r => r.RequestDate)
                    .FirstOrDefaultAsync();
                ViewBag.PendingRequest = pendingRequest;
                return View("TraineeProfile", trainee);
            }

            return View("NoProfileFound");
        }

        [HttpGet]
        public async Task<IActionResult> EditInstructor(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor == null || instructor.Email != User.Identity?.Name)
            {
                return Unauthorized();
            }
            return View(instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditInstructor(int id, [Bind("InstructorId,Name,Phone,Email")] Instructor instructor, IFormFile? photo)
        {
            var email = User.Identity?.Name;
            if (instructor.Email != email) return Unauthorized();

            if (ModelState.IsValid)
            {
                var request = new InstructorEditRequest
                {
                    InstructorId = id,
                    RequestedName = instructor.Name,
                    RequestedPhone = instructor.Phone,
                    RequestedEmail = instructor.Email,
                    RequestDate = DateTime.Now,
                    IsApproved = false,
                    IsRejected = false
                };

                if (photo != null && photo.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    var fileName = Path.GetFileNameWithoutExtension(photo.FileName);
                    var extension = Path.GetExtension(photo.FileName);
                    var uniqueFileName = $"{fileName}_{DateTime.Now.Ticks}{extension}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await photo.CopyToAsync(stream);

                    request.RequestedPhoto = uniqueFileName;
                }

                _context.InstructorEditRequests.Add(request);
                await _context.SaveChangesAsync();
                TempData["msg"] = "Profile edit request submitted successfully. Waiting for Admin approval.";
                return RedirectToAction("Index");
            }
            return View(instructor);
        }

        [HttpGet]
        public async Task<IActionResult> EditTrainee(int id)
        {
            var trainee = await _context.Trainees.FindAsync(id);
            if (trainee == null || trainee.Email != User.Identity?.Name)
            {
                return Unauthorized();
            }
            return View(trainee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTrainee(int id, [Bind("TraineeId,Name,DateOfBirth,Phone,Email")] Trainee trainee, IFormFile? photo)
        {
            var email = User.Identity?.Name;
            if (trainee.Email != email) return Unauthorized();

            if (ModelState.IsValid)
            {
                var request = new TraineeEditRequest
                {
                    TraineeId = id,
                    RequestedName = trainee.Name,
                    RequestedDateOfBirth = trainee.DateOfBirth,
                    RequestedPhone = trainee.Phone,
                    RequestedEmail = trainee.Email,
                    RequestDate = DateTime.Now,
                    IsApproved = false,
                    IsRejected = false
                };

                if (photo != null && photo.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    var fileName = Path.GetFileNameWithoutExtension(photo.FileName);
                    var extension = Path.GetExtension(photo.FileName);
                    var uniqueFileName = $"{fileName}_{DateTime.Now.Ticks}{extension}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await photo.CopyToAsync(stream);

                    request.RequestedPhoto = uniqueFileName;
                }

                _context.TraineeEditRequests.Add(request);
                await _context.SaveChangesAsync();
                TempData["msg"] = "Profile edit request submitted successfully. Waiting for Admin approval.";
                return RedirectToAction("Index");
            }
            return View(trainee);
        }
    }
}
