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

        public MoviesApiController(MongoDBService mongo)
        {
            _mongo = mongo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var movies = await _mongo.Movies.Find(_ => true).ToListAsync();
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var movie = await _mongo.Movies.Find(m => m.Id == id).FirstOrDefaultAsync();
            if (movie == null) return NotFound();
            return Ok(movie);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Movie movie)
        {
            await _mongo.Movies.InsertOneAsync(movie);
            return CreatedAtAction(nameof(Get), new { id = movie.Id }, movie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Movie updatedMovie)
        {
            updatedMovie.Id = id;
            var result = await _mongo.Movies.ReplaceOneAsync(m => m.Id == id, updatedMovie);
            if (result.MatchedCount == 0) return NotFound();
            return Ok(updatedMovie);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mongo.Movies.DeleteOneAsync(m => m.Id == id);
            if (result.DeletedCount == 0) return NotFound();
            return NoContent();
        }
    }
}