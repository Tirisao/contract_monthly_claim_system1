using contract_monthly_claim_system1.Models;
using Microsoft.AspNetCore.Mvc;

namespace contract_monthly_claim_system1.Controllers
{
    public class UserController : Controller
    {
        // in-memory user store (sample)
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, FirstName = "Rona", LastName = "Afrika", Email = "ronafrika@gmail.com", Role = UserRole.Lecturer },
            new User { Id = 2, FirstName = "Tirisano", LastName = "Molaolwe", Email = "tirisanom@gmail.com", Role = UserRole.Coordinator },
            new User { Id = 3, FirstName = "Oate", LastName = "Shai", Email = "oateshai@gmai.com", Role = UserRole.Manager }
        };

        public IActionResult Index()
        {
            return View(_users);
        }

        public IActionResult Details(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        public IActionResult Create()
        {
            return View(new User());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User model)
        {
            if (!ModelState.IsValid) return View(model);
            model.Id = _users.Any() ? _users.Max(u => u.Id) + 1 : 1;
            _users.Add(model);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(User model)
        {
            var existing = _users.FirstOrDefault(u => u.Id == model.Id);
            if (existing == null) return NotFound();
            if (!ModelState.IsValid) return View(model);

            existing.FirstName = model.FirstName;
            existing.LastName = model.LastName;
            existing.Email = model.Email;
            existing.Role = model.Role;

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user != null) _users.Remove(user);
            return RedirectToAction(nameof(Index));
        }
    }
}
   
