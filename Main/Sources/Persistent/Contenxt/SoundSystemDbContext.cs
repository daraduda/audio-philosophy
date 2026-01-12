using Microsoft.EntityFrameworkCore;
using Model;
using Model.Translation;

namespace Persistent.Contenxt
{
	public class SoundSystemDbContext: DbContext
	{
		public SoundSystemDbContext(DbContextOptions<SoundSystemDbContext> options) : base(options)
		{
        }


		public DbSet<Items> Items { get; set; }

		public DbSet<Category> Category { get; set; }

		public DbSet<Features> Features { get; set; }

        public DbSet<Photos> Photos { get; set; }

		public DbSet<Videos> Videos { get; set; }

		public DbSet<Files> Files { get; set; }

		public DbSet<Series> Series { get; set; }

		public DbSet<Version> Version { get; set; }

		public DbSet<Users>Users { get; set; }

        //public DbSet<Roles> Roles { get; set; }

	    public DbSet<HtmlContents> HtmlContents { get; set; }

	    public DbSet<Navigations> Navigations { get; set; }

        public DbSet<HtmlContentsTranslations> HtmlContentsTranslation { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Items>()
                .HasMany<Photos>(p => p.Photos)
                .WithMany(i => i.Items)
                .UsingEntity(j => j.ToTable("itemsphotos"));

		    modelBuilder.Entity<Items>()
		        .HasMany<Features>(f => f.Features)
		        .WithMany(i => i.Items)
		        .UsingEntity(j => j.ToTable("itemsfeatures"));

            /*HtmlContents*/
            modelBuilder.Entity<HtmlContentsTranslations>()
		        .HasOne(t => t.HtmlContents)
		        .WithMany(t => t.Translations)
		        .HasForeignKey("htmlcontents_id");

		    modelBuilder.Entity<HtmlContents>()
		        .HasMany(n => n.Translations)
		        .WithOne(t => t.HtmlContents)
		        .HasForeignKey("htmlcontents_id");

            /*Category*/
            modelBuilder.Entity<CategoryTranslations>()
                .HasOne(t => t.Category)
                .WithMany(t => t.Translations)
                .HasForeignKey("categoryid");

            modelBuilder.Entity<Category>()
                .HasMany(n => n.Translations)
                .WithOne(t => t.Category)
                .HasForeignKey("categoryid")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}