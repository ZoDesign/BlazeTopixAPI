using System.ComponentModel.DataAnnotations;

namespace BlazeTopix_API.Models
{
	public class Subscriber
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;

		[Required]
		[MaxLength (255)]
		[EmailAddress]
		public string Email { get; set; } = string.Empty;
		public bool IsActive { get; set; } = true;
		public DateTime SubscribedDate { get; set; } = DateTime.Now;
		public DateTime? LastNotificationSent { get; set; }
        public DateTime? UnsubscribedDate { get; set; }

		// Navigation property
		public ICollection<NotificationLog> NotificationLogs { get; set; } = new List<NotificationLog>();
    }
}
