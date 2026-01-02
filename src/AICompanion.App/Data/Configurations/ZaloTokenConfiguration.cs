using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

public class ZaloTokenConfiguration : IEntityTypeConfiguration<ZaloToken>
{
    public void Configure(EntityTypeBuilder<ZaloToken> builder)
    {
        builder.ToTable("zalo_tokens");

        builder.HasKey(z => z.Id);

        // Tokens are stored encrypted, allow for longer encrypted strings
        builder.Property(z => z.AccessToken)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(z => z.RefreshToken)
            .HasMaxLength(2000)
            .IsRequired();

        builder.HasIndex(z => z.ExpiresAt);
    }
}
