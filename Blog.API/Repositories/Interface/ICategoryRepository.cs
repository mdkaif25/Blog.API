using Blog.API.Models.Domain;

namespace Blog.API.Repositories.Interface
{
    public interface ICategoryRepository
    {
        Task<Category> CreateAsync(Category category);
        Task<IEnumerable<Category>> GetAllAsync();

        Task<Category?> getCategoryById(Guid Id);

        Task<Category?> UpdateAsync(Category category);

        Task<Category?> DeleteCategoryById(Guid Id);
    }
}
