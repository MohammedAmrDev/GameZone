using GameZone.Attributes;

namespace GameZone.ViewModels
{
	public class CreateGameFormViewModel : GameFormViewModel
	{
		[FileExtensionValidation(FileSettings.AllowedExtensions)]
		[MaxFileSize(FileSettings.MaxFileSizeInByte)]
		public IFormFile Cover { get; set; } = default!;
	}
}