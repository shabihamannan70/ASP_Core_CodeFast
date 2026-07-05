using System.Collections.Generic;

namespace Era_1291250.Models
{
    public class PendingApprovalsViewModel
    {
        public List<InstructorEditRequest> PendingInstructorRequests { get; set; } = new List<InstructorEditRequest>();
        public List<TraineeEditRequest> PendingTraineeRequests { get; set; } = new List<TraineeEditRequest>();
    }
}
