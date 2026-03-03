using AspNetCoreGeneratedDocument;

namespace GameZone.Services
{
	public class GamesService : IGamesService
	{
		private readonly AppDbContext _context;
		private readonly IWebHostEnvironment _webHostEnvironment;
		private readonly string _imagesFolder;
		public GamesService(AppDbContext context, IWebHostEnvironment webHostEnvironment)
		{
			_context = context;
			_webHostEnvironment = webHostEnvironment;
			_imagesFolder = Path.Combine(_webHostEnvironment.WebRootPath, FileSettings.GamesCoversPath);
		}

		public async Task Create(CreateGameFormViewModel viewModel)
		{
			
			var coverName = await SaveCover(viewModel.Cover);

			Game game = new Game
			{
				Name = viewModel.Name,
				CategoryId = viewModel.SelectedCategoryId,
				Description = viewModel.Description,
				Cover = coverName,
				GameDevices = viewModel.SelectedDevicesIds.Select(id => new GameDevice { DeviceId = id }).ToList()
			};

			_context.Games.Add(game);
			_context.SaveChanges();
		}

		public bool Delete(int id)
		{
			var isDeleted = false;

			var game = _context.Games.Find(id);
			if (game is null) return false;

			_context.Games.Remove(game);


			var effectedRows = _context.SaveChanges();
			if (effectedRows > 0)
			{
				isDeleted = true;
				var currentCoverPath = Path.Combine(_imagesFolder, game.Cover);
				File.Delete(currentCoverPath);
			}

			return isDeleted;
		}

		public async Task<IEnumerable<Game>> GetAll()
		{
			return await _context.Games
				.Include(g => g.Category)
				.Include(g => g.GameDevices)
				.ThenInclude(gd => gd.Device)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<Game?> GetById(int id)
		{
			return await _context.Games
				.Include(g => g.Category)
				.Include(g => g.GameDevices)
				.ThenInclude(gd => gd.Device)
				.AsNoTracking()
				.SingleOrDefaultAsync(g => g.Id == id);
		}

		public async Task<Game?> Update(EditGameFormViewModel viewModel)
		{
			Game? game = await _context.Games.Include(g => g.GameDevices).SingleOrDefaultAsync(g => g.Id == viewModel.Id);
			if (game == null)
				return null;
			game.Name = viewModel.Name;
			game.Description = viewModel.Description;
			game.CategoryId = viewModel.SelectedCategoryId;
			game.Description = viewModel.Description;

			var oldCoverName = game.Cover;

			if (viewModel.Cover != null)
			{
				var coverName = await SaveCover(viewModel.Cover);
				game.Cover = coverName;
			}

			var effectedRows = _context.SaveChanges();

			if (effectedRows > 0)
			{
				if (viewModel.Cover != null)
				{
					var currentCoverPath = Path.Combine(_imagesFolder, oldCoverName);
					if (File.Exists(currentCoverPath))
					{
						File.Delete(currentCoverPath);
					}
				}
				return game;
			}
			else
			{
				if (viewModel.Cover != null)
				{
					var newCoverPath = Path.Combine(_imagesFolder, game.Cover);
					if (File.Exists(newCoverPath))
					{
						File.Delete(newCoverPath);
					}
				}
				return null;
			}
		}

		private async Task<string> SaveCover(IFormFile cover)
		{
			var coverName = $"{Guid.NewGuid()}{Path.GetExtension(cover.FileName)}";
			var path = Path.Combine(_imagesFolder, coverName);

			using (var stream = File.Create(path))
			{
				await cover.CopyToAsync(stream);
			}

			return coverName;
		}
	}
}
