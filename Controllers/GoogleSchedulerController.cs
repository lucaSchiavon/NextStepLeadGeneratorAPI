using Google.Apis.Calendar.v3.Data;
using Microsoft.AspNetCore.Mvc;
using NextStepLeadGeneratorAPI.Controllers.DTOS.Requests;
using NextStepLeadGeneratorAPI.DTOS;
using NextStepLeadGeneratorAPI.Services;
using NextStepLeadGeneratorAPI.Services.DTOS;

namespace NextStepLeadGeneratorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchedulerController : ControllerBase
    {
        private readonly GoogleSchedulerSrv _googleSchedulerSrv;

        public SchedulerController(GoogleSchedulerSrv googleSchedulerSrv)
        {
            _googleSchedulerSrv = googleSchedulerSrv;
        }

        private IActionResult BuildResponse<T>(
            bool success,
            int statusCode,
            string message,
            T? data = default,
            object? errors = null)
        {
            var result = new ApiResponse<T>
            {
                Success = success,
                StatusCode = statusCode,
                Message = message,
                Data = data,
                Errors = errors
            };

            return StatusCode(statusCode, result);
        }

        [HttpGet("available-slots")]
        public IActionResult FindAvailableSlots([FromQuery] DateTime requestedStart)
        {
            //try
            //{
                var slots = _googleSchedulerSrv.FindAvailableSlots(requestedStart);
                return BuildResponse(true, 200, "Operazione completata con successo.", slots);
            //}
            //catch (Exception ex)
            //{
            //    return BuildResponse<List<CalendarSlot>>(false, 500, "Errore durante la ricerca degli slot disponibili.", null, ex.Message);
            //}
        }

        [HttpGet("available-slots-async")]
        public async Task<IActionResult> FindAvailableSlotsAsync([FromQuery] DateTime requestedStart)
        {
            //try
            //{
                var slots = await _googleSchedulerSrv.FindAvailableSlotsAsync(requestedStart);
                return BuildResponse(true, 200, "Operazione completata con successo.", slots);
            //}
            //catch (Exception ex)
            //{
            //    return BuildResponse<List<CalendarSlot>>(false, 500, "Errore durante la ricerca degli slot disponibili.", null, ex.Message);
            //}
        }

        [HttpPost("create-event")]
        public IActionResult CreateEvent([FromBody] EventRequest request)
        {
            //try
            //{
                var ev = _googleSchedulerSrv.CreateEvent(request.Summary, request.Description, request.Start, request.End);
                return BuildResponse(true, 200, "Evento creato con successo.", ev);
            //}
            //catch (Exception ex)
            //{
            //    return BuildResponse<Event>(false, 500, "Errore durante la creazione dell'evento.", null, ex.Message);
            //}
        }

        [HttpPost("create-event-async")]
        public async Task<IActionResult> CreateEventAsync([FromBody] EventRequest request)
        {
            //try
            //{
                var ev = await _googleSchedulerSrv.CreateEventAsync(request.Summary, request.Description, request.Start, request.End);
                return BuildResponse(true, 200, "Evento creato con successo.", ev);
            //}
            //catch (Exception ex)
            //{
            //    return BuildResponse<Event>(false, 500, "Errore durante la creazione dell'evento.", null, ex.Message);
            //}
        }

        [HttpGet("find-event")]
        public IActionResult FindEvent([FromQuery] DateTime dateTime, [FromQuery] string descriptionFilter)
        {
            //try
            //{
                var ev = _googleSchedulerSrv.FindEvent(dateTime, descriptionFilter);
                return BuildResponse(true, 200, ev != null ? "Evento trovato." : "Nessun evento trovato.", ev);
            //}
            //catch (Exception ex)
            //{
            //    return BuildResponse<Event>(false, 500, "Errore durante la ricerca dell'evento.", null, ex.Message);
            //}
        }

        [HttpGet("find-event-async")]
        public async Task<IActionResult> FindEventAsync([FromQuery] DateTime dateTime, [FromQuery] string descriptionFilter)
        {
            //try
            //{
                var ev = await _googleSchedulerSrv.FindEventAsync(dateTime, descriptionFilter);
                return BuildResponse(true, 200, ev != null ? "Evento trovato." : "Nessun evento trovato.", ev);
            //}
            //catch (Exception ex)
            //{
            //    return BuildResponse<Event>(false, 500, "Errore durante la ricerca dell'evento.", null, ex.Message);
            //}
        }

        [HttpDelete("delete-event")]
        public IActionResult DeleteEvent([FromQuery] DateTime dateTime, [FromQuery] string descriptionFilter)
        {
            //try
            //{
                _googleSchedulerSrv.DeleteEvent(dateTime, descriptionFilter);
                return BuildResponse<object>(true, 200, "Evento eliminato (se trovato).");
            //}
            //catch (Exception ex)
            //{
            //    return BuildResponse<object>(false, 500, "Errore durante l'eliminazione dell'evento.", null, ex.Message);
            //}
        }

        [HttpDelete("delete-event-async")]
        public async Task<IActionResult> DeleteEventAsync([FromQuery] DateTime dateTime, [FromQuery] string descriptionFilter)
        {
            //try
            //{
                await _googleSchedulerSrv.DeleteEventAsync(dateTime, descriptionFilter);
                return BuildResponse<object>(true, 200, "Evento eliminato (se trovato).");
            //}
            //catch (Exception ex)
            //{
            //    return BuildResponse<object>(false, 500, "Errore durante l'eliminazione dell'evento.", null, ex.Message);
            //}
        }

        [HttpPut("move-event")]
        public IActionResult MoveEvent([FromBody] MoveEventRequest request)
        {
            //try
            //{
                var ev = _googleSchedulerSrv.MoveEvent(request.DateTime, request.DescriptionFilter, request.NewStart, request.NewEnd);
                return BuildResponse(true, 200, ev != null ? "Evento spostato." : "Nessun evento trovato.", ev);
            //}
            //catch (Exception ex)
            //{
            //    return BuildResponse<Event>(false, 500, "Errore durante lo spostamento dell'evento.", null, ex.Message);
            //}
        }

        [HttpPut("move-event-async")]
        public async Task<IActionResult> MoveEventAsync([FromBody] MoveEventRequest request)
        {
            //try
            //{
                var ev = await _googleSchedulerSrv.MoveEventAsync(request.DateTime, request.DescriptionFilter, request.NewStart, request.NewEnd);
                return BuildResponse(true, 200, ev != null ? "Evento spostato." : "Nessun evento trovato.", ev);
            //}
            //catch (Exception ex)
            //{
            //    return BuildResponse<Event>(false, 500, "Errore durante lo spostamento dell'evento.", null, ex.Message);
            //}
        }
    }


   
}
