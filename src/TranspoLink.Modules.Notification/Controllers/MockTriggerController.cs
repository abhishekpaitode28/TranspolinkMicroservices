using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Notification.MockEvents;
using TranspoLink.SharedKernel.EventBus;

namespace TranspoLink.Modules.Notification.Application.Controllers
{
    /// <summary>
    /// PURPOSE: For demo/interview only — manually fire events to show
    /// the full event-driven notification flow working end to end.
    /// </summary>
    [ApiController]
    [Route("api/notifications/mock")]
    public class MockTriggerController : ControllerBase
    {
        private readonly IEventBus _bus;

        public MockTriggerController(IEventBus bus) => _bus = bus;

        /// POST api/notifications/mock/incident-created
        [HttpPost("incident-created")]
        public async Task<IActionResult> TriggerIncidentCreated(CancellationToken ct)
        {
            await _bus.PublishAsync(new IncidentCreatedEvent
            {
                IncidentId = Guid.NewGuid(),
                ReportedBy = Guid.NewGuid(),
                Location = "MG Road, Bangalore",
                Type = "Accident"
            }, ct);

            return Ok(new { message = "IncidentCreated event fired. Check GET /api/notifications/all" });
        }

        /// POST api/notifications/mock/incident-resolved
        [HttpPost("incident-resolved")]
        public async Task<IActionResult> TriggerIncidentResolved(CancellationToken ct)
        {
            await _bus.PublishAsync(new IncidentResolvedEvent
            {
                IncidentId = Guid.NewGuid(),
                ResolvedBy = Guid.NewGuid(),
                Notes = "Road cleared successfully"
            }, ct);

            return Ok(new { message = "IncidentResolved event fired. Check GET /api/notifications/all" });
        }

        /// POST api/notifications/mock/route-delayed
        [HttpPost("route-delayed")]
        public async Task<IActionResult> TriggerRouteDelayed(CancellationToken ct)
        {
            await _bus.PublishAsync(new RouteDelayedEvent
            {
                RouteId = Guid.NewGuid(),
                DelayMinutes = 25
            }, ct);

            return Ok(new { message = "RouteDelayed event fired. Check GET /api/notifications/all" });
        }

        /// POST api/notifications/mock/compliance-due
        [HttpPost("compliance-due")]
        public async Task<IActionResult> TriggerComplianceDue(CancellationToken ct)
        {
            await _bus.PublishAsync(new ComplianceDueEvent
            {
                RecordId = Guid.NewGuid(),
                Deadline = DateTime.UtcNow.AddDays(3)
            }, ct);

            return Ok(new { message = "ComplianceDue event fired. Check GET /api/notifications/all" });
        }

        /// POST api/notifications/mock/schedule-changed
        [HttpPost("schedule-changed")]
        public async Task<IActionResult> TriggerScheduleChanged(CancellationToken ct)
        {
            await _bus.PublishAsync(new ScheduleChangedEvent
            {
                RouteId = Guid.NewGuid(),
                NewSchedule = "06:00 - 22:00, every 15 min"
            }, ct);

            return Ok(new { message = "ScheduleChanged event fired. Check GET /api/notifications/all" });
        }
    }
}