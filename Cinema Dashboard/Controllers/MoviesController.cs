using Cinema_Dashboard.Data;
using Cinema_Dashboard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Dashboard.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MoviesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var movies = await _context.Movies
                .Include(m => m.Category)
                .Include(m => m.Cinema)
                .ToListAsync();
            return View(movies);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            ViewBag.Cinemas = new SelectList(_context.Cinemas, "Id", "Name");
            ViewBag.Actors = _context.Actors.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie, int[] selectedActors)
        {
            if (ModelState.IsValid)
            {
                if (movie.MainImageFile != null)
                {
                    var fileName = Path.GetFileNameWithoutExtension(movie.MainImageFile.FileName);
                    var extension = Path.GetExtension(movie.MainImageFile.FileName);
                    var uniqueName = $"{fileName}_{Guid.NewGuid()}{extension}";
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", uniqueName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await movie.MainImageFile.CopyToAsync(stream);
                    }

                    movie.MainImgUrl = "/images/" + uniqueName;
                }

                _context.Movies.Add(movie);
                await _context.SaveChangesAsync();

                foreach (var actorId in selectedActors)
                {
                    _context.MovieActors.Add(new MovieActor
                    {
                        MovieId = movie.Id,
                        ActorId = actorId
                    });
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", movie.CategoryId);
            ViewBag.Cinemas = new SelectList(_context.Cinemas, "Id", "Name", movie.CinemaId);
            ViewBag.Actors = _context.Actors.ToList();
            return View(movie);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.MovieActors)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", movie.CategoryId);
            ViewBag.Cinemas = new SelectList(_context.Cinemas, "Id", "Name", movie.CinemaId);
            ViewBag.Actors = _context.Actors.ToList();
            ViewBag.SelectedActors = movie.MovieActors.Select(ma => ma.ActorId).ToList();

            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie, int[] selectedActors)
        {
            if (id != movie.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (movie.MainImageFile != null)
                    {
                        var fileName = Path.GetFileNameWithoutExtension(movie.MainImageFile.FileName);
                        var extension = Path.GetExtension(movie.MainImageFile.FileName);
                        var uniqueName = $"{fileName}_{Guid.NewGuid()}{extension}";
                        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", uniqueName);

                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            await movie.MainImageFile.CopyToAsync(stream);
                        }

                        movie.MainImgUrl = "/images/" + uniqueName;
                    }

                    _context.Update(movie);
                    await _context.SaveChangesAsync();

                    var existingLinks = _context.MovieActors.Where(ma => ma.MovieId == id);
                    _context.MovieActors.RemoveRange(existingLinks);

                    foreach (var actorId in selectedActors)
                    {
                        _context.MovieActors.Add(new MovieActor
                        {
                            MovieId = id,
                            ActorId = actorId
                        });
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Movies.Any(e => e.Id == movie.Id)) return NotFound();
                    else throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", movie.CategoryId);
            ViewBag.Cinemas = new SelectList(_context.Cinemas, "Id", "Name", movie.CinemaId);
            ViewBag.Actors = _context.Actors.ToList();
            ViewBag.SelectedActors = selectedActors.ToList();

            return View(movie);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.Category)
                .Include(m => m.Cinema)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.Category)
                .Include(m => m.Cinema)
                .Include(m => m.MovieActors)
                    .ThenInclude(ma => ma.Actor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            return View(movie);
        }
    }
}