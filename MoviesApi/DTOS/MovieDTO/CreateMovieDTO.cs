namespace MoviesApi.DTOS.MovieDTO
{
    public class CreateMovieDTO : MovieDTO
    {
        public IFormFile Poster { get; set; }

    }
}
