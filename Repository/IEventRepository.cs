using BlazeTopix_API.Models;

namespace BlazeTopix_API.Repositories
{
	public interface IEventRepository
	{
		Task<IEnumerable<Event>> GetAllActiveEventsAsync();
		Task<IEnumerable<Event>> GetFutureEventsAsync();
		Task<Event?> GetEventByIdAsync(int id);
		Task<Event> CreateEventAsync(Event eventData);
		Task<bool> EventExistsAsync(string title, DateTime date, string location);
		Task<Event> UpdateEventAsync(Event eventData);
		Task<Event> DeleteEventAsync(Event eventData);
		Task<List<Subscriber>> GetActiveSubscribersAsync();
		void AddNotificationLog(NotificationLog log);
		Task SaveChangesAsync();
	}
}