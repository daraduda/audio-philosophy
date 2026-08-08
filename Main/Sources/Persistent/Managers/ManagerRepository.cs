using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;
using Persistent.Contenxt;
using Persistent.Interfaces;

namespace Persistent.Managers
{
	public class ManagerRepository : IManagerRepository
	{
		#region private variable

		private CategoryRepository _categoryRepository;
        private HtmlContentsRepository _htmlContentRepository;
		private ItemsRepository _itemsRepository;
	    private FeaturesRepository _featuresRepository;
        private PhotosRepository _photosRepository;
	    private ItemsPhotosRepository _itemsPhotosRepository;
        private UsersRepository _usersRepository;
		private NavigationsRepository _navigationsRepository;
		private SocialBarsRepository _socialBarsRepository;
		private SocialButtonsRepository _socialButtonsRepository;
		private HomeServiceButtonsRepository _homeServiceButtonsRepository;

		public static string ConnectionString { get; set; } = string.Empty;

		private static SoundSystemDbContext CreateContext()
		{
			var options = new DbContextOptionsBuilder<SoundSystemDbContext>()
				.UseMySQL(ConnectionString)
				.Options;
			return new SoundSystemDbContext(options);
		}

		protected readonly SoundSystemDbContext _soundSystemDbContext = CreateContext();

		#endregion

		public ICategoryRepository CategoryRepository
		{
			get { return _categoryRepository ?? (_categoryRepository = new CategoryRepository(_soundSystemDbContext)); }
		}

        public IHtmlContentRepository HtmlContentRepository
		{
			get
			{
				return _htmlContentRepository ?? (_htmlContentRepository = new HtmlContentsRepository(_soundSystemDbContext));
			}
		}

		public IItemsRepository ItemsRepository
		{
			get { return _itemsRepository ?? (_itemsRepository = new ItemsRepository(_soundSystemDbContext)); }
		}

	    public IFeaturesRepository FeaturesRepository
        {
	        get { return _featuresRepository ?? (_featuresRepository = new FeaturesRepository(_soundSystemDbContext)); }
	    }

        public IPhotosRepository PhotosRepository
        {
	        get { return _photosRepository ?? (_photosRepository = new PhotosRepository(_soundSystemDbContext)); }
	    }

	    public IItemsPhotosRepository ItemsPhotosRepository
        {
	        get { return _itemsPhotosRepository ?? (_itemsPhotosRepository = new ItemsPhotosRepository(_soundSystemDbContext)); }
	    }

        public IUsersRepository UsersRepository
		{
			get { return _usersRepository ?? (_usersRepository = new UsersRepository(_soundSystemDbContext)); }
		}

		public INavigationsRepository NavigationsRepository
		{
			get { return _navigationsRepository ?? (_navigationsRepository = new NavigationsRepository(_soundSystemDbContext)); }

		}

		public ISocialBarsRepository SocialBarsRepository
		{
			get { return _socialBarsRepository ?? (_socialBarsRepository = new SocialBarsRepository(_soundSystemDbContext)); }

		}

		public ISocialButtonsRepository SocialButtonsRepository
		{
			get { return _socialButtonsRepository ?? (_socialButtonsRepository = new SocialButtonsRepository(_soundSystemDbContext)); }

		}

		public IHomeServiceButtonsRepository HomeServiceButtonsRepository
		{
			get { return _homeServiceButtonsRepository ?? (_homeServiceButtonsRepository = new HomeServiceButtonsRepository(_soundSystemDbContext)); }
		}
	}
}