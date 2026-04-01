using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TranspoLink.Modules.Notification.Application.Interfaces;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Notification.Application.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class MarkNotificationAsReadController : ControllerBase
    {
        private readonly INotificationService _service;

        public MarkNotificationAsReadController(INotificationService service)
            => _service = service;

        [HttpPatch("{notificationId:guid}/mark-as-read")]
        public async Task<IActionResult> MarkNotificationAsRead(
            Guid notificationId,
            CancellationToken ct)
        {
            var notification = await _service.GetByIdAsync(notificationId, ct);
            if (notification is null) return NotFound();

            // Only admin can mark anyone's notification — others can only mark their own
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role != nameof(UserRole.Admin))
            {
                var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                if (notification.UserID != userId) return Forbid();
            }

            var success = await _service.MarkAsReadAsync(notificationId, ct);
            return success ? NoContent() : NotFound();
        }
    }
}