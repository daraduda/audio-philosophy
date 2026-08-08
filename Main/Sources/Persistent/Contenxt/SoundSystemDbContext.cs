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

		public DbSet<Model.Version> Version { get; set; }

		public DbSet<Users>Users { get; set; }

        //public DbSet<Roles> Roles { get; set; }

	    public DbSet<HtmlContents> HtmlContents { get; set; }

	    public DbSet<Navigations> Navigations { get; set; }

        public DbSet<HtmlContentsTranslations> HtmlContentsTranslation { get; set; }

        public DbSet<HomeServiceButtons> HomeServiceButtons { get; set; }

        public DbSet<SocialBars> SocialBars { get; set; }

        public DbSet<SocialButtons> SocialButtons { get; set; }

        public DbSet<Language> Language { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Explicit table name mappings (EF Core does not pluralize by default)
            modelBuilder.Entity<Category>().ToTable("categories");
            modelBuilder.Entity<HtmlContentsTranslations>().ToTable("htmlcontentstranslations");
            modelBuilder.Entity<SocialBars>().ToTable("socialbars");
            modelBuilder.Entity<SocialButtons>().ToTable("socialbuttons");
            modelBuilder.Entity<Navigations>().ToTable("navigations");
            modelBuilder.Entity<HomeServiceButtons>().ToTable("homeservicebuttons");

            // Items FK column names use snake_case in DB
            modelBuilder.Entity<Items>()
                .HasOne(i => i.Series)
                .WithMany()
                .HasForeignKey("series_id")
                .IsRequired(false);

            modelBuilder.Entity<Items>()
                .HasOne(i => i.Version)
                .WithMany()
                .HasForeignKey("version_id")
                .IsRequired(false);

            // Files/Videos are not mapped via a join table — ignore the collection navigations
            modelBuilder.Entity<Items>()
                .Ignore(i => i.Files);

            modelBuilder.Entity<Items>()
                .Ignore(i => i.Videos);

            modelBuilder.Entity<Items>()
                .HasMany<Photos>(p => p.Photos)
                .WithMany(i => i.Items)
                .UsingEntity(j =>
                {
                    j.ToTable("itemsphotos");
                    j.Property<int>("ItemsId").HasColumnName("items_id");
                    j.Property<int>("PhotosId").HasColumnName("photos_id");
                });

		    modelBuilder.Entity<Items>()
		        .HasMany<Features>(f => f.Features)
		        .WithMany(i => i.Items)
		        .UsingEntity(j =>
		        {
		            j.ToTable("itemsfeatures");
		            j.Property<int>("ItemsId").HasColumnName("items_id");
		            j.Property<int>("FeaturesId").HasColumnName("features_id");
		        });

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