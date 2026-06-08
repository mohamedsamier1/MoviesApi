using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesApi.DTOS.MovieDTO;

namespace MoviesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly ApplicationDbContext _Context;
        private new List<string> _allowedExtenstions = new List<string> { ".jpg", ".png" };
        private long _MaxAllowedPosterSize = 1048576;


        public MoviesController(ApplicationDbContext context)
        {
            _Context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMovies()
        {
            var moves = await _Context.Movies
                .OrderByDescending(m => m.Rate)
                .Include(m => m.Genre)
                .Select(m => new MovieDetailsDTO
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Poster = m.Poster,
                    StoryLine = m.StoryLine,
                    GenreId = m.GenreId,
                    GenreName = m.Genre.Name,
                    Rate = m.Rate,
                })
                .ToListAsync();
            return Ok(moves);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieById(int id)
        {
            var movie = await _Context.Movies.Include(m => m.Genre).SingleOrDefaultAsync(m => m.Id == id);
            if (movie == null)
                return BadRequest($"Invalied Id:{id} Movie");
            var dto = new MovieDetailsDTO
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Poster = movie.Poster,
                StoryLine = movie.StoryLine,
                GenreId = movie.GenreId,
                GenreName = movie.Genre.Name,
                Rate = movie.Rate,
            };
            return Ok(dto);
        }
        [HttpGet("GetAllMovieByGenreid")]
        public async Task<IActionResult> GetAllMovieByGenreid(byte id)
        {
            var movie = await _Context.Movies
                .Where(m => m.GenreId == id)
                .OrderByDescending(m => m.Rate)
                .Include(m => m.Genre)
                .Select(m => new MovieDetailsDTO
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Poster = m.Poster,
                    StoryLine = m.StoryLine,
                    GenreId = m.GenreId,
                    GenreName = m.Genre.Name,
                    Rate = m.Rate
                }).ToListAsync();
            if (!movie.Any())
                return BadRequest("No Movie by This ID");
            return Ok(movie);
        }
        [HttpPost]
        public async Task<IActionResult> CreatMovie(CreateMovieDTO _MDto)
        {
            if (!_allowedExtenstions.Contains(Path.GetExtension(_MDto.Poster.FileName).ToLower()))
                return BadRequest("Allowed .jpg , .png image ");
            if (_MDto.Poster.Length > _MaxAllowedPosterSize)
                return BadRequest("Max allowed size for poster is 1MG");
            var isValiedGener = await _Context.Genres.AnyAsync(g => g.Id == _MDto.GenreId);
            if (!isValiedGener)
                return BadRequest("Invalid Gener Id");
            using var dataStream = new MemoryStream();
            await _MDto.Poster.CopyToAsync(dataStream);
            var movie = new Movie
            {
                Title = _MDto.Title,
                Year = _MDto.Year,
                StoryLine = _MDto.StoryLine,
                Rate = _MDto.Rate,
                Poster = dataStream.ToArray(),
                GenreId = _MDto.GenreId,
            };
            await _Context.Movies.AddAsync(movie);
            _Context.SaveChanges();
            return Ok(movie);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMovie(int id, [FromForm] UpdateMovieDto dto)
        {
            var movie=await _Context.Movies.FindAsync( id);
            if (movie == null)
                return BadRequest($"No Movie Was Found With Id {id}");
            var isvaledIdgenre = await _Context.Genres.AnyAsync(g => g.Id == dto.GenreId);
            if (isvaledIdgenre== null)
                return BadRequest($"No Gener Was Found With Id {id}");
            if(dto.Poster != null)
            {
                if(!_allowedExtenstions.Contains(Path.GetExtension(dto.Poster.FileName).ToLower()))
                    return BadRequest("Allowed .jpg , .png image ");
                if (dto.Poster.Length > _MaxAllowedPosterSize)
                    return BadRequest("Max allowed size for poster is 1MG");
                using var dataStream = new MemoryStream();
                await dto.Poster.CopyToAsync(dataStream);
               movie.Poster= dataStream.ToArray();
            }
            movie.Title=dto.Title;
            movie.Rate=dto.Rate;
            movie.Year=dto.Year;
            movie.StoryLine= dto.StoryLine;
            movie.GenreId= dto.GenreId;
            _Context.SaveChanges();
            return Ok(movie);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DelleteMovie(int id)
        {
            var movie = await _Context.Movies.FindAsync(id);
            if (movie == null) return BadRequest("Invalid ID");
            _Context.Movies.Remove(movie);
            _Context.SaveChanges();
            return Ok(movie);
        }
    }
}
