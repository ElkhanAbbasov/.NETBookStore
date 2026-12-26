
using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    // Only authenticated users with role Admin can execute all
    // of the actions of this controller.
    public class GenresController : Controller
    {
        private readonly IService<GenreRequest, GenreResponse> _genreService;

        public GenresController(
            IService<GenreRequest, GenreResponse> genreService)
        {
            _genreService = genreService;
        }

        private void SetTempData(string message, string key = "Message")
        {
            TempData[key] = message;
        }

        // GET: Genres
        public IActionResult Index()
        {
            var list = _genreService.List();
            return View(list);
        }

        // GET: Genres/Details/5
        public IActionResult Details(int id)
        {
            var item = _genreService.Single(id);
            if (item is null)
                return NotFound();

            return View(item);
        }

        // GET: Genres/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Genres/Create
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(GenreRequest genre)
        {
            if (ModelState.IsValid)
            {
                var response = _genreService.Add(genre);

                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);
                    return RedirectToAction(nameof(Details),
                        new { id = response.Id });
                }

                ModelState.AddModelError("", response.Message);
            }

            return View(genre);
        }

        // GET: Genres/Edit/5
        public IActionResult Edit(int id)
        {
            var item = _genreService.Edit(id);
            if (item is null)
                return NotFound();

            return View(item);
        }

        // POST: Genres/Edit
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(GenreRequest genre)
        {
            if (ModelState.IsValid)
            {
                var response = _genreService.Update(genre);

                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);
                    return RedirectToAction(nameof(Details),
                        new { id = response.Id });
                }

                ModelState.AddModelError("", response.Message);
            }

            return View(genre);
        }

        // GET: Genres/Delete/5
        public IActionResult Delete(int id)
        {
            var item = _genreService.Single(id);
            if (item is null)
                return NotFound();

            return View(item);
        }

        // POST: Genres/Delete
        [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var response = _genreService.Remove(id);
            SetTempData(response.Message);

            return RedirectToAction(nameof(Index));
        }
    }
}
