namespace NextStepLeadGeneratorAPI.Services.DTOS
{
    public class CalendarSlot
    {
        public DateTime Start { get; set; }
        public DateTime End => Start.AddHours(1);
        public int DistanceMinutes { get; set; }
    }
}
