namespace GameZone.Models
{
	public class Game
	{
		public int Id { get; set; }

		[MaxLength(100)]
		public string Name { get; set; } = string.Empty;

		[MaxLength(2500)]
		public string Description { get; set; } = string.Empty;

		[MaxLength(250)]
		public string Cover { get; set; } = string.Empty;

		// Forign Key and Navigation Property for Category
		public int CategoryId { get; set; }
		public Category Category { get; set; } = default!;
		public ICollection<GameDevice> GameDevices { get; set; } = new List<GameDevice>();
	}
}
