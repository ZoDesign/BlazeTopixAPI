using BlazeTopix_API.Models;
using BlazeTopix_API.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BlazeTopix_API.Services
{
	public interface IEmailService
	{
		Task SendEventNotificationAsync(Event eventData, List<Subscriber> subscribers);
		Task SendWelcomeEmailAsync(Subscriber subscriber);
		Task SendEventCancellationAsync(Event eventData, List<Subscriber> subscribers);
		Task SendUnsubscribeEmailAsync(Subscriber subscriber);
	}
}
