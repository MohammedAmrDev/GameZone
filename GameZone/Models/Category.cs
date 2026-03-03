namespace GameZone.Models
{
	public class Category
	{
		[MaxLength(100)]
		public int Id { get; set; }

		[MaxLength(100)]
		public string Name { get; set; } = string.Empty;

		public ICollection<Game> Games { get; set; } = new List<Game>();
	}
}
