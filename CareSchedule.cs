using System;

namespace PetCarePro
{
    public class CareSchedule
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public string Food { get; set; } = "";
        public string Portion { get; set; } = "";
        public TimeSpan FeedingTime { get; set; }
        public string Notes { get; set; } = "";
    }
}
