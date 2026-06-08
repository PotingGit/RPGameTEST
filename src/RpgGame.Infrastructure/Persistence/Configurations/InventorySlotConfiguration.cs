using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RpgGame.Domain.Player;

namespace RpgGame.Infrastructure.Persistence.Configurations;

public class InventorySlotConfiguration : IEntityTypeConfiguration<InventorySlot>
{
    public void Configure(EntityTypeBuilder<InventorySlot> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.PlayerId).IsRequired();
        builder.Property(s => s.ItemId).IsRequired();
        builder.Property(s => s.EquippedSlot).HasConversion<string>();
    }
}
