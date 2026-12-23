using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Infrastructure.Data;

public partial class LimousineAppContext : IdentityDbContext
{
    public LimousineAppContext(DbContextOptions<LimousineAppContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerReview> CustomerReviews { get; set; }

    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<Limousine> Limousines { get; set; }

    public virtual DbSet<MaintenanceType> MaintenanceTypes { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<ServiceRate> ServiceRates { get; set; }

    public virtual DbSet<Servicing> Servicings { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<TransactionRecord> TransactionRecords { get; set; }

    public virtual DbSet<ViewVehicleAvailability> ViewVehicleAvailabilities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Configures the ASP.NET Core Identity tables

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.AccountId).HasName("PK__Account__349DA5A605A38BF6");

            entity.ToTable("Account");

            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Customer).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Account__Custome__35BCFE0A");
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("PK__Booking__73951AED2CA13CEB");

            entity.ToTable("Booking");

            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Customer).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Booking__Custome__3C69FB99");

            entity.HasOne(d => d.Driver).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Booking__DriverI__3D5E1FD2");

            entity.HasOne(d => d.Limousine).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.LimousineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Booking__Limousi__3B75D760");

            entity.HasOne(d => d.ServiceRate).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.ServiceRateId)
                .HasConstraintName("FK__Booking__Service__3E52440B");
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.ContractId).HasName("PK__Contract__C90D3469F487DDC2");

            entity.ToTable("Contract");

            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Customer).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Contract__Custom__38996AB5");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64D8856AD144");

            entity.ToTable("Customer");

            entity.Property(e => e.AddressLine1)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.AddressLine2)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OtherDetails)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ZipCode)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.State).WithMany(p => p.Customers)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK__Customer__StateI__300424B4");
        });

        modelBuilder.Entity<CustomerReview>(entity =>
        {
            entity.HasKey(e => e.CustomerReviewId).HasName("PK__Customer__CF42692F6D460AFA");

            entity.ToTable("CustomerReview");

            entity.Property(e => e.Comments)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ReviewDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Booking).WithMany(p => p.CustomerReviews)
                .HasForeignKey(d => d.BookingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CustomerR__Booki__49C3F6B7");

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerReviews)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CustomerR__Custo__48CFD27E");
        });

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasKey(e => e.DriverId).HasName("PK__Driver__F1B1CD04AFB516D9");

            entity.ToTable("Driver");

            entity.Property(e => e.AddressLine1)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.AddressLine2)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OtherDetails)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ZipCode)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.State).WithMany(p => p.Drivers)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK__Driver__StateId__32E0915F");
        });

        modelBuilder.Entity<Limousine>(entity =>
        {
            entity.HasKey(e => e.LimousineId).HasName("PK__Limousin__B61116B9ED5DABC7");

            entity.ToTable("Limousine");

            entity.Property(e => e.Amenities)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Color)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CurrentValue).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.DriverContact)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DriverName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsuranceDetails)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IsAvailable).HasDefaultValue(true);
            entity.Property(e => e.LicensePlate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaintenanceStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Make)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PurchasePrice).HasColumnType("decimal(12, 2)");
        });

        modelBuilder.Entity<MaintenanceType>(entity =>
        {
            entity.HasKey(e => e.MaintenanceTypeId).HasName("PK__Maintena__C1017E8B0A985CBB");

            entity.ToTable("MaintenanceType");

            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasKey(e => e.PaymentMethodId).HasName("PK__PaymentM__DC31C1D353C7227D");

            entity.ToTable("PaymentMethod");

            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ServiceRate>(entity =>
        {
            entity.HasKey(e => e.ServiceRateId).HasName("PK__ServiceR__B169778994D4BD83");

            entity.ToTable("ServiceRate");

            entity.Property(e => e.HourlyRate).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ServiceType)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Servicing>(entity =>
        {
            entity.HasKey(e => e.ServicingId).HasName("PK__Servicin__9EF4B67C8238ABCF");

            entity.ToTable("Servicing");

            entity.HasOne(d => d.Limousine).WithMany(p => p.Servicings)
                .HasForeignKey(d => d.LimousineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Servicing__Limou__412EB0B6");

            entity.HasOne(d => d.MaintenanceType).WithMany(p => p.Servicings)
                .HasForeignKey(d => d.MaintenanceTypeId)
                .HasConstraintName("FK__Servicing__Maint__4222D4EF");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("PK__State__C3BA3B3A6A46F7DA");

            entity.ToTable("State");

            entity.HasIndex(e => e.StateCode, "UQ__State__D515E98A4C017740").IsUnique();

            entity.Property(e => e.StateCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.StateName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TransactionRecord>(entity =>
        {
            entity.HasKey(e => e.TransactionRecordId).HasName("PK__Transact__12783BA6E8B6BFD6");

            entity.ToTable("TransactionRecord");

            entity.Property(e => e.Amount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OtherDetails)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Account).WithMany(p => p.TransactionRecords)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Transacti__Accou__44FF419A");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.TransactionRecords)
                .HasForeignKey(d => d.PaymentMethodId)
                .HasConstraintName("FK__Transacti__Payme__45F365D3");
        });

        modelBuilder.Entity<ViewVehicleAvailability>(entity =>
        {
            entity.HasKey(e => e.ViewVehicleAvailabilityId).HasName("PK__ViewVehi__41D1DC2381B0FD21");

            entity.ToTable("ViewVehicleAvailability");

            entity.HasOne(d => d.Booking).WithMany(p => p.ViewVehicleAvailabilities)
                .HasForeignKey(d => d.BookingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ViewVehic__Booki__4E88ABD4");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
