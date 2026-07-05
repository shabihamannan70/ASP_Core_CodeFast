using Era_1291250.Data;
using Era_1291250.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Era_1291250.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminApprovalsController : Controller
    {
        private readonly TraineeDbContext _context;

        public AdminApprovalsController(TraineeDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new PendingApprovalsViewModel
            {
                PendingInstructorRequests = await _context.InstructorEditRequests
                    .Include(r => r.Instructor)
                    .Where(r => !r.IsApproved && !r.IsRejected)
                    .OrderBy(r => r.RequestDate)
                    .ToListAsync(),
                    
                PendingTraineeRequests = await _context.TraineeEditRequests
                    .Include(r => r.Trainee)
                    .Where(r => !r.IsApproved && !r.IsRejected)
                    .OrderBy(r => r.RequestDate)
                    .ToListAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveInstructor(int id)
        {
            var request = await _context.InstructorEditRequests.Include(r => r.Instructor).FirstOrDefaultAsync(r => r.Id == id);
            if (request != null && !request.IsApproved && !request.IsRejected)
            {
                var instructor = request.Instructor;
                if (instructor != null)
                {
                    instructor.Name = request.RequestedName ?? instructor.Name;
                    instructor.Phone = request.RequestedPhone ?? instructor.Phone;
                    if (!string.IsNullOrEmpty(request.RequestedPhoto))
                    {
                        instructor.Photo = request.RequestedPhoto;
                    }
                    
                    request.IsApproved = true;
                    await _context.UpdateInstructorAsync(instructor); // Call the stored procedure or just use EF Core save
                    await _context.SaveChangesAsync();
                    
                    TempData["msg"] = "Instructor profile update approved successfully.";
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectInstructor(int id)
        {
            var request = await _context.InstructorEditRequests.FindAsync(id);
            if (request != null)
            {
                request.IsRejected = true;
                await _context.SaveChangesAsync();
                TempData["msg"] = "Instructor profile update rejected.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveTrainee(int id)
        {
            var request = await _context.TraineeEditRequests.Include(r => r.Trainee).FirstOrDefaultAsync(r => r.Id == id);
            if (request != null && !request.IsApproved && !request.IsRejected)
            {
                var trainee = request.Trainee;
                if (trainee != null)
                {
                    trainee.Name = request.RequestedName ?? trainee.Name;
                    trainee.Phone = request.RequestedPhone ?? trainee.Phone;
                    if (request.RequestedDateOfBirth.HasValue)
                    {
                        trainee.DateOfBirth = request.RequestedDateOfBirth.Value;
                    }
                    if (!string.IsNullOrEmpty(request.RequestedPhoto))
                    {
                        trainee.Photo = request.RequestedPhoto;
                    }

                    request.IsApproved = true;
                    _context.Trainees.Update(trainee);
                    await _context.SaveChangesAsync();
                    
                    TempData["msg"] = "Trainee profile update approved successfully.";
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectTrainee(int id)
        {
            var request = await _context.TraineeEditRequests.FindAsync(id);
            if (request != null)
            {
                request.IsRejected = true;
                await _context.SaveChangesAsync();
                TempData["msg"] = "Trainee profile update rejected.";
            }
            return RedirectToAction("Index");
        }
    }
}
