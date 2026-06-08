namespace MoviesApi.DTOS.MovieDTO
{
    public class UpdateMovieDto : MovieDTO
    {
        public IFormFile ?Poster { get; set; }

    }
}
