using AuthApi.DatabaseContext;
using AuthApi.Interfaces;
using AuthApi.Models;
using AuthApi.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Services
{
    public class MovieService : IMovieService
    {
        private readonly ContextDb _contextDb;
        public MovieService(ContextDb contextDb)
        {
            _contextDb = contextDb;
        }

        public async Task<IActionResult> GetAllMovie()
        {
            var movies = await _contextDb.Movies.Include(x => x.Genre).ToListAsync();
            return new OkObjectResult(new
            {
                status = true,
                movies
            });
        }

        public async Task<IActionResult> GetMovieById(int id)
        {
            var movie = await _contextDb.Movies
                .Include(x => x.Genre)
                .FirstOrDefaultAsync(x => x.Movie_Id == id);
            if (movie == null)
                return new NotFoundObjectResult(new { status = false, message = "Фильм не найден" });

            return new OkObjectResult(new
            {
                status = true,
                movie
            });
        }
        
        public async Task<IActionResult> AddMovie(CreateNewMovie createNewMovie)
        {
            var movie = new Movie
            {
                Name_Movie = createNewMovie.Name_Movie,
                Description = createNewMovie.Description,
                Movie_Date = createNewMovie.Movie_Date,
                Genre_Id = createNewMovie.Genre_Id,
                AverageRate = createNewMovie.AverageRate,
            };
            await _contextDb.AddAsync(movie);
            await _contextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                movieId = movie.Movie_Id,
            });
            
        }

        public async Task<IActionResult> EditMovie(EditMovie editMovie)
        {
            var movie = await _contextDb.Movies.Include(x => x.Genre).FirstOrDefaultAsync(x=> x.Movie_Id == editMovie.Id_Movie);
            if (movie == null)
            {
                return new NotFoundResult();
            }

            movie.Name_Movie = editMovie.Name_Movie;
            movie.Description = editMovie.Description;
            movie.Movie_Date = editMovie.Movie_Date;
            movie.Genre_Id = editMovie.Genre_Id;
            movie.AverageRate = editMovie.AverageRate;

            await _contextDb.SaveChangesAsync();
            return new OkObjectResult(new
            {
                status = true,
                movie
            });
        }

        public async Task<IActionResult> DeleteMovie(int id_movie)
        {
            var movie = await _contextDb.Movies.Include(x => x.Genre).FirstOrDefaultAsync(x => x.Movie_Id == id_movie);
            if (movie == null)
            {
                return new NotFoundResult();
            }
            _contextDb.Remove(movie);
            await _contextDb.SaveChangesAsync();
            return new OkObjectResult(new {
                status = true });

        }
    }
}
