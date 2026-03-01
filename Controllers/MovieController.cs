using Microsoft.AspNetCore.Mvc;
using MoviesManager.Data;
using MoviesManager.Models;



namespace MoviesManager.Controllers
{
    // [ApiController]
    // [Route("api/[controller]")]
    // public class MovieController : Controller
    // {
    //     // In-memory movie list (fake database)
    //     // private static List<Movie> _movies = new List<Movie>{
    //     //     new Movie { Id = 1, Title = "Inception", Director = "Christopher Nolan", Genre = "Sci-Fi", ReleaseYear = 2010, Rating = 5 },
    //     //     new Movie { Id = 2, Title = "The Godfather", Director = "Francis Ford Coppola", Genre = "Crime", ReleaseYear = 1972, Rating = 5 },
    //     //     new Movie { Id = 3, Title = "Pulp Fiction", Director = "Quentin Tarantino", Genre = "Crime", ReleaseYear = 1994, Rating = 4 },
    //     //     new Movie { Id = 4, Title = "The Shawshank Redemption", Director = "Frank Darabont", Genre = "Drama", ReleaseYear = 1994, Rating = 5 },
    //     //     new Movie { Id = 5, Title = "The Dark Knight", Director = "Christopher Nolan", Genre = "Action", ReleaseYear = 2008, Rating = 5 }  
    //     // };

    //     // private static List<Movie> _movies = new List<Movie>();

    //     private readonly AppDbContext _context;

        
    //     public MovieController(AppDbContext context)
    //     {
    //         _context = context;
    //     }   
    // // GET: /Movies
    //     public IActionResult Index()
    //     {
    //         return View(_context.Movies.ToList());
    //     }

    //     // GET: /Movies/Create
    //     public IActionResult Create()
    //     {
    //         return View();
    //     }

    //     // POST: /Movies/Create
    //     [HttpPost]
    //     public IActionResult Create(Movie movie)
    //     {
    //         if (ModelState.IsValid)
    //         {
    //             _context.Movies.Add(movie);
    //             _context.SaveChanges();
    //             return RedirectToAction(nameof(Index));
    //         }
    //         return View(movie);
    //     }

    //     // GET: /Movies/Edit/{id}
    //     public IActionResult Edit(int id)
    //     {
    //         var movie = _context.Movies.Find(id);
    //         if (movie == null)
    //             return NotFound();

    //         return View(movie);
    //     }

    //     // POST: /Movies/Edit
    //     [HttpPost]
    //     public IActionResult Edit(Movie updatedMovie)
    //     {
    //         if (ModelState.IsValid)
    //         {
    //             _context.Movies.Update(updatedMovie);
    //             _context.SaveChanges();
    //             return RedirectToAction(nameof(Index));
    //         }

    //         return View(updatedMovie);
    //     }

    //     // GET: /Movies/Delete/{id}
    //     public IActionResult Delete(int id)
    //     {
    //         var movie = _context.Movies.Find(id);
    //         if (movie == null)
    //             return NotFound();

    //         return View(movie);
    //     }

    //     // POST: /Movies/Delete
    //     [HttpPost, ActionName("Delete")]
    //     public IActionResult DeleteConfirmed(int id)
    //     {
    //         var movie = _context.Movies.Find(id);
    //         if (movie == null)
    //             return NotFound();

    //         _context.Movies.Remove(movie);
    //         _context.SaveChanges();
    //         return RedirectToAction(nameof(Index));
    //     }
    // }

    [ApiController]
    [Route("api/[controller]")]
    public class MoviesApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MoviesApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Movies.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null) return NotFound();
            return Ok(movie);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Movie movie)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = movie.Id }, movie);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Movie updatedMovie)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null) return NotFound();

            movie.Title = updatedMovie.Title;
            movie.Director = updatedMovie.Director;
            movie.Genre = updatedMovie.Genre;
            movie.ReleaseYear = updatedMovie.ReleaseYear;
            movie.Rating = updatedMovie.Rating;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null) return NotFound();

            _context.Movies.Remove(movie);
            _context.SaveChanges();
            return NoContent();
        }
    }
}