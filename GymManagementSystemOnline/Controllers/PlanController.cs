using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repositories;
using GymManagementSystemOnline.Repositories_Contract;
using GymManagementSystemOnline.Service.Contract;
using GymManagementSystemOnline.Services;
using GymManagementSystemOnline.ViewModels.PlanViewModels;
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

        //private readonly IPlanRepository _planRepository;
        //private readonly IMemberShipRepository _membershipRepository;

        private readonly IPlanService _planService;
        public Plancontroller(IPlanService planService)
        {
            
            _planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            
            var PlansViewModels=await _planService.GetAllPlansAsync(ct);

            return View(PlansViewModels);
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}


     

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var planToUpdate=await _planService.GetPlansToUpdateAsync(id,ct);

            if(planToUpdate is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be Updated";
                return RedirectToAction(nameof(Index));
            }

            return View(planToUpdate);
        }

        [ValidateAntiForgeryToken] //Action Filter
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id , UpdatePlanViewModel Updatedplan , CancellationToken ct)
        {
            // ModelState:
            // Has IsValid => violate one or more validations => false
            // Has IsValid => true

            if (!ModelState.IsValid)
            {
                return View(Updatedplan);
            }
           

           var result=await _planService.UpdatePlanAsync(id, Updatedplan, ct);

            if(result)
            {
                TempData["SuccessMessage"] = "Plan Update Success";
                return RedirectToAction(nameof(Index));
                //return View("Index");
            }
            else
            {
                ModelState.AddModelError(key: "", errorMessage: "Plan Cannot be Updated Successfully");
                return View(Updatedplan);
            }

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult>ToggleStatus(int id,CancellationToken ct)
        {
            var result=await _planService.ToggleActivationAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan Activity Changed";


            else
                TempData["ErrorMessage"] = "Failed to change activity of plan";


            return RedirectToAction(nameof(Index));
        }




        //baseUrl/Plan/IndexTest
        public IActionResult IndexTest()
        {
            return View();

            // return View();  //return View with same action Name : Views/Plan/IndexTest.cshtml

            //return View("Test"); //return View with Name is test : Views / Plan / Test.cshtml

            //return View(new Member() { Id=10})
        }

    }
}
