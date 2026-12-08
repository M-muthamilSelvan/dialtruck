
using DialTruck.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Data;

public sealed class DialTruckDbContext
    : IdentityDbContext<ApplicationUser>
{
    public DialTruckDbContext(
        DbContextOptions<DialTruckDbContext> options)
        : base(options)
    {
    }

    public DbSet<ServiceCategory> ServiceCategories =>
        Set<ServiceCategory>();

         public DbSet<LeadContact> LeadContacts => Set<LeadContact>();
    public DbSet<LeadProject> LeadProjects => Set<LeadProject>();
    public DbSet<LeadActivity> LeadActivities => Set<LeadActivity>();

    public DbSet<ServiceBooking> ServiceBookings =>
        Set<ServiceBooking>();

    public DbSet<PaymentTransaction> PaymentTransactions =>
        Set<PaymentTransaction>();

    public DbSet<Lead> Leads => Set<Lead>();

    public DbSet<Proposal> Proposals => Set<Proposal>();

public DbSet<ProposalTemplate> ProposalTemplates =>
    Set<ProposalTemplate>();

public DbSet<ProposalApproval> ProposalApprovals =>
    Set<ProposalApproval>();

    public DbSet<ProposalDocument> ProposalDocuments =>
    Set<ProposalDocument>();

public DbSet<ProposalSendLog> ProposalSendLogs =>
    Set<ProposalSendLog>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        // Preserve ASP.NET Core Identity mappings.
        base.OnModelCreating(modelBuilder);

        // Service categories
        modelBuilder.Entity<ServiceCategory>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(600)
                .IsRequired();

            entity.Property(x => x.Slug)
                .HasMaxLength(140)
                .IsRequired();

            entity.HasIndex(x => x.Slug)
                .IsUnique();
        });


                modelBuilder.Entity<LeadContact>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.RoleTitle).HasMaxLength(120);
            entity.Property(x => x.PhoneNumber).HasMaxLength(40);
            entity.Property(x => x.Email).HasMaxLength(180);
            entity.Property(x => x.SourceUrl).HasMaxLength(300);
            entity.Property(x => x.VerificationStatus).HasMaxLength(30).IsRequired();
            entity.HasIndex(x => x.LeadId);
            entity.HasIndex(x => new { x.LeadId, x.IsPrimary });
            entity.HasOne(x => x.Lead).WithMany().HasForeignKey(x => x.LeadId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LeadProject>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProjectName).HasMaxLength(180).IsRequired();
            entity.Property(x => x.ProjectType).HasMaxLength(80).IsRequired();
            entity.Property(x => x.ProjectStatus).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Address).HasMaxLength(250);
            entity.Property(x => x.Area).HasMaxLength(120);
            entity.Property(x => x.City).HasMaxLength(120).IsRequired();
            entity.Property(x => x.SourceUrl).HasMaxLength(300);
            entity.Property(x => x.Source).HasMaxLength(60).IsRequired();
            entity.Property(x => x.Notes).HasMaxLength(1500);
            entity.HasIndex(x => x.LeadId);
            entity.HasOne(x => x.Lead).WithMany().HasForeignKey(x => x.LeadId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProposalDocument>(entity =>
{
    entity.HasKey(x => x.Id);

    entity.Property(x => x.FileName)
        .HasMaxLength(180)
        .IsRequired();

    entity.Property(x => x.StoragePath)
        .HasMaxLength(500)
        .IsRequired();

    entity.Property(x => x.ContentType)
        .HasMaxLength(100)
        .IsRequired();

    entity.HasOne(x => x.Proposal)
        .WithMany()
        .HasForeignKey(x => x.ProposalId)
        .OnDelete(DeleteBehavior.Cascade);

    entity.HasIndex(x => new { x.ProposalId, x.Version })
        .IsUnique();
});

        modelBuilder.Entity<LeadActivity>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ActivityType).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Subject).HasMaxLength(180).IsRequired();
            entity.Property(x => x.Details).HasMaxLength(3000);
            entity.Property(x => x.ContactName).HasMaxLength(180);
            entity.Property(x => x.ActorUserId).HasMaxLength(180);
            entity.HasIndex(x => new { x.LeadId, x.CreatedAt });
            entity.HasOne(x => x.Lead).WithMany().HasForeignKey(x => x.LeadId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Proposal management
modelBuilder.Entity<Proposal>(entity =>
{
    entity.HasKey(x => x.Id);

    entity.Property(x => x.ProposalNumber)
        .HasMaxLength(50)
        .IsRequired();

    entity.HasIndex(x => x.ProposalNumber)
        .IsUnique();

    entity.Property(x => x.Title)
        .HasMaxLength(180)
        .IsRequired();

    entity.Property(x => x.Subject)
        .HasMaxLength(200)
        .IsRequired();

    entity.Property(x => x.Content)
        .IsRequired();

    entity.Property(x => x.Amount)
        .HasPrecision(18, 2);

    entity.Property(x => x.Status)
        .HasMaxLength(30)
        .IsRequired();

    entity.Property(x => x.RecipientEmail)
        .HasMaxLength(180);

    entity.HasOne(x => x.Lead)
        .WithMany()
        .HasForeignKey(x => x.LeadId)
        .OnDelete(DeleteBehavior.Restrict);

    entity.HasOne(x => x.Project)
        .WithMany()
        .HasForeignKey(x => x.ProjectId)
        .OnDelete(DeleteBehavior.Restrict);

    entity.HasIndex(x => x.LeadId);
    entity.HasIndex(x => x.ProjectId);
    entity.HasIndex(x => x.Status);
});

modelBuilder.Entity<ProposalTemplate>(entity =>
{
    entity.HasKey(x => x.Id);

    entity.Property(x => x.TemplateName)
        .HasMaxLength(150)
        .IsRequired();

    entity.Property(x => x.Subject)
        .HasMaxLength(200)
        .IsRequired();

    entity.Property(x => x.Content)
        .IsRequired();
});

modelBuilder.Entity<ProposalApproval>(entity =>
{
    entity.HasKey(x => x.Id);

    entity.Property(x => x.ApprovalStatus)
        .HasMaxLength(30)
        .IsRequired();

    entity.HasOne(x => x.Proposal)
        .WithMany()
        .HasForeignKey(x => x.ProposalId)
        .OnDelete(DeleteBehavior.Cascade);

    entity.HasIndex(x => x.ProposalId);
});

modelBuilder.Entity<ProposalSendLog>(entity =>
{
    entity.HasKey(x => x.Id);

    entity.Property(x => x.Recipient)
        .HasMaxLength(180)
        .IsRequired();

    entity.Property(x => x.Channel)
        .HasMaxLength(30)
        .IsRequired();

    entity.Property(x => x.SendStatus)
        .HasMaxLength(30)
        .IsRequired();

    entity.HasOne(x => x.Proposal)
        .WithMany()
        .HasForeignKey(x => x.ProposalId)
        .OnDelete(DeleteBehavior.Cascade);

    entity.HasIndex(x => x.ProposalId);
});


        // Application users
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FullName)
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(x => x.PhoneNumber);
        });

        // Service bookings
        modelBuilder.Entity<ServiceBooking>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.CustomerId)
                .IsRequired();

            entity.Property(x => x.ServiceName)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(x => x.PropertyType)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.Address)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.Area)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.PostalCode)
                .HasMaxLength(10);

            entity.Property(x => x.Description)
                .HasMaxLength(2000);

            entity.Property(x => x.Status)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.QuotedAmount)
                .HasPrecision(18, 2);

            entity.HasIndex(x => x.CustomerId);
        });

        // Razorpay payment transactions
        modelBuilder.Entity<PaymentTransaction>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.CustomerId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.RazorpayOrderId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.RazorpayPaymentId)
                .HasMaxLength(100);

            entity.Property(x => x.Status)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.Currency)
                .HasMaxLength(3)
                .IsRequired();

            entity.HasIndex(x => x.RazorpayOrderId)
                .IsUnique();

            entity.HasIndex(x => x.RazorpayPaymentId)
                .IsUnique()
                .HasFilter("\"RazorpayPaymentId\" IS NOT NULL");

            entity.HasIndex(x => x.BookingId);

            entity.HasOne<ServiceBooking>()
                .WithMany()
                .HasForeignKey(x => x.BookingId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
