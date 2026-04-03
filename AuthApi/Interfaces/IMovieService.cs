using AuthApi.Requests;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Interfaces
{
    public interface IMovieService
    {
        Task<IActionResult> GetAllMovie();
        Task<IActionResult> GetMovieById(int id);
        Task<IActionResult> AddMovie(CreateNewMovie movie);
        Task<IActionResult> EditMovie(EditMovie movie);
        Task<IActionResult> DeleteMovie(int id);
    }
}
