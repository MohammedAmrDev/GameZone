namespace GameZone.ViewModels
{
	public class GameFormViewModel
	{
		[MaxLength(100)]
		public string Name { get; set; } = string.Empty;

		[Display(Name = "Category")]
		public int SelectedCategoryId { get; set; }

		[Display(Name = "Categories")]
		public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();

		[Display(Name = "Supported Devices")]
		public List<int> SelectedDevicesIds { get; set; } = default!;

		public IEnumerable<SelectListItem> Devices { get; set; } = Enumerable.Empty<SelectListItem>();

		[MaxLength(2500)]
		public string Description { get; set; } = string.Empty;
	}
}
