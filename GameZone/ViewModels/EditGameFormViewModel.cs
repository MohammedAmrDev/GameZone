using GameZone.Attributes;

namespace GameZone.ViewModels
{
	public class EditGameFormViewModel : GameFormViewModel
	{
		public int Id { get; set; }
		public string? CurrentCoverName { get; set; }

		[FileExtensionValidation(FileSettings.AllowedExtensions)]
		[MaxFileSize(FileSettings.MaxFileSizeInByte)]
		public IFormFile? Cover { get; set; }
	}
}