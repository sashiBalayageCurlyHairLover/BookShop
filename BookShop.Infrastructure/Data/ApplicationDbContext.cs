using BookShop.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using static BookShop.Infrastructure.Data.DataConstants;

namespace BookShop.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        public DbSet<Pen> Pens { get; set; }

        public DbSet<Paper> Papers { get; set; }

        public DbSet<BookBuyer> BookBuyers { get; set; }

        public DbSet<PenBuyer> PenBuyers { get; set; }

        public DbSet<PaperBuyer> PaperBuyers { get; set; }

        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<BookBuyer>()
                .HasKey(b => new { b.BuyerId, b.BookId });

            builder.Entity<PenBuyer>()
                .HasKey(p => new { p.BuyerId, p.PenId });

            builder.Entity<PaperBuyer>()
                .HasKey(p => new { p.BuyerId, p.PaperId });

            builder.Entity<BookBuyer>()
                .HasOne(b => b.Buyer)
                .WithMany()
                .HasForeignKey(b => b.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PenBuyer>()
                .HasOne(b => b.Pen)
                .WithMany()
                .HasForeignKey(b => b.PenId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PaperBuyer>()
                .HasOne(b => b.Paper)
                .WithMany()
                .HasForeignKey(b => b.PaperId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ContactMessage>()
                .HasOne(cm => cm.Sender)
                .WithMany()
                .HasForeignKey(cm => cm.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            SeedData(builder);

			base.OnModelCreating(builder);
        }

        private void SeedData(ModelBuilder builder)
        {
            var adminRole = new IdentityRole
            {
                Id = "admin-role-id",
                Name = AdminRole,
                NormalizedName = AdminRole.ToUpper()
            };

            var userRole = new IdentityRole
            {
                Id = "user-role-id",
                Name = "User",
                NormalizedName = "USER"
            };

            builder.Entity<IdentityRole>().HasData(adminRole, userRole);

            var hasher = new PasswordHasher<IdentityUser>();

            var adminUser = new IdentityUser
            {
                Id = "admin-user-id",
                UserName = "admin@bookshop.com",
                NormalizedUserName = "ADMIN@BOOKSHOP.COM",
                Email = "admin@bookshop.com",
                NormalizedEmail = "ADMIN@BOOKSHOP.COM",
                EmailConfirmed = true
            };
            adminUser.PasswordHash = hasher.HashPassword(adminUser, "admin123");

            var guestUser = new IdentityUser
            {
                Id = "guest-user-id",
                UserName = "guest@bookshop.com",
                NormalizedUserName = "GUEST@BOOKSHOP.COM",
                Email = "guest@bookshop.com",
                NormalizedEmail = "GUEST@BOOKSHOP.COM",
                EmailConfirmed = true
            };
            guestUser.PasswordHash = hasher.HashPassword(guestUser, "guest123");

            builder.Entity<IdentityUser>().HasData(adminUser, guestUser);

            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string> { RoleId = "admin-role-id", UserId = "admin-user-id" },
                new IdentityUserRole<string> { RoleId = "user-role-id", UserId = "guest-user-id" }
            );

            builder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "The Great Gatsby", Description = "A classic novel set in the Roaring Twenties.", AuthorId = "admin-user-id", PublishDate = new DateTime(1925, 4, 10) },
                new Book { Id = 2, Title = "1984", Description = "A dystopian social science fiction novel by George Orwell.", AuthorId = "admin-user-id", PublishDate = new DateTime(1949, 6, 8) },
                new Book { Id = 3, Title = "To Kill a Mockingbird", Description = "A novel by Harper Lee published in 1960.", AuthorId = "guest-user-id", PublishDate = new DateTime(1960, 7, 11) },
                new Book { Id = 4, Title = "The Catcher in the Rye", Description = "A novel by J. D. Salinger, partially published in serial form in 1945–1946.", AuthorId = "guest-user-id", PublishDate = new DateTime(1951, 7, 16) }
            );

            builder.Entity<Pen>().HasData(
                new Pen { Id = 1, PenColor = "Blue", Manufacturer = "Parker Pen Company", InkCapacity = 50.5, OwnerId = "admin-user-id" },
                new Pen { Id = 2, PenColor = "Black", Manufacturer = "Montblanc", InkCapacity = 60.0, OwnerId = "guest-user-id" }
            );

            builder.Entity<Paper>().HasData(
                new Paper { Id = 1, Color = "White", Size = "A4", Manufacturer = "Double A", OwnerId = "admin-user-id" },
                new Paper { Id = 2, Color = "Cream", Size = "A5", Manufacturer = "Moleskine", OwnerId = "guest-user-id" }
            );
        }
    }
}
