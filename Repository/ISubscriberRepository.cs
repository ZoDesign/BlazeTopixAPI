using BlazeTopix_API.Models;

namespace BlazeTopix_API.Repositories
{
	public interface ISubscriberRepository
	{
		Task<Subscriber?> GetSubscriberByEmailAsync(string email);
		Task<IEnumerable<Subscriber>> GetActiveSubscribersAsync();
		Task<Subscriber> AddSubscriberAsync(Subscriber subscriber);
		Task<Subscriber> UpdateSubscriberAsync(Subscriber subscriber);
		Task SaveChangesAsync();
	}
}