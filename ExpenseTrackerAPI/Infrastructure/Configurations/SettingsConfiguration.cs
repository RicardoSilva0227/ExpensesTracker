using ExpenseTrackerAPI.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerAPI.Infrastructure.Configurations;

public class SettingsConfiguration : IEntityTypeConfiguration<Settings>
{
    public void Configure(EntityTypeBuilder<Settings> builder)
    {
        builder.ToTable("Settings", t => t.HasCheckConstraint("CK_Settings_Singleton", $"\"Id\" = {Settings.SingletonId}"));
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.DefaultCurrencyCode).HasMaxLength(3).IsFixedLength().IsRequired();
        builder.Property(s => s.DateFormat).HasMaxLength(30).IsRequired();
        builder.Property(s => s.Timezone).HasMaxLength(50).IsRequired();
        builder.Property(s => s.FtpServer).HasMaxLength(255);
        builder.Property(s => s.FtpUsername).HasMaxLength(255);
        builder.Property(s => s.SmtpServer).HasMaxLength(255);
        builder.Property(s => s.SmtpUsername).HasMaxLength(255);
        builder.Property(s => s.FolderAddress).HasMaxLength(300);
    }
}
