using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RpgGame.Domain.Player;

namespace RpgGame.Infrastructure.Persistence.Configurations;

public class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
        builder.Property(p => p.JobName).HasMaxLength(50);

        builder.OwnsOne(p => p.Stats, s =>
        {
            s.Property(x => x.MaxHp).HasColumnName("MaxHp");
            s.Property(x => x.Hp).HasColumnName("Hp");
            s.Property(x => x.PhysicalAtk).HasColumnName("PhysicalAtk");
            s.Property(x => x.PhysicalDef).HasColumnName("PhysicalDef");
            s.Property(x => x.MagicAtk).HasColumnName("MagicAtk");
            s.Property(x => x.MagicDef).HasColumnName("MagicDef");
            s.Property(x => x.AttackRange).HasColumnName("AttackRange");
        });

        builder.HasMany<InventorySlot>()
            .WithOne()
            .HasForeignKey(s => s.PlayerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
