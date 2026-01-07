using BlazeTopix_API.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BlazeTopix_API.Data
{
	public class BlazeTopixDbContext : DbContext
	{
		public BlazeTopixDbContext(DbContextOptions<BlazeTopixDbContext> options)
			: base(options)
		{
		}

		public DbSet<Event> Events { get; set; }
		public DbSet<Subscriber> Subscribers { get; set; }
		public DbSet<NotificationLog> NotificationLogs { get; set; }



		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// --- Configure NotificationLog relationships ---
			modelBuilder.Entity<NotificationLog>()
				.HasOne(nl => nl.Event)
				.WithMany(e => e.NotificationLogs)
				.HasForeignKey(nl => nl.EventId) // Soft delete: do not cascade, keep logs
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<NotificationLog>()
				.HasOne(nl => nl.Subscriber)
				.WithMany(s => s.NotificationLogs)
				.HasForeignKey(nl => nl.SubscriberId) // Optional: can also use Restrict if you implement soft delete on subscribers
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Event>().HasData(
		   new Event
		   {
			   Id = 1,
			   Title = "Food Drive",
			   Description = "Community food drive to support local families in need. We will be collecting non-perishable food items.",
			   Date = new DateTime(2025, 10, 20, 9, 0, 0),
			   Location = "Community Center, Pretoria",
			   CreatedAt = new DateTime(2025, 09, 1, 10, 0, 0),
			   CreatedBy = "Admin",
			   IsActive = true
		   },
		   new Event
		   {
			   Id = 2,
			   Title = "Clothing Donation",
			   Description = "Winter clothing drive to provide warm clothes for the homeless. All sizes welcome.",
			   Date = new DateTime(2025, 12, 5, 10, 0, 0),
			   Location = "City Hall, Pretoria",
			   CreatedAt = new DateTime(2025, 11, 5, 9, 30, 0),
			   CreatedBy = "Admin",
			   IsActive = true
		   },
		   new Event
		   {
			   Id = 3,
			   Title = "Charity Begins With You",
			   Description = "Holiday clothing and food collection for underprivileged people. Help bring joy this season!",
			   Date = new DateTime(2025, 12, 6, 9, 0, 0),
			   Location = "Nelson Mandela Dr & Edmund Street, Pretoria",
			   CreatedAt = new DateTime(2025, 11, 10, 14, 0, 0),
			   CreatedBy = "Admin",
			   IsActive = true
		   },
		   new Event
		   {
			   Id = 4,
			   Title = "Charity Begins With You",
			   Description = "Christmas food drive to feed families during the holidays. Donate non-perishable items, canned goods and clothing. Your generosity makes a difference",
			   Date = new DateTime(2023, 12, 15, 9, 0, 0),
			   Location = "Nelson Mandela Dr & Edmund Street, Pretoria",
			   CreatedAt = new DateTime(2023, 10, 10, 14, 0, 0),
			   CreatedBy = "Admin",
			   IsActive = true
		   },
		   new Event
		   {
			   Id = 5,
			   Title = "Winter Warmth",
			   Description = "Winter clothing and food drive to provide warm clothes and food for the homeless. Clothing donations of all sizes are welcome.",
			   Date = new DateTime(2024, 7, 15, 9, 0, 0),
			   Location = "Nelson Mandela Dr & Edmund Street, Pretoria",
			   CreatedAt = new DateTime(2024, 4, 10, 13, 0, 0),
			   CreatedBy = "Admin",
			   IsActive = true
		   },
		   new Event
		   {
			   Id = 6,
			   Title = "Back-to-School Supply Drive",
			   Description = "Help students start the school year prepared. Donate notebooks, pens, backpacks, and school supplies for underprivileged children in our community.",
			   Date = new DateTime(2026, 1, 22, 9, 0, 0),
			   Location = "City Hall, Pretoria",
			   CreatedAt = new DateTime(2025, 11, 10, 14, 0, 0),
			   CreatedBy = "Admin",
			   IsActive = true
		   },
		   new Event
		   {
			   Id = 7,
			   Title = "Community Health and Hygiene Drive",
			   Description = "Provide essential hygiene products to those in need. Donate toiletries, sanitary products and personal care items for local shelters.",
			   Date = new DateTime(2026, 3, 15, 9, 0, 0),
			   Location = "City Hall, Pretoria",
			   CreatedAt = new DateTime(2026, 12, 3, 14, 0, 0),
			   CreatedBy = "Admin",
			   IsActive = true
		   },
		   new Event
		   {
			   Id = 8,
			   Title = "Winter Warmth",
			   Description = "Winter clothing and food drive to provide warm clothes and food for the homeless. All sizes are welcome. Help us reach our goal of supporting 100 families this winter.",
			   Date = new DateTime(2026, 6, 21, 9, 0, 0),
			   Location = "Nelson Mandela Dr & Edmund Street, Pretoria",
			   CreatedAt = new DateTime(2026, 12, 3, 14, 0, 0),
			   CreatedBy = "Admin",
			   IsActive = true
		   },
		   new Event
		   {
			   Id = 9,
			   Title = "Charity Begins With You",
			   Description = "Christmas clothing drive for people in need. Donate winter clothes and blankets. All sizes welcome. Help spread warmth and holiday cheer to those who need it most.",
			   Date = new DateTime(2026, 12, 15, 9, 0, 0),
			   Location = "BlazeTopix Foundation Office",
			   CreatedAt = new DateTime(2026, 12, 4, 14, 0, 0),
			   CreatedBy = "Admin",
			   IsActive = true
		   }

	   );

		modelBuilder.Entity<Subscriber>()
				.HasIndex(s => s.Email)
				.IsUnique();

			modelBuilder.Entity<Subscriber>()
			   .Property(s => s.Email)
			   .HasMaxLength(255)
			   .IsRequired();
		}
	}
}
