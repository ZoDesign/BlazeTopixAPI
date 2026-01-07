namespace BlazeTopix_API.Models
{
	public class NotificationLog
	{
		public int Id { get; set; }
		public int? EventId { get; set; }
		public int SubscriberId { get; set; }
		public DateTime SentAt { get; set; } = DateTime.Now;
		public string Status { get; set; } = "Pending"; // 'Sent', 'Failed', 'Pending'
		public string? ErrorMessage { get; set; }

		// Navigation properties
		public Event? Event { get; set; }
		public Subscriber Subscriber { get; set; } = null!;

	}
}
