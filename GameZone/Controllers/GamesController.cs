using Microsoft.AspNetCore.Mvc;

namespace GameZone.Controllers
{
	public class GamesController : Controller
	{
		private readonly IGamesService _gamesService;
		private readonly ICategoriesService _categoriesService;
		private readonly IDevicesService _devicesService;

		public GamesController(IGamesService gamesService, ICategoriesService categoriesService, IDevicesService devicesService)
		{
			_gamesService = gamesService;
			_categoriesService = categoriesService;
			_devicesService = devicesService;
		}


		#region Read
		public async Task<IActionResult> Index()
		{
			IEnumerable<Game> games = await _gamesService.GetAll();
			return View(games);
		}

		public async Task<IActionResult> Details(int id)
		{
			Game? game = await _gamesService.GetById(id);

			if (game == null)
				return NotFound(game);

			return View(game);
		}
		#endregion

		#region Create
		[HttpGet]
		public IActionResult Create()
		{
			CreateGameFormViewModel viewModel = new CreateGameFormViewModel()
			{
				Categories = _categoriesService.GetAllCategories(),
				Devices = _devicesService.GetAllDevices(),
			};
			return View(viewModel);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(CreateGameFormViewModel viewModel)
		{
			if (!ModelState.IsValid)
			{
				viewModel.Categories = _categoriesService.GetAllCategories();
				viewModel.Devices = _devicesService.GetAllDevices();
				return View(viewModel);
			}

			await _gamesService.Create(viewModel);

			return RedirectToAction(nameof(Index));
		}
		#endregion

		#region Edit
		[HttpGet]
		public async Task<IActionResult> Edit(int id)
		{
			Game? game = await _gamesService.GetById(id);
			
			if (game == null)
				return NotFound(game);

			EditGameFormViewModel viewModel = new EditGameFormViewModel()
			{
				Id = game.Id,
				Name = game.Name,
				SelectedCategoryId = game.CategoryId,
				Categories = _categoriesService.GetAllCategories(),
				SelectedDevicesIds = [.. game.GameDevices.Select(g => g.DeviceId)],
				Devices = _devicesService.GetAllDevices(),
				Description = game.Description,
				CurrentCoverName = game.Cover,
			};

			return View(viewModel);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(EditGameFormViewModel viewModel)
		{
			if (!ModelState.IsValid)
			{
				viewModel.Categories = _categoriesService.GetAllCategories();
				viewModel.Devices = _devicesService.GetAllDevices();
				return View(viewModel);
			}
			Game? game = await _gamesService.Update(viewModel);
			if (game == null)
				return BadRequest();
			return RedirectToAction(nameof(Index));
		}
		#endregion

		#region Delete
		[HttpDelete]
		public IActionResult Delete(int id)
		{
			var isDeleted = _gamesService.Delete(id);
			return isDeleted ? Ok() : BadRequest();
		}
		#endregion
	}
}
