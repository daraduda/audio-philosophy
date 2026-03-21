using Persistent.Interfaces;

namespace Persistent.Managers
{
	public interface IManagerRepository
	{
		ICategoryRepository CategoryRepository { get; }

        IHtmlContentRepository HtmlContentRepository { get; }

		IItemsRepository ItemsRepository { get; }

	    IFeaturesRepository FeaturesRepository { get; }

        IPhotosRepository PhotosRepository { get; }

        IItemsPhotosRepository ItemsPhotosRepository { get; }

        IUsersRepository UsersRepository { get; }

		INavigationsRepository NavigationsRepository { get; }

		ISocialBarsRepository SocialBarsRepository { get; }

		ISocialButtonsRepository SocialButtonsRepository { get; }

		IHomeServiceButtonsRepository HomeServiceButtonsRepository { get; }
	}
}
