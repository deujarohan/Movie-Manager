using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MoviesManager.Models;
using MoviesManager.Services;

namespace MoviesManager.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesApiController : ControllerBase
    {
        private readonly MongoDBService _mongo;
        private readonly ILogger<MoviesApiController> _logger;

        public MoviesApiController(MongoDBService mongo, ILogger<MoviesApiController> logger)
        {
            _mongo = mongo;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all movies");
            var movies = await _mongo.Movies.Find(_ => true).ToListAsync();
            _logger.LogInformation("Returned {Count} movies", movies.Count);
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            _logger.LogInformation("Fetching movie with id: {Id}", id);
            var movie = await _mongo.Movies.Find(m => m.Id == id).FirstOrDefaultAsync();
            if (movie == null)
            {
                _logger.LogWarning("Movie not found with id: {Id}", id);
                return NotFound();
            }
            return Ok(movie);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Movie movie)
        {
            _logger.LogInformation("Creating new movie: {Title}", movie.Title);
            await _mongo.Movies.InsertOneAsync(movie);
            _logger.LogInformation("Movie created with id: {Id}", movie.Id);
            return CreatedAtAction(nameof(Get), new { id = movie.Id }, movie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Movie updatedMovie)
        {
            _logger.LogInformation("Updating movie with id: {Id}", id);
            updatedMovie.Id = id;
            var result = await _mongo.Movies.ReplaceOneAsync(m => m.Id == id, updatedMovie);
            if (result.MatchedCount == 0)
            {
                _logger.LogWarning("Update failed - movie not found with id: {Id}", id);
                return NotFound();
            }
            _logger.LogInformation("Movie updated successfully with id: {Id}", id);
            return Ok(updatedMovie);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            _logger.LogInformation("Deleting movie with id: {Id}", id);
            var result = await _mongo.Movies.DeleteOneAsync(m => m.Id == id);
            if (result.DeletedCount == 0)
            {
                _logger.LogWarning("Delete failed - movie not found with id: {Id}", id);
                return NotFound();
            }
            _logger.LogInformation("Movie deleted successfully with id: {Id}", id);
            return NoContent();
        }
    }
}