using BlazeTopix_API.Data;
using BlazeTopix_API.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazeTopix_API.Repositories
{
	public class EventRepository : IEventRepository
	{
		private readonly BlazeTopixDbContext _context;

		public EventRepository(BlazeTopixDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<Event>> GetAllActiveEventsAsync()
		{
			return await _context.Events
				.Where(e => e.IsActive)
				.OrderBy(e => e.Date)
				.ToListAsync();
		}

		public async Task<IEnumerable<Event>> GetFutureEventsAsync()
		{
			return await _context.Events
				.Where(e => e.IsActive && e.Date >= DateTime.Now)
				.OrderBy(e => e.Date)
				.ToListAsync();
		}

		public async Task<Event?> GetEventByIdAsync(int id)
		{
			return await _context.Events.FindAsync(id);
		}

		public async Task<Event> CreateEventAsync(Event eventData)
		{
			_context.Events.Add(eventData);
			await _context.SaveChangesAsync();
			return eventData;
		}

		public async Task<bool> EventExistsAsync(string title, DateTime date, string location)
		{
			return await _context.Events.AnyAsync(e =>
				e.Title == title &&
				e.Date == date &&
				e.Location == location &&
				e.IsActive
			);
		}

		public async Task<Event> UpdateEventAsync(Event eventData)
		{
			_context.Events.Update(eventData);
			await _context.SaveChangesAsync();
			return eventData;
		}

		public async Task<Event> DeleteEventAsync(Event eventData)
		{
			eventData.IsActive = false;
			_context.Events.Update(eventData);
			await _context.SaveChangesAsync();
			return eventData;
		}

		public async Task<List<Subscriber>> GetActiveSubscribersAsync()
		{
			return await _context.Subscribers
				.Where(s => s.IsActive)
				.ToListAsync();
		}

		public void AddNotificationLog(NotificationLog log)
		{
			_context.NotificationLogs.Add(log);
		}

		public async Task SaveChangesAsync()
		{
			await _context.SaveChangesAsync();
		}
	}
}