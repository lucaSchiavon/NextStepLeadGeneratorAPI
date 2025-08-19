using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using NextStepLeadGeneratorAPI.Services.DTOS;

namespace NextStepLeadGeneratorAPI.Services
{
    public class GoogleSchedulerSrv
    {
        private readonly CalendarService _calendarService;
        private readonly string _calendarId;
        private readonly HashSet<DateTime> _holidays;

        public GoogleSchedulerSrv(CalendarService calendarService, string calendarId, string holidaysFilePath)
        {
            _calendarService = calendarService;
            _calendarId = calendarId;

            _holidays = File.ReadAllLines(holidaysFilePath)
                            .Where(line => !string.IsNullOrWhiteSpace(line))
                            .Select(line => DateTime.Parse(line).Date)
                            .ToHashSet();
        }

        public List<CalendarSlot> FindAvailableSlots(DateTime requestedStart)
        {
            var dayOfWeek = requestedStart.DayOfWeek;

            // 🔹 1. Verifica festività e domenica
            if (_holidays.Contains(requestedStart.Date) || dayOfWeek == DayOfWeek.Sunday)
                return new List<CalendarSlot>();

            DateTime dayStart, dayEnd;
            switch (dayOfWeek)
            {
                case DayOfWeek.Saturday:
                    dayStart = requestedStart.Date.AddHours(9);
                    dayEnd = requestedStart.Date.AddHours(12);
                    break;
                default: // Lun–Ven
                    dayStart = requestedStart.Date.AddHours(8);
                    dayEnd = requestedStart.Date.AddHours(19);
                    break;
            }

            var lastStart = dayEnd.AddHours(-1);

            // 🔹 2. FreeBusy sincrono
            var request = new FreeBusyRequest
            {
                TimeMin = dayStart,
                TimeMax = dayEnd,
                TimeZone = "Europe/Rome",
                Items = new List<FreeBusyRequestItem> { new FreeBusyRequestItem { Id = _calendarId } }
            };

            var freeBusy = _calendarService.Freebusy.Query(request).Execute();
            var busyTimes = freeBusy.Calendars[_calendarId].Busy
                                    .Select(b => (Start: b.Start.Value, End: b.End.Value))
                                    .ToList();

            // 🔹 3. Genera candidati (escludendo 13–14 Lun–Ven)
            var candidates = new List<CalendarSlot>();
            for (var slot = dayStart; slot <= lastStart; slot = slot.AddHours(1))
            {
                if (dayOfWeek != DayOfWeek.Saturday && slot.Hour == 13) continue;

                candidates.Add(new CalendarSlot
                {
                    Start = slot,
                    DistanceMinutes = (int)Math.Abs((slot - requestedStart).TotalMinutes)
                });
            }

            // 🔹 4. Filtra slot liberi
            var freeSlots = candidates
                .Where(c => !busyTimes.Any(b => Overlaps(c.Start, c.End, b.Start, b.End)))
                .ToList();

            // 🔹 5. Controlla se lo slot richiesto è libero
            var requested = freeSlots.FirstOrDefault(s => s.Start == requestedStart);
            if (requested != null) return new List<CalendarSlot> { requested };

            // 🔹 6. Altrimenti restituisci i 3 slot più vicini
            return freeSlots.OrderBy(s => s.DistanceMinutes).Take(3).ToList();
        }


        public async Task<List<CalendarSlot>> FindAvailableSlotsAsync(DateTime requestedStart)
        {
            var dayOfWeek = requestedStart.DayOfWeek;

            if (_holidays.Contains(requestedStart.Date)) return new List<CalendarSlot>();
            if (dayOfWeek == DayOfWeek.Sunday) return new List<CalendarSlot>();

            DateTime dayStart, dayEnd;
            switch (dayOfWeek)
            {
                case DayOfWeek.Saturday:
                    dayStart = requestedStart.Date.AddHours(9);
                    dayEnd = requestedStart.Date.AddHours(12);
                    break;
                default:
                    dayStart = requestedStart.Date.AddHours(8);
                    dayEnd = requestedStart.Date.AddHours(19);
                    break;
            }

            var lastStart = dayEnd.AddHours(-1);

            var request = new FreeBusyRequest
            {
                TimeMin = dayStart,
                TimeMax = dayEnd,
                TimeZone = "Europe/Rome",
                Items = new List<FreeBusyRequestItem> { new FreeBusyRequestItem { Id = _calendarId } }
            };

            var freeBusy = await _calendarService.Freebusy.Query(request).ExecuteAsync();
            var busyTimes = freeBusy.Calendars[_calendarId].Busy
                                    .Select(b => (Start: b.Start.Value, End: b.End.Value))
                                    .ToList();

            var candidates = new List<CalendarSlot>();
            for (var slot = dayStart; slot <= lastStart; slot = slot.AddHours(1))
            {
                if (dayOfWeek != DayOfWeek.Saturday && slot.Hour == 13) continue;

                candidates.Add(new CalendarSlot
                {
                    Start = slot,
                    DistanceMinutes = (int)Math.Abs((slot - requestedStart).TotalMinutes)
                });
            }

            var freeSlots = candidates
                .Where(c => !busyTimes.Any(b => Overlaps(c.Start, c.End, b.Start, b.End)))
                .ToList();

            var requested = freeSlots.FirstOrDefault(s => s.Start == requestedStart);
            if (requested != null) return new List<CalendarSlot> { requested };

            return freeSlots.OrderBy(s => s.DistanceMinutes).Take(3).ToList();
        }



        public Event CreateEvent(string summary, string description, DateTime start, DateTime end)
        {
            var newEvent = new Event
            {
                Summary = summary,
                Description = description,
                Start = new EventDateTime { DateTime = start, TimeZone = "Europe/Rome" },
                End = new EventDateTime { DateTime = end, TimeZone = "Europe/Rome" }
            };

            var request = _calendarService.Events.Insert(newEvent, _calendarId);
            return request.Execute();
        }

        public async Task<Event> CreateEventAsync(string summary, string description, DateTime start, DateTime end)
        {
            var newEvent = new Event
            {
                Summary = summary,
                Description = description,
                Start = new EventDateTime { DateTime = start, TimeZone = "Europe/Rome" },
                End = new EventDateTime { DateTime = end, TimeZone = "Europe/Rome" }
            };

            var request = _calendarService.Events.Insert(newEvent, _calendarId);
            return await request.ExecuteAsync();
        }

        public Event? FindEvent(DateTime dateTime, string descriptionFilter)
        {
            var request = _calendarService.Events.List(_calendarId);
            request.TimeMin = dateTime.AddMinutes(-1);
            request.TimeMax = dateTime.AddMinutes(1);
            request.SingleEvents = true;
            request.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

            var events = request.Execute();
            return events.Items.FirstOrDefault(ev =>
                !string.IsNullOrEmpty(ev.Description) &&
                ev.Description.Contains(descriptionFilter, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<Event?> FindEventAsync(DateTime dateTime, string descriptionFilter)
        {
            var request = _calendarService.Events.List(_calendarId);
            request.TimeMin = dateTime.AddMinutes(-1);
            request.TimeMax = dateTime.AddMinutes(1);
            request.SingleEvents = true;
            request.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

            var events = await request.ExecuteAsync();
            return events.Items.FirstOrDefault(ev =>
                !string.IsNullOrEmpty(ev.Description) &&
                ev.Description.Contains(descriptionFilter, StringComparison.OrdinalIgnoreCase));
        }

        public void DeleteEvent(DateTime dateTime, string descriptionFilter)
        {
            var ev = FindEvent(dateTime, descriptionFilter);
            if (ev != null)
            {
                _calendarService.Events.Delete(_calendarId, ev.Id).Execute();
                Console.WriteLine($"Evento eliminato: {ev.Summary} ({ev.Start.DateTime})");
            }
            else Console.WriteLine("Nessun evento trovato da cancellare.");
        }

        public async Task DeleteEventAsync(DateTime dateTime, string descriptionFilter)
        {
            var ev = await FindEventAsync(dateTime, descriptionFilter);
            if (ev != null)
            {
                await _calendarService.Events.Delete(_calendarId, ev.Id).ExecuteAsync();
                Console.WriteLine($"Evento eliminato: {ev.Summary} ({ev.Start.DateTime})");
            }
            else Console.WriteLine("Nessun evento trovato da cancellare.");
        }

        public Event? MoveEvent(DateTime dateTime, string descriptionFilter, DateTime newStart, DateTime newEnd)
        {
            var ev = FindEvent(dateTime, descriptionFilter);
            if (ev == null)
            {
                Console.WriteLine("Nessun evento trovato da spostare.");
                return null;
            }

            ev.Start = new EventDateTime { DateTime = newStart, TimeZone = "Europe/Rome" };
            ev.End = new EventDateTime { DateTime = newEnd, TimeZone = "Europe/Rome" };

            var updated = _calendarService.Events.Update(ev, _calendarId, ev.Id).Execute();
            Console.WriteLine($"Evento spostato: {updated.Summary} → {updated.Start.DateTime}");
            return updated;
        }

        public async Task<Event?> MoveEventAsync(DateTime dateTime, string descriptionFilter, DateTime newStart, DateTime newEnd)
        {
            var ev = await FindEventAsync(dateTime, descriptionFilter);
            if (ev == null)
            {
                Console.WriteLine("Nessun evento trovato da spostare.");
                return null;
            }

            ev.Start = new EventDateTime { DateTime = newStart, TimeZone = "Europe/Rome" };
            ev.End = new EventDateTime { DateTime = newEnd, TimeZone = "Europe/Rome" };

            var updated = await _calendarService.Events.Update(ev, _calendarId, ev.Id).ExecuteAsync();
            Console.WriteLine($"Evento spostato: {updated.Summary} → {updated.Start.DateTime}");
            return updated;
        }


        #region private functions

        private bool Overlaps(DateTime s1, DateTime e1, DateTime s2, DateTime e2)
        {
            return s1 < e2 && e1 > s2;
        }

        #endregion
    }
}
