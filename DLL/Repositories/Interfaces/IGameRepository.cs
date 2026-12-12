namespace DLL.Repositories.Interfaces
{
    public interface IGameRepository<T>
    {
        Task<List<T>?> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T?> GetByTitleAsync(string title);
        Task<bool> AddAsync(T data);
        Task<List<T?>> GetAllByGenre(string genre);
        Task<List<T?>> GetAllByAccessLevel(string accessLevel);
    }
}
