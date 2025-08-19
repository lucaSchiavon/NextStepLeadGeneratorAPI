namespace NextStepLeadGeneratorAPI.Controllers.DTOS.Requests
{
    public class MoveEventRequest
    {
        public DateTime DateTime { get; set; }
        public string DescriptionFilter { get; set; } = string.Empty;
        public DateTime NewStart { get; set; }
        public DateTime NewEnd { get; set; }
    }
}
