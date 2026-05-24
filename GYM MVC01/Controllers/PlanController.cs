using GYM_MVC01.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYM_MVC01.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext context;
       public PlanController()
        {
            context = new GymDbContext();
        }
        public async Task<IActionResult> Index()
        {
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
