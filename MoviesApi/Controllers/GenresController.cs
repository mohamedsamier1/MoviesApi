using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesApi.DTOS.GenreDTO;


namespace MoviesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GenresController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGenres()
        {
            var genre = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
            return Ok(genre);
        }
        [HttpPost]
        public async Task<IActionResult> CreateGenre(CreateGenreDTO genreDTO)
        {
            var genre = new Genre { Name = genreDTO.Name };
            await _context.Genres.AddAsync(genre);
            await _context.SaveChangesAsync();
            return Ok(genre);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGenre(int id, [FromBody] CreateGenreDTO genreDTO)
        {
            var gener = await _context.Genres.SingleOrDefaultAsync(g => g.Id == id);
            if (gener == null)
            {
                return NotFound($"No Genre Was Found with Id:{id}");
            }
            gener.Name = genreDTO.Name;
            await _context.SaveChangesAsync();
            return Ok(gener);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGenre(int id)
        {
            var gener =await _context.Genres.SingleOrDefaultAsync(g => g.Id == id);
            if(gener==null)
                return NotFound($"No Genre Was Found with Id:{id}");
             _context.Remove(gener);
             _context.SaveChanges();
             return Ok($"Genre with Id:{id} Deleted Successfully");
        }
    }
}
