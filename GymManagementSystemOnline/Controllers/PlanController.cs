using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Repositories;
using GymManagementSystemOnline.Repositories_Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace GymManagementSystemOnline.Controllers
{
    public class Plancontroller : Controller
    {

        #region Old Way

        //  private GymDbContext dbContext = new GymDbContext();   // Resolved By DI

        //private PlanRepository planRepository=new PlanRepository();

        // private IPlanRepository planRepository=new PlanRepository();

        // private IPlanRepository planRepository = new FakeRepository();
        #endregion

        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _membershipRepository;

        public Plancontroller(IPlanRepository planRepository,IMemberShipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            // var plans = await dbContext.Plans.ToListAsync();
            var plans = await _planRepository.GetAllAsync(ct);

            return View(plans);
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}


        //baseUrl/Plan/IndexTest
        public IActionResult IndexTest ()
        {
            return View();

            // return View();  //return View with same action Name : Views/Plan/IndexTest.cshtml

            //return View("Test"); //return View with Name is test : Views / Plan / Test.cshtml

            //return View(new Member() { Id=10})
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id,ct);

            // Plan is null => no edit
            // Plan isInActive => No Edit
            // Plan has active Memberships => No edit

            if(plan==null || ! plan.IsActive)
            {
                TempData["ErrorMessage"] = "This PLAN CANNOT Be Updated Because either not active or not found";
                return RedirectToAction(nameof(Index));
            }
            // retrieve Memberships has PlanId, Check EndDate > DateTime.Now

            var hasActiveMemberships = await _membershipRepository.AnyAsync( m => m.PlanId == id && m.EndDate > DateTime.Now,ct);

            if(hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "This plan cannot be edit because it has active membership";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }
    }
}
