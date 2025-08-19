namespace NextStepLeadGeneratorAPI.Controllers.DTOS.Requests
{
    public class EventRequest
    {
        public string Summary { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
