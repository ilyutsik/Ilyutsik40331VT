using Ilyutsik40331Labs.Domain.Entites;
using Ilyutsik40331Labs.Domain.Models;

namespace Ilyutsik40331Labs.UI.Services
{
    public interface IAuthorService
    {
        /// <summary>
        /// Получение списка всех авторов
        /// </summary>
        public Task<ResponseData<List<Author>>> GetAuthorListAsync();
    }
}
