using Microsoft.EntityFrameworkCore;
using ShadowCat.Core.Entities;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ShadowCat.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<PreKeyBundle> PreKeyBundles { get; set; }
        public DbSet<OneTimePreKey> OneTimePreKeys { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureUser(modelBuilder);
            ConfigurePreKeyBundle(modelBuilder);
            ConfigureOneTimePreKey(modelBuilder);
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                // Index unique sur Username
                entity.HasIndex(u => u.Username)
                    .IsUnique();

                // Index unique sur PhoneNumber
                entity.HasIndex(u => u.PhoneNumber)
                    .IsUnique();

                // Index sur LastSeen pour les requêtes de présence
                entity.HasIndex(u => u.LastSeen);

                // Propriétés
                entity.Property(u => u.Username)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(u => u.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(u => u.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(u => u.IsActive)
                    .IsRequired();

                entity.Property(u => u.IsOnline)
                    .IsRequired();

                entity.Property(u => u.IsPhoneVerified)
                    .IsRequired();

                // Propriétés
                entity.Property(p => p.IdentityKeyPublic)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(p => p.SignedPreKeyPublic)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(p => p.SignedPreKeySignature)
                    .IsRequired()
                    .HasMaxLength(500);


                // Relation One-to-Many avec PreKeyBundles
                // 1 User peut avoir plusieurs PreKeyBundles
                entity.HasMany(u => u.PreKeyBundles)
                    .WithOne(p => p.User)
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigurePreKeyBundle(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PreKeyBundle>(entity =>
            {
                entity.HasKey(p => p.Id);

                // Index sur UserId pour récupérer les bundles d'un user
                entity.HasIndex(p => p.UserId);

                // Index composite pour trouver les bundles actifs et non expirés
                entity.HasIndex(p => new { p.UserId, p.IsActive, p.ExpiresAt });

                // Index sur ExpiresAt pour le nettoyage périodique
                entity.HasIndex(p => p.ExpiresAt);

                

                entity.Property(p => p.IsActive)
                    .IsRequired();

                // Relation One-to-Many avec OneTimePreKeys
                // 1 PreKeyBundle peut avoir plusieurs OneTimePreKeys
                entity.HasMany(p => p.OneTimePreKeys)
                    .WithOne(o => o.PreKeyBundle)
                    .HasForeignKey(o => o.PreKeyBundleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureOneTimePreKey(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OneTimePreKey>(entity =>
            {
                entity.HasKey(o => o.Id);

                // Index sur PreKeyBundleId
                entity.HasIndex(o => o.PreKeyBundleId);

                // Index composite pour trouver les clés non utilisées
                entity.HasIndex(o => new { o.PreKeyBundleId, o.IsUsed });

              
                // Propriétés
                entity.Property(o => o.PublicKey)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(o => o.IsUsed)
                    .IsRequired();
            });
        }

        // Override SaveChanges pour mettre à jour automatiquement les timestamps
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            var now = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                if (entry.Entity is User user)
                {
                    if (entry.State == EntityState.Added)
                    {
                        user.CreatedAt = now;
                        user.LastSeen = now;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        user.LastSeen = now;
                    }
                }
                else if (entry.Entity is PreKeyBundle bundle && entry.State == EntityState.Added)
                {
                    bundle.CreatedAt = now;
                }
                else if (entry.Entity is OneTimePreKey key)
                {
                    if (entry.State == EntityState.Added)
                    {
                        key.CreatedAt = now;
                    }
                    else if (entry.State == EntityState.Modified && key.IsUsed && !key.UsedAt.HasValue)
                    {
                        key.UsedAt = now;
                    }
                }
            }
        }
    }
}