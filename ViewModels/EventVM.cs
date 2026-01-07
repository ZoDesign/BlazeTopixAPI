namespace BlazeTopix_API.ViewModels
{
	public class EventVM
	{
		public string Title { get; set; } = string.Empty;
		public string? Description { get; set; }
		public DateTime Date { get; set; }
		public string? Location { get; set; }
	}

	public class EventResponseVM
	{
		public int Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string? Description { get; set; }
		public DateTime Date { get; set; }
		public string? Location { get; set; }
	}
}
