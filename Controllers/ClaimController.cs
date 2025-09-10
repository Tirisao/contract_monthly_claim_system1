using contract_monthly_claim_system1.Models;
using Microsoft.AspNetCore.Mvc;

namespace contract_monthly_claim_system1.Controllers
{
    public class ClaimController : Controller
    {
        // In-memory store
        private static List<ClaimModel> _claims = new List<ClaimModel>();
        private static int _nextClaimId = 1;

        // List all claims or claims for a lecturer (pass ?userId=)
        public IActionResult Index(int? userId)
        {
            IEnumerable<ClaimModel> model = _claims.OrderByDescending(c => c.CreatedAt);
            if (userId.HasValue)
            {
                model = model.Where(c => c.LecturerUserId == userId.Value);
                ViewBag.CurrentUserId = userId.Value;
            }
            return View(model);
        }

        // Create (GET) - optional userId to assign lecturer
        public IActionResult Create(int? userId)
        {
            var newClaim = new ClaimModel
            {
                LecturerUserId = userId ?? 0,
                Year = DateTime.Now.Year,
                Month = DateTime.Now.Month
            };
            ViewBag.CurrentUserId = userId;
            return View(newClaim);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ClaimModel claim)
        {
            if (!ModelState.IsValid) return View(claim);
            claim.Id = _nextClaimId++;
            claim.CreatedAt = DateTime.UtcNow;
            _claims.Add(claim);
            // redirect to Edit so user can add lines
            return RedirectToAction(nameof(Edit), new { id = claim.Id });
        }

        // Edit claim & add lines
        public IActionResult Edit(int id)
        {
            var claim = _claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();
            return View(claim);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ClaimModel claim)
        {
            var existing = _claims.FirstOrDefault(c => c.Id == claim.Id);
            if (existing == null) return NotFound();
            if (!ModelState.IsValid) return View(claim);

            existing.Year = claim.Year;
            existing.Month = claim.Month;
            // Lines and approvals remain unchanged here
            return RedirectToAction(nameof(Index), new { userId = existing.LecturerUserId });
        }

        // Add a claim line (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddLine(int claimId, DateTime activityDate, decimal hours, decimal rate, string notes)
        {
            var claim = _claims.FirstOrDefault(c => c.Id == claimId);
            if (claim == null) return NotFound();

            var nextLineId = claim.Lines.Any() ? claim.Lines.Max(l => l.Id) + 1 : 1;
            var line = new ClaimLine
            {
                Id = nextLineId,
                ClaimModelId = claim.Id,
                ActivityDate = activityDate,
                Hours = hours,
                Rate = rate,
                Notes = notes ?? ""
            };
            claim.Lines.Add(line);
            return RedirectToAction(nameof(Edit), new { id = claimId });
        }

        // Details
        public IActionResult Details(int id)
        {
            var claim = _claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();
            return View(claim);
        }

        // Submit claim (lecturer)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Submit(int id)
        {
            var claim = _claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            if (!claim.Lines.Any())
            {
                TempData["Error"] = "Cannot submit an empty claim.";
                return RedirectToAction(nameof(Edit), new { id });
            }

            claim.Status = ClaimStatus.Submitted;
            // create blank approval placeholders
            claim.Approvals.Add(new Approval { ClaimModelId = claim.Id, ApproverUserId = 0, Decision = Decision.Pending });
            claim.Approvals.Add(new Approval { ClaimModelId = claim.Id, ApproverUserId = 0, Decision = Decision.Pending });

            return RedirectToAction(nameof(Index), new { userId = claim.LecturerUserId });
        }

        // Coordinator: review submitted claims
        public IActionResult Review()
        {
            var pending = _claims.Where(c => c.Status == ClaimStatus.Submitted).ToList();
            return View(pending);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveByCoordinator(int id, bool approve)
        {
            var claim = _claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            if (approve)
            {
                claim.Status = ClaimStatus.PreApproved;
                claim.Approvals.Add(new Approval { ClaimModelId = id, ApproverUserId = 0, Decision = Decision.Approved, DecisionDate = DateTime.UtcNow });
            }
            else
            {
                claim.Status = ClaimStatus.Rejected;
                claim.Approvals.Add(new Approval { ClaimModelId = id, ApproverUserId = 0, Decision = Decision.Rejected, DecisionDate = DateTime.UtcNow });
            }
            return RedirectToAction(nameof(Review));
        }

        // Manager: final approval view
        public IActionResult FinalApproval()
        {
            var list = _claims.Where(c => c.Status == ClaimStatus.PreApproved).ToList();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveFinal(int id, bool approve)
        {
            var claim = _claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            if (approve)
            {
                claim.Status = ClaimStatus.Approved;
                claim.Approvals.Add(new Approval { ClaimModelId = id, ApproverUserId = 0, Decision = Decision.Approved, DecisionDate = DateTime.UtcNow });
            }
            else
            {
                claim.Status = ClaimStatus.Rejected;
                claim.Approvals.Add(new Approval { ClaimModelId = id, ApproverUserId = 0, Decision = Decision.Rejected, DecisionDate = DateTime.UtcNow });
            }
            return RedirectToAction(nameof(FinalApproval));
        }
    }
}
