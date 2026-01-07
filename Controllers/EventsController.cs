using BlazeTopix_API.Models;
using BlazeTopix_API.Repositories;
using BlazeTopix_API.Services;
using BlazeTopix_API.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BlazeTopix_API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class EventsController : ControllerBase
	{
		private readonly IEventRepository _eventRepository;
		private readonly IEmailService _emailService;
		private readonly ILogger<EventsController> _logger;

		public EventsController(
			IEventRepository eventRepository,
			IEmailService emailService,
			ILogger<EventsController> logger)
		{
			_eventRepository = eventRepository;
			_emailService = emailService;
			_logger = logger;
		}

		// Get all events
		[HttpGet]
		public async Task<ActionResult<IEnumerable<EventResponseVM>>> GetEvents()
		{
			var events = await _eventRepository.GetAllActiveEventsAsync();

			var response = events.Select(e => new EventResponseVM
			{
				Id = e.Id,
				Title = e.Title,
				Description = e.Description,
				Date = e.Date,
				Location = e.Location
			});

			return Ok(response);
		}

		[HttpGet("Future")]
		public async Task<ActionResult<IEnumerable<EventResponseVM>>> GetFutureEvents()
		{
			var events = await _eventRepository.GetFutureEventsAsync();

			var response = events.Select(e => new EventResponseVM
			{
				Id = e.Id,
				Title = e.Title,
				Description = e.Description,
				Date = e.Date,
				Location = e.Location
			});

			return Ok(response);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<EventResponseVM>> GetEvent(int id)
		{
			var eventData = await _eventRepository.GetEventByIdAsync(id);

			if (eventData == null)
			{
				return NotFound();
			}

			var response = new EventResponseVM
			{
				Id = eventData.Id,
				Title = eventData.Title,
				Description = eventData.Description,
				Date = eventData.Date,
				Location = eventData.Location
			};

			return Ok(response);
		}

		[HttpPost]
		public async Task<ActionResult<EventResponseVM>> CreateEvent(EventVM eventVM)
		{
	
			if (eventVM.Date <= DateTime.UtcNow)
				return BadRequest(new { message = "Event date must be in the future." });

			
			if (string.IsNullOrWhiteSpace(eventVM.Title))
				return BadRequest(new { message = "Event title is required." });

			if (string.IsNullOrWhiteSpace(eventVM.Location))
				return BadRequest(new { message = "Event location is required." });

			if (eventVM.Date < DateTime.UtcNow.AddDays(14))
			{
				return BadRequest(new { message = "Events must be scheduled at least 2 weeks in advance." });
			}

			// Prevent duplicates
			if (await _eventRepository.EventExistsAsync(
				eventVM.Title,
				eventVM.Date,
				eventVM.Location))
			{
				return Conflict(new { message = "An event with the same details already exists." });
			}

			var newEvent = new Event
			{
				Title = eventVM.Title,
				Description = eventVM.Description,
				Date = eventVM.Date,
				Location = eventVM.Location,
				CreatedBy = "Admin",
				IsActive = true
			};

			await _eventRepository.CreateEventAsync(newEvent);

			// Notifications
			var subscribers = await _eventRepository.GetActiveSubscribersAsync();

			if (subscribers.Any())
			{
				try
				{
					await _emailService.SendEventNotificationAsync(newEvent, subscribers);

					foreach (var subscriber in subscribers)
					{
						_eventRepository.AddNotificationLog(new NotificationLog
						{
							EventId = newEvent.Id,
							SubscriberId = subscriber.Id,
							Status = "Sent",
							SentAt = DateTime.UtcNow
						});
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Failed to send notifications");

					foreach (var subscriber in subscribers)
					{
						_eventRepository.AddNotificationLog(new NotificationLog
						{
							EventId = newEvent.Id,
							SubscriberId = subscriber.Id,
							Status = "Failed",
							SentAt = DateTime.UtcNow,
							ErrorMessage = ex.Message
						});
					}
				}

				await _eventRepository.SaveChangesAsync();
			}

			return CreatedAtAction(nameof(GetEvent), new { id = newEvent.Id }, new EventResponseVM
			{
				Id = newEvent.Id,
				Title = newEvent.Title,
				Description = newEvent.Description,
				Date = newEvent.Date,
				Location = newEvent.Location
			});
		}


		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateEvent(int id, EventVM eventVM)
		{
			var eventData = await _eventRepository.GetEventByIdAsync(id);

			if (eventData == null)
				return NotFound();

			
			if (eventData.Date <= DateTime.UtcNow)
				return BadRequest(new { message = "Past events cannot be updated." });

			
			if (!eventData.IsActive)
				return BadRequest(new { message = "Cancelled events cannot be updated." });

			
			if (eventVM.Date <= DateTime.UtcNow)
				return BadRequest(new { message = "Event date must be in the future." });

			
			eventData.Title = eventVM.Title;
			eventData.Description = eventVM.Description;
			eventData.Date = eventVM.Date;
			eventData.Location = eventVM.Location;

			await _eventRepository.UpdateEventAsync(eventData);

			return NoContent();
		}


		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteEvent(int id)
		{
			var eventData = await _eventRepository.GetEventByIdAsync(id);

			if (eventData == null)
				return NotFound();

			if (eventData.Date <= DateTime.UtcNow)
				return BadRequest(new { message = "Past events cannot be cancelled." });

			if (!eventData.IsActive)
				return BadRequest(new { message = "Event is already cancelled." });

			await _eventRepository.DeleteEventAsync(eventData);

			// Notify only if the event is in the future
			if (eventData.Date > DateTime.UtcNow)
			{
				try
				{
					var subscribers = await _eventRepository.GetActiveSubscribersAsync();
					await _emailService.SendEventCancellationAsync(eventData, subscribers);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, $"Failed to send cancellation emails for event {eventData.Id}");
				}
			}

			return NoContent();
		}
	}
}