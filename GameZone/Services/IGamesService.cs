namespace GameZone.Services
{
	public interface IGamesService
	{
		Task Create(CreateGameFormViewModel viewModel);
		Task<IEnumerable<Game>> GetAll();
		Task<Game?> GetById(int id);
		Task<Game?> Update(EditGameFormViewModel viewModel);
		bool Delete(int id);
	}
}
