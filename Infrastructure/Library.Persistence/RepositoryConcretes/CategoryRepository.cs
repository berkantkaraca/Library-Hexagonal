using Library.Domain.Entities;
using Library.Domain.SecondaryPorts;
using Library.Persistence.ContextClasses;

namespace Library.Persistence.RepositoryConcretes
{
    public class CategoryRepository(MyContext context) : BaseRepository<Category>(context), ICategoryRepository
    {

    }
}
