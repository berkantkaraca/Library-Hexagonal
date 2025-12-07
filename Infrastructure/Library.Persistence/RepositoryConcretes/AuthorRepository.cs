using Library.Domain.Entities;
using Library.Domain.SecondaryPorts;
using Library.Persistence.ContextClasses;

namespace Library.Persistence.RepositoryConcretes
{
    public class AuthorRepository(MyContext context) : BaseRepository<Author>(context), IAuthorRepository
    {

    }
}
