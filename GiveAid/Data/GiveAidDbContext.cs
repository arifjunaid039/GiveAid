using GiveAid.Models;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Data;

public class GiveAidDbContext(DbContextOptions<GiveAidDbContext> options) : DbContext(options)
{
    public DbSet<Supporter> Supporters => Set<Supporter>();
    public DbSet<DonationPledge> DonationPledges => Set<DonationPledge>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<FriendInvitation> FriendInvitations => Set<FriendInvitation>();
    public DbSet<ProgrammeInterest> ProgrammeInterests => Set<ProgrammeInterest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supporter>(entity =>
        {
            entity.HasIndex(supporter => supporter.Email).IsUnique();
            entity.Property(supporter => supporter.FirstName).HasMaxLength(80);
            entity.Property(supporter => supporter.LastName).HasMaxLength(80);
            entity.Property(supporter => supporter.Email).HasMaxLength(254);
            entity.Property(supporter => supporter.Phone).HasMaxLength(30);
            entity.Property(supporter => supporter.Profession).HasMaxLength(120);
            entity.Property(supporter => supporter.Organization).HasMaxLength(120);
            entity.Property(supporter => supporter.Interest).HasMaxLength(80);
        });

        modelBuilder.Entity<DonationPledge>(entity =>
        {
            entity.Property(pledge => pledge.DonorName).HasMaxLength(100);
            entity.Property(pledge => pledge.Email).HasMaxLength(254);
            entity.Property(pledge => pledge.Cause).HasMaxLength(80);
            entity.Property(pledge => pledge.Amount).HasPrecision(10, 2);
            entity.Property(pledge => pledge.Frequency).HasMaxLength(20);
            entity.Property(pledge => pledge.PaymentStatus).HasMaxLength(30);
            entity.Property(pledge => pledge.TransactionReference).HasMaxLength(36);
            entity.Property(pledge => pledge.CardBrand).HasMaxLength(20);
            entity.Property(pledge => pledge.CardType).HasMaxLength(20);
            entity.Property(pledge => pledge.CardLastFour).HasMaxLength(4);
            entity.HasIndex(pledge => pledge.TransactionReference).IsUnique();
        });

        modelBuilder.Entity<ContactMessage>(entity =>
        {
            entity.Property(message => message.Name).HasMaxLength(120);
            entity.Property(message => message.Email).HasMaxLength(254);
            entity.Property(message => message.Phone).HasMaxLength(30);
            entity.Property(message => message.Topic).HasMaxLength(80);
            entity.Property(message => message.Message).HasMaxLength(3000);
        });

        modelBuilder.Entity<FriendInvitation>(entity =>
        {
            entity.Property(invitation => invitation.InviterName).HasMaxLength(160);
            entity.Property(invitation => invitation.InviterEmail).HasMaxLength(254);
            entity.Property(invitation => invitation.RecipientEmail).HasMaxLength(254);
            entity.Property(invitation => invitation.DeliveryStatus).HasMaxLength(30);
        });

        modelBuilder.Entity<ProgrammeInterest>(entity =>
        {
            entity.Property(interest => interest.FullName).HasMaxLength(120);
            entity.Property(interest => interest.Email).HasMaxLength(254);
            entity.Property(interest => interest.Phone).HasMaxLength(30);
            entity.Property(interest => interest.Programme).HasMaxLength(120);
            entity.Property(interest => interest.Availability).HasMaxLength(100);
            entity.Property(interest => interest.Message).HasMaxLength(1000);
        });
    }
}
