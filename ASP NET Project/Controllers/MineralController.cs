using ASP_NET_Project.Data.Constants;
using ASP_NET_Project.Services;
using ASP_NET_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASP_NET_Project.Controllers
{
    public class MineralController : Controller
    {
        private readonly IMineralService _mineralService;

        public MineralController(IMineralService mineralService)
        {
            _mineralService = mineralService;
        }

        public async Task<IActionResult> Index(MineralQueryModel query)
        {
            const int pageSize = 12;

            var model = await _mineralService.GetListAsync(query, pageSize);
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            
            var model = await _mineralService.GetByIdAsync(id);

            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }

    }
}