using BlazeTopix_API.Models;
using BlazeTopix_API.Repositories;
using BlazeTopix_API.Services;
using BlazeTopix_API.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BlazeTopix_API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class SubscribersController : ControllerBase
	{
		private readonly ISubscriberRepository _subscriberRepository;
		private readonly IEmailService _emailService;
		private readonly ILogger<SubscribersController> _logger;

		public SubscribersController(
			ISubscriberRepository subscriberRepository,
			IEmailService emailService,
			ILogger<SubscribersController> logger)
		{
			_subscriberRepository = subscriberRepository;
			_emailService = emailService;
			_logger = logger;
		}

		[HttpPost]
		public async Task<IActionResult> Subscribe(SubscriberVM subscriberVM)
		{
			if (subscriberVM == null || string.IsNullOrWhiteSpace(subscriberVM.Email))
				return BadRequest(new { message = "Email is required." });

			var email = subscriberVM.Email.Trim();
			var name = string.IsNullOrWhiteSpace(subscriberVM.Name) ? "Subscriber" : subscriberVM.Name.Trim();

			var existingSubscriber = await _subscriberRepository.GetSubscriberByEmailAsync(email);

			if (existingSubscriber != null)
			{
				existingSubscriber.Name = name;

				if (!existingSubscriber.IsActive)
				{
					existingSubscriber.IsActive = true;
					existingSubscriber.SubscribedDate = DateTime.UtcNow;
					existingSubscriber.UnsubscribedDate = null;
				}

				await _subscriberRepository.UpdateSubscriberAsync(existingSubscriber);

				if (existingSubscriber.IsActive)
				{
					try
					{
						await _emailService.SendWelcomeEmailAsync(existingSubscriber);
					}
					catch (Exception ex)
					{
						_logger.LogError(ex, $"Failed to send welcome email to {existingSubscriber.Email}");
					}
				}

				return Ok(new
				{
					message = $"Subscriber {existingSubscriber.Email} updated successfully."
				});
			}

			var subscriber = new Subscriber
			{
				Name = name,
				Email = email,
				IsActive = true,
				SubscribedDate = DateTime.UtcNow
			};

			await _subscriberRepository.AddSubscriberAsync(subscriber);

			try
			{
				await _emailService.SendWelcomeEmailAsync(subscriber);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Failed to send welcome email to {subscriber.Email}");
			}

			return Ok(new
			{
				message = $"User {subscriber.Email} successfully subscribed."
			});
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Subscriber>>> GetSubscribers()
		{
			var subscribers = await _subscriberRepository.GetActiveSubscribersAsync();
			return Ok(subscribers);
		}

		[HttpPost("unsubscribe")]
		public async Task<IActionResult> Unsubscribe([FromBody] UnsubscribeRequest request)
		{
			var subscriber = await _subscriberRepository.GetSubscriberByEmailAsync(request.Email);

			if (subscriber == null)
				return NotFound(new { message = "Email not found in our subscriber list." });

			if (!subscriber.IsActive)
				return BadRequest(new { message = "User is already unsubscribed." });

			subscriber.IsActive = false;
			subscriber.UnsubscribedDate = DateTime.UtcNow;

			await _subscriberRepository.UpdateSubscriberAsync(subscriber);

			try
			{
				await _emailService.SendUnsubscribeEmailAsync(subscriber);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Failed to send unsubscribe email to {subscriber.Email}");
			}

			return Ok(new { message = $"User {subscriber.Email} has been unsubscribed successfully." });
		}
	}
}