using Era_1291250.Data;
using Era_1291250.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Era_1291250.ViewComponents
{
    public class InstructorListViewComponent : ViewComponent
    {
        private readonly TraineeDbContext _context;

        public InstructorListViewComponent(TraineeDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var instructors = await _context.Instructors
                                            .Include(i => i.Course)
                                            .ToListAsync();
            return View(instructors);
        }
    }
}
