namespace BlazeTopix_API.Models
{
	public class Event
	{
		public int Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string? Description { get; set; }
		public DateTime Date { get; set; }
		public string? Location { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.Now;
		public string? CreatedBy { get; set; }
		public bool IsActive { get; set; } = true;


	
		public ICollection<NotificationLog> NotificationLogs { get; set; } = new List<NotificationLog>();
	  
    }
}
