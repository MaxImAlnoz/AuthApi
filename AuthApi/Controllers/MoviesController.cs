using AuthApi.Interfaces;
using AuthApi.Requests;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet]
        public Task<IActionResult> GetAll() => _movieService.GetAllMovie();

        [HttpGet("{id:int}")]
        public Task<IActionResult> GetById(int id) => _movieService.GetMovieById(id);

        [HttpPost]
        public Task<IActionResult> Create([FromBody] CreateNewMovie createNewMovie) =>
            _movieService.AddMovie(createNewMovie);

        [HttpPut("{id:int}")]
        public Task<IActionResult> Update(int id, [FromBody] EditMovie editMovie)
        {
            editMovie.Id_Movie = id;
            return _movieService.EditMovie(editMovie);
        }

        [HttpDelete("{id:int}")]
        public Task<IActionResult> Delete(int id) => _movieService.DeleteMovie(id);
    }
}
