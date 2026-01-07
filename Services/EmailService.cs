using BlazeTopix_API.Data;
using BlazeTopix_API.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;

namespace BlazeTopix_API.Services
{
	public class EmailService : IEmailService
	{
		private readonly IConfiguration _configuration;
		private readonly ILogger<EmailService> _logger;

		public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
		{
			_configuration = configuration;
			_logger = logger;
		}

		private async Task SendEmailAsync(string toEmail, string toName, string subject, string htmlBody)
		{
			try
			{
				var message = new MimeMessage();
				var senderName = _configuration["EmailSettings:SenderName"] ?? "BlazeTopix Foundation";
				var senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "noreply@blazetopixfoundation.org";

				message.From.Add(new MailboxAddress(senderName, senderEmail));
				message.To.Add(new MailboxAddress(toName, toEmail));
				message.Subject = subject;
				message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

				using var client = new SmtpClient();
				await client.ConnectAsync(
					_configuration["EmailSettings:SmtpServer"],
					int.Parse(_configuration["EmailSettings:SmtpPort"]),
					SecureSocketOptions.StartTls
				);

				await client.AuthenticateAsync(
					_configuration["EmailSettings:SmtpUsername"],
					_configuration["EmailSettings:SmtpPassword"]
				);

				await client.SendAsync(message);
				await client.DisconnectAsync(true);

				_logger.LogInformation($"Email sent successfully to {toEmail}");
			}
			catch (Exception ex)
			{
				_logger.LogError($"Failed to send email to {toEmail}: {ex.Message}");
				throw; // Re-throw so controller can handle logging
			}
		}


		public async Task SendEventNotificationAsync(Event eventData, List<Subscriber> subscribers)
		{
			foreach (var subscriber in subscribers)
			{
				var subject = $"Upcoming Event: {eventData.Title}";
				var unsubscribeLink =
					$"http://localhost:5173/unsubscribe?email={Uri.EscapeDataString(subscriber.Email)}";

				var htmlContent = $@"
             <!DOCTYPE html>
             <html>
             <head>
	         <style>
		            body {{ font-family: Arial, sans-serif; color: #333; }}
		             .container {{ max-width: 600px; margin: auto; padding: 20px; }}
		             .header {{
			         background: linear-gradient(135deg, #2563eb 0%, #16a34a 100%);
			         color: white;
			         padding: 30px;
			         text-align: center;
			         border-radius: 10px 10px 0 0;
		             }}
		            .content {{ background: #f0fdf4;
			         padding: 30px;
			         border-radius: 0 0 10px 10px;}}
		             .event-details {{
			         background: white;
			         padding: 20px;
			         border-left: 4px solid #22c55e;
			         margin: 20px 0;
		             }}
		             .footer {{ text-align: center; margin-top: 20px; font-size: 14px; color: #555; }}
		             .unsubscribe {{ margin-top: 20px; text-align: center; font-size: 12px; color: #777; }}
		             .unsubscribe a {{ color: #2563eb; text-decoration: none; }}
	         </style>
             </head>
             <body>
	             <div class='container'>
		         <div class='header'>
			         <h1>New Charity Drive Scheduled 🌱</h1>
		         </div>

		         <div class='content'>
			        <p>Dear {subscriber.Name},</p>
			        <p>We're excited to invite you to our upcoming charity drive:</p>

			     <div class='event-details'>
			     	<h2 style='color:#16a34a;'>{eventData.Title}</h2>
			    	<p><strong>Date:</strong> {eventData.Date:dddd, MMMM dd, yyyy at hh:mm tt}</p>
				    <p><strong>Location:</strong> {eventData.Location}</p>
				    <p>{eventData.Description}</p>
	        	</div>

			        <p>Thank you for supporting BlazeTopix Foundation 💚</p>

			     <div class='footer'>
				    <p><strong>BlazeTopix Foundation Team</strong></p>
				    <p style='font-size:12px;'>info@blazetopix.org | +27 12 345 6789</p>
			    </div>

			     <div class='unsubscribe'>
				    <p> No longer interested?
					<a href='{unsubscribeLink}'>Unsubscribe here</a>
				    </p>
			    </div>
		     </div>
	         </div>
             </body> 
             </html>";

				await SendEmailAsync(subscriber.Email, subscriber.Name, subject, htmlContent);
			}
		}

		public async Task SendWelcomeEmailAsync(Subscriber subscriber)
		{
			var subject = "Welcome to BlazeTopix Foundation 🌿";

			var htmlContent = $@"
    <!DOCTYPE html>
    <html>
    <head>
        <style>
            body {{ font-family: Arial, sans-serif; color: #333; }}
            .container {{ max-width: 600px; margin: auto; padding: 20px; }}
            .header {{
                background: linear-gradient(135deg, #2563eb 0%, #16a34a 100%);
                color: white;
                padding: 30px;
                text-align: center;
                border-radius: 10px 10px 0 0;
            }}
            .content {{
                background: #f0fdf4;
                padding: 30px;
                border-radius: 0 0 10px 10px;
            }}
            .welcome-box {{
                background: white;
                padding: 20px;
                border-radius: 10px;
                margin: 20px 0;
                text-align: center;
            }}
            .footer {{
                text-align: center;
                margin-top: 25px;
                font-size: 14px;
                color: #555;
            }}
            a {{ color: #2563eb; text-decoration: none; }}
        </style>
    </head>

    <body>
        <div class='container'>
            <div class='header'>
                <h1>Welcome to BlazeTopix Foundation</h1>
            </div>

            <div class='content'>
                <p>Dear {subscriber.Name},</p>

                <div class='welcome-box'>
                    <h2 style='color:#16a34a;'>Thank you for joining us 🌱</h2>
                    <p>You'll now receive updates about our charity drives and initiatives.</p>
                </div>

                <p>
                    Together, we can create meaningful impact within our community.
                    Every contribution, big or small, helps create positive change.
                </p>

                <p>Stay tuned for updates on our upcoming initiatives!</p>

                <p style='text-align:center;'>Best Regards,</p>
                <p style='text-align:center; font-weight:bold;'>BlazeTopix Foundation</p>

                <div class='footer'>
                    <p>
                        <a href='mailto:info@blazetopix.org'>info@blazetopix.org</a>
                        &nbsp;|&nbsp;
                        <a href='tel:+27123456789'>+27 12 345 6789</a>
                    </p>
                </div>
            </div>
        </div>
    </body>
    </html>";

			await SendEmailAsync(subscriber.Email, subscriber.Name, subject, htmlContent);
		}

		public async Task SendEventCancellationAsync(Event eventData, List<Subscriber> subscribers)
		{
			foreach (var subscriber in subscribers)
			{
				var subject = $"Event Cancelled: {eventData.Title}";
				var unsubscribeLink =
					$"http://localhost:5173/unsubscribe?email={Uri.EscapeDataString(subscriber.Email)}";

				var htmlContent = $@"
<!DOCTYPE html>
<html>
<head>
<style>
    body {{ font-family: Arial, sans-serif; color: #333; }}
    .container {{ max-width: 600px; margin: auto; padding: 20px; }}

    .header {{
        background: linear-gradient(135deg, #dc2626 0%, #f97316 100%);
        color: white;
        padding: 30px;
        text-align: center;
        border-radius: 10px 10px 0 0;
    }}

    .content {{
        background: #fff7ed;
        padding: 30px;
        border-radius: 0 0 10px 10px;
    }}

    .event-details {{
        background: white;
        padding: 20px;
        border-left: 4px solid #f97316;
        margin: 20px 0;
    }}

    .event-details h2 {{
        color: #dc2626;
    }}

    .footer {{
        text-align: center;
        margin-top: 20px;
        font-size: 14px;
        color: #555;
    }}

    .unsubscribe {{
        margin-top: 20px;
        text-align: center;
        font-size: 12px;
        color: #777;
    }}

    .unsubscribe a {{
        color: #dc2626;
        text-decoration: none;
    }}
</style>
</head>
<body>
<div class='container'>
    <div class='header'>
        <h1>Event Cancelled ❌</h1>
    </div>

    <div class='content'>
        <p>Dear {subscriber.Name},</p>

        <p>
            We regret to inform you that the following charity drive has been
            <strong>cancelled</strong>:
        </p>

        <div class='event-details'>
            <h2>{eventData.Title}</h2>
            <p><strong>Originally scheduled for:</strong> {eventData.Date:dddd, MMMM dd, yyyy at hh:mm tt}</p>
            <p><strong>Location:</strong> {eventData.Location}</p>
            <p>{eventData.Description}</p>
        </div>

        <p>
            We sincerely apologise for any inconvenience caused and appreciate your
            continued support.
        </p>

        <div class='footer'>
            <p><strong>BlazeTopix Foundation Team</strong></p>
            <p style='font-size:12px;'>info@blazetopix.org | +27 12 345 6789</p>
        </div>

        <div class='unsubscribe'>
            <p>
                No longer interested?
                <a href='{unsubscribeLink}'>Unsubscribe here</a>
            </p>
        </div>
    </div>
</div>
</body>
</html>";

				await SendEmailAsync(subscriber.Email, subscriber.Name, subject, htmlContent);
			}
		}

		public async Task SendUnsubscribeEmailAsync(Subscriber subscriber)
		{
			var subject = "You've been unsubscribed – BlazeTopix Foundation";

			var htmlContent = $@"
<!DOCTYPE html>
<html>
<head>
	<style>
		body {{ font-family: Arial, sans-serif; color: #333; }}
		.container {{ max-width: 600px; margin: auto; padding: 20px; }}
		.header {{
			background: linear-gradient(135deg, #2563eb 0%, #16a34a 100%);
			color: white;
			padding: 30px;
			text-align: center;
			border-radius: 10px 10px 0 0;
		}}
		.content {{
			background: #f0fdf4;
			padding: 30px;
			border-radius: 0 0 10px 10px;
		}}
		.message-box {{
			background: white;
			padding: 20px;
			border-radius: 10px;
			margin: 20px 0;
			text-align: center;
		}}
		.footer {{ text-align: center; margin-top: 20px; font-size: 14px; color: #555; }}
	</style>
</head>
<body>
	<div class='container'>
		<div class='header'>
			<h1>We're sad to see you go</h1>
		</div>

		<div class='content'>
			<p>Dear {subscriber.Name},</p>

			<div class='message-box'>
				<h2 style='color:#2563eb;'>You've been unsubscribed</h2>
				<p>You will no longer receive emails from BlazeTopix Foundation.</p>
			</div>

			<p>You're always welcome to rejoin our community.</p>

			 <div class='footer'>
                    <p>
                        <a href='mailto:info@blazetopix.org'>info@blazetopix.org</a>
                        &nbsp;|&nbsp;
                        <a href='tel:+27123456789'>+27 12 345 6789</a>
                    </p>
                </div>
		</div>
	</div>
</body>
</html>";

			await SendEmailAsync(subscriber.Email, subscriber.Name, subject, htmlContent);
		}
	}
}