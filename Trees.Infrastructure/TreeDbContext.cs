using Microsoft.EntityFrameworkCore;
using Trees.Domain.Entities;

namespace Trees.Infrastructure
{
    public class TreeDbContext: DbContext
    {
        public TreeDbContext(DbContextOptions<TreeDbContext> options) : base(options) { }

        public DbSet<Tree> Trees { get; set; }
        public DbSet<Node> Nodes { get; set; }
        public DbSet<JournalItem> Journals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tree>().ToTable("Tree");
            modelBuilder.Entity<Node>().ToTable("Node");
            modelBuilder.Entity<JournalItem>().ToTable("Journal");

            modelBuilder.Entity<Tree>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.HasIndex(e => e.Name).IsUnique();

                entity.HasMany(e => e.Nodes)
                      .WithOne(e => e.Tree)
                      .HasForeignKey(e => e.TreeId);

                entity.HasIndex(e => e.Name);
            });

            modelBuilder.Entity<Node>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);

                entity.HasOne(e => e.Tree)
                      .WithMany(e => e.Nodes)
                      .HasForeignKey(e => e.TreeId);

                entity.HasOne(e => e.Parent)
                      .WithMany(e => e.Children)
                      .HasForeignKey(e => e.ParentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.TreeId, e.ParentId, e.Name }).IsUnique();
            });

            modelBuilder.Entity<JournalItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.Property(e => e.CreatedAt).IsRequired();

                entity.HasIndex(e => e.CreatedAt);
            });
        }
    }
}
