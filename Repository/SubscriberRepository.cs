using BlazeTopix_API.Data;
using BlazeTopix_API.Models;
using BlazeTopix_API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BlazeTopix_API.Repositories
{
	public class SubscriberRepository : ISubscriberRepository
	{
		private readonly BlazeTopixDbContext _context;

		public SubscriberRepository(BlazeTopixDbContext context)
		{
			_context = context;
		}

		public async Task<Subscriber?> GetSubscriberByEmailAsync(string email)
		{
			return await _context.Subscribers
				.FirstOrDefaultAsync(s => s.Email == email);
		}

		public async Task<IEnumerable<Subscriber>> GetActiveSubscribersAsync()
		{
			return await _context.Subscribers
				.Where(s => s.IsActive)
				.OrderByDescending(s => s.SubscribedDate)
				.ToListAsync();
		}

		public async Task<Subscriber> AddSubscriberAsync(Subscriber subscriber)
		{
			_context.Subscribers.Add(subscriber);
			await _context.SaveChangesAsync();
			return subscriber;
		}

		public async Task<Subscriber> UpdateSubscriberAsync(Subscriber subscriber)
		{
			_context.Subscribers.Update(subscriber);
			await _context.SaveChangesAsync();
			return subscriber;
		}

		public async Task SaveChangesAsync()
		{
			await _context.SaveChangesAsync();
		}
	}
}