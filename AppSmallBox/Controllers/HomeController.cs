using System.Diagnostics;
using AppSmallBox.Data;
using AppSmallBox.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppSmallBox.Controllers
{
	public class HomeController : Controller
	{
		private readonly AppDBContext _context;

		public HomeController(AppDBContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			var clientes = await _context.Clientes.ToArrayAsync();
			return View(clientes);
		}

		public IActionResult Privacy()
		{
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}

		public async Task<IActionResult> Details(int? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var cliente = await _context.Clientes
				.FirstOrDefaultAsync(m => m.ClienteId == id);

			if (cliente == null)
			{
				return NotFound();
			}

			return View(cliente);
		}
	}
}
