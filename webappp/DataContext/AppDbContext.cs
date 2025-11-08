using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using webappp.Models;

namespace webappp.DataContext;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppConfiguration> AppConfigurations { get; set; }
    public virtual DbSet<EmailContent> EmailContents { get; set; }

    public virtual DbSet<EmailLog> EmailLogs { get; set; }
    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=MUHAMMADUSMANSH;Database=StudentManagementSystem;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleSeq).HasName("PK__Role__4E92E4EA7D24F464");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.SmsUserId).HasName("PK__users__876C01FB040DEC20");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.InvalidAttempts).HasDefaultValue(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsBlocked).HasDefaultValue(false);
            entity.Property(e => e.IsChangePassword).HasDefaultValue(false);
            entity.Property(e => e.IsVerified).HasDefaultValue(false);
        });

        modelBuilder.Entity<AppConfiguration>(entity =>
        {
            entity.HasKey(e => e.ConfigurationId).HasName("PK__APP_Conf__D6FE76186C1FD614");

            entity.ToTable("APP_Configuration", "Email");

            entity.Property(e => e.ConfigurationId).HasColumnName("Configuration_ID");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasColumnName("is_Active");
            entity.Property(e => e.Key)
                .HasMaxLength(100)
                .HasColumnName("KEY");
            entity.Property(e => e.Value).HasMaxLength(200);
        });

        modelBuilder.Entity<EmailLog>(entity =>
        {
            entity.HasKey(e => e.EmailLogSeq).HasName("PK__Email_Lo__CA1FD766DF0A7001");

            entity.ToTable("Email_Log", "Email");

            entity.Property(e => e.EmailLogSeq).HasColumnName("Email_Log_Seq");
            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.EmailStatus)
                .HasMaxLength(2000)
                .HasColumnName("Email_Status");
            entity.Property(e => e.ErrorMessage)
                .HasMaxLength(2000)
                .HasColumnName("Error_Message");
            entity.Property(e => e.FromAddress)
                .HasMaxLength(500)
                .HasColumnName("From_Address");
            
            entity.Property(e => e.Subject).HasMaxLength(2000);
            entity.Property(e => e.ToAddress)
                .HasMaxLength(1000)
                .HasColumnName("To_Address");
        });
        modelBuilder.Entity<EmailContent>(entity =>
        {
            entity.HasKey(e => e.EmailContentSeq).HasName("PK__EmailCon__E765ACEC881FE00B");

            entity.ToTable("EmailContent", "Email");

            entity.Property(e => e.EmailContentSeq).HasColumnName("Email_Content_Seq");
            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.EmailBody).HasColumnName("Email_Body");
            entity.Property(e => e.EmailSubject)
                .HasMaxLength(500)
                .HasColumnName("Email_Subject");
            entity.Property(e => e.EmailType)
                .HasMaxLength(100)
                .HasColumnName("Email_Type");
            entity.Property(e => e.IsActive).HasColumnName("Is_Active");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
