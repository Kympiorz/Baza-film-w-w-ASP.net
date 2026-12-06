using Microsoft.AspNetCore.Mvc;
using BazaFilmow.Models;
using BazaFilmow.Services;

namespace BazaFilmow.Controllers;

public class MoviesController : Controller
{
    private readonly MovieRepository _repo;

    public MoviesController(MovieRepository repo) => _repo = repo;

    public IActionResult Index() => View(_repo.GetAll());

    public IActionResult Create() => View(new Movie());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Movie movie)
    {
        if (!ModelState.IsValid) return View(movie);

        _repo.Add(movie);
        TempData["Message"] = $"Film „{movie.Title}” został dodany.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var movie = _repo.Get(id);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Movie movie)
    {
        if (id != movie.Id) return BadRequest();
        if (!ModelState.IsValid) return View(movie);

        if (!_repo.Update(movie)) return NotFound();
        TempData["Message"] = $"Zmiany w filmie „{movie.Title}” zostały zapisane.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var movie = _repo.Get(id);
        if (movie is null) return NotFound();

        _repo.Delete(id);
        TempData["Message"] = $"Film „{movie.Title}” został usunięty.";
        return RedirectToAction(nameof(Index));
    }
}
