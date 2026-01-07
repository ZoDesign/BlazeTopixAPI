namespace BlazeTopix_API.ViewModels
{
	public class SubscriberVM
	{
		public string Name { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
	}

	public class UnsubscribeRequest
	{
		public string Email { get; set; }
	}

}
