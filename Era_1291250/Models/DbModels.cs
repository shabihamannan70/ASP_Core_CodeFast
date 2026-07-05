using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Era_1291250.Models
{
    public class Branch
    {
        public int BranchId { get; set; }
        [Required,StringLength(100),Display(Name= "Name")]
        public string Name { get; set; } = default!;
        [Required, Display(Name = "Phone")]
        public string Phone { get; set; } = default!;
        [Required, StringLength(200), Display(Name = "Address")]
        public string Address { get; set; } = default!;
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
    public class Course
    {
        public int CourseId { get; set; }
        [Required, StringLength(50), Display(Name = "Name")]
        public string Name { get; set; } = default!;
        [Required]
        public decimal Duration { get; set; }
        [Required]
        public decimal Fee { get; set; }
        [ForeignKey("Branch")]
        public int BranchId { get; set; }
        public Branch? Branch { get; set; } = default!;
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
    }
    public class Instructor
    {
        public int InstructorId { get; set; }
        [Required, StringLength(50), Display(Name = "Name")]
        public string Name { get; set; } = default!;
        [Required]
        public string Phone { get; set; } = default!;
        [Required]
        public string Email { get; set; } = default!;
        
        public string? Photo { get; set; } = default!;
        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public Course? Course { get; set; } = default!;

    }
    public class Trainee
    {
        public int TraineeId { get; set; }
        [Required, StringLength(50), Display(Name = "Name")]
        public string Name { get; set; } = default!;
        [Required,Column(TypeName ="date"),DisplayFormat(DataFormatString ="{0:yyyy-MM-dd}",ApplyFormatInEditMode =true),Display(Name= "Date Of Birth")]
        public DateTime DateOfBirth { get; set; }
        [Required]

        public string Phone { get; set; } = default!;
        [Required]

        public string Email { get; set; } = default!;
        

        public string? Photo { get; set; } = default!;
        public ICollection<TraineeCourse> TraineeCourses { get; set; } = new List<TraineeCourse>();


    }
    public class TraineeCourse
    {
        public int TraineeCourseId { get; set; }

        public int TraineeId { get; set; }
        public Trainee Trainee { get; set; } = default!;

        public int CourseId { get; set; }

        public Course? Course { get; set; } = default!;
        public int? InstructorId { get; set; }
        public Instructor? Instructor { get; set; } = default!;
    }

    public class InstructorEditRequest
    {
        public int Id { get; set; }
        public int InstructorId { get; set; }
        public Instructor? Instructor { get; set; }
        public string? RequestedName { get; set; }
        public string? RequestedPhone { get; set; }
        public string? RequestedEmail { get; set; }
        public string? RequestedPhoto { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public DateTime RequestDate { get; set; }
    }

    public class TraineeEditRequest
    {
        public int Id { get; set; }
        public int TraineeId { get; set; }
        public Trainee? Trainee { get; set; }
        public string? RequestedName { get; set; }
        public DateTime? RequestedDateOfBirth { get; set; }
        public string? RequestedPhone { get; set; }
        public string? RequestedEmail { get; set; }
        public string? RequestedPhoto { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public DateTime RequestDate { get; set; }
    }
    public class TraineeDbContext : DbContext
    {
        public TraineeDbContext(DbContextOptions<TraineeDbContext> options):base(options) 
        {
           
        }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Trainee> Trainees { get; set; }
        public DbSet<TraineeCourse> TraineeCourses { get; set; }
        public DbSet<InstructorEditRequest> InstructorEditRequests { get; set; }
        public DbSet<TraineeEditRequest> TraineeEditRequests { get; set; }

       

        // Stored procedure methods
        public async Task InsertInstructorAsync(Instructor instructor)
        {
            await Database.ExecuteSqlRawAsync(
                "EXEC InsertInstructor @p0, @p1, @p2, @p3, @p4",
                instructor.Name, instructor.Phone, instructor.Email, instructor.Photo, instructor.CourseId);
        }

        public async Task UpdateInstructorAsync(Instructor instructor)
        {
            await Database.ExecuteSqlRawAsync(
                "EXEC UpdateInstructor @p0, @p1, @p2, @p3, @p4, @p5",
                instructor.InstructorId, instructor.Name, instructor.Phone, instructor.Email, instructor.Photo, instructor.CourseId);
        }

        public async Task DeleteInstructorAsync(int instructorId)
        {
            await Database.ExecuteSqlRawAsync("EXEC DeleteInstructor @p0", instructorId);
        }
    }
}
