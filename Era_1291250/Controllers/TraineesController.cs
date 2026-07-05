using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Era_1291250.Models;
using Microsoft.AspNetCore.Authorization;

namespace Era_1291250.Controllers
{
    [Authorize]
    public class TraineesController : Controller
    {
        private readonly TraineeDbContext _context;
        private readonly IAuthorizationService _authorizationService;
        
        public TraineesController(TraineeDbContext context, IAuthorizationService authorizationService)
        {
            _context = context;
            _authorizationService = authorizationService;
        }


        [Authorize(Policy = Era_1291250.Constants.Permissions.Trainees.View)]
        public async Task<IActionResult> Index()
        {
            var trainees = await _context.Trainees
                                         .Include(t => t.TraineeCourses)
                                            .ThenInclude(tc => tc.Course)
                                                .ThenInclude(c => c.Branch)
                                         .Include(t => t.TraineeCourses)
                                            .ThenInclude(tc => tc.Instructor) 
                                         .ToListAsync();

            ViewBag.Branches = await _context.Branches.ToListAsync();
            return View(trainees);
        }


        [HttpGet]
        public async Task<IActionResult> GetCoursesByBranch(int branchId)
        {
            var courses = await _context.Courses
                                        .Where(c => c.BranchId == branchId)
                                        .Select(c => new { c.CourseId, c.Name })
                                        .ToListAsync();
            return Json(courses);
        }


        [HttpGet]
        public async Task<IActionResult> GetInstructorsByCourse(int courseId)
        {
            var instructors = await _context.Instructors
                                            .Where(i => i.CourseId == courseId)
                                            .Select(i => new { i.InstructorId, i.Name })
                                            .ToListAsync();
            return Json(instructors);
        }


        [HttpGet]
        public async Task<IActionResult> GetTrainee(int id)
        {
            var trainee = await _context.Trainees
                .Include(t => t.TraineeCourses)
                    .ThenInclude(tc => tc.Course)
                    .ThenInclude(c => c.Branch)
                .Include(t => t.TraineeCourses)
                    .ThenInclude(tc => tc.Instructor) 
                .FirstOrDefaultAsync(t => t.TraineeId == id);

            if (trainee == null) return BadRequest();

            return Json(new
            {
                traineeId = trainee.TraineeId,
                name = trainee.Name,
                dob = trainee.DateOfBirth.ToString("yyyy-MM-dd"),
                phone = trainee.Phone,
                email = trainee.Email,
                photo = trainee.Photo,
                courses = trainee.TraineeCourses.Select(tc => new
                {
                    courseId = tc.CourseId,
                    courseName = tc.Course?.Name,
                    branchId = tc.Course?.BranchId,
                    branchName = tc.Course?.Branch?.Name,
                    instructorId = tc.InstructorId,
                    instructorName = tc.Instructor?.Name
                })
            });
        }


        [HttpPost]
        public async Task<IActionResult> Save(Trainee trainee, IFormFile? photo, int[] selectedCourses, int?[] selectedInstructors)
        {
            if (trainee.TraineeId > 0)
            {
                var authResult = await _authorizationService.AuthorizeAsync(User, Era_1291250.Constants.Permissions.Trainees.Edit);
                if (!authResult.Succeeded) return Forbid();
            }
            else
            {
                var authResult = await _authorizationService.AuthorizeAsync(User, Era_1291250.Constants.Permissions.Trainees.Create);
                if (!authResult.Succeeded) return Forbid();
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {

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

                    trainee.Photo = uniqueFileName;
                }

                if (trainee.TraineeId > 0)
                {

                    var existing = await _context.Trainees
                                                 .Include(t => t.TraineeCourses)
                                                 .FirstOrDefaultAsync(t => t.TraineeId == trainee.TraineeId);

                    if (existing != null)
                    {
                        existing.Name = trainee.Name;
                        existing.DateOfBirth = trainee.DateOfBirth;
                        existing.Phone = trainee.Phone;
                        existing.Email = trainee.Email;
                        existing.Photo = trainee.Photo ?? existing.Photo;


                        _context.TraineeCourses.RemoveRange(existing.TraineeCourses);


                        for (int i = 0; i < selectedCourses.Length; i++)
                        {
                            existing.TraineeCourses.Add(new TraineeCourse
                            {
                                CourseId = selectedCourses[i],
                                InstructorId = selectedInstructors.Length > i ? selectedInstructors[i] : null,
                                TraineeId = existing.TraineeId
                            });
                        }

                        _context.Trainees.Update(existing);
                    }
                }
                else
                {

                    trainee.TraineeCourses = new List<TraineeCourse>();
                    for (int i = 0; i < selectedCourses.Length; i++)
                    {
                        trainee.TraineeCourses.Add(new TraineeCourse
                        {
                            CourseId = selectedCourses[i],
                            InstructorId = selectedInstructors.Length > i ? selectedInstructors[i] : null
                        });
                    }

                    _context.Trainees.Add(trainee);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error: {ex.Message}");
                return BadRequest("Error saving trainee!");
            }
        }

        [HttpPost]
        [Authorize(Policy = Era_1291250.Constants.Permissions.Trainees.Delete)]
        public async Task<IActionResult> Delete(int id)
        {
            var trainee = await _context.Trainees.FindAsync(id);
            if (trainee == null) return NotFound();

            _context.Trainees.Remove(trainee);
            await _context.SaveChangesAsync();

            return Json(new { redirectTo = Url.Action("Index", "Trainees") });
        }
    }
}