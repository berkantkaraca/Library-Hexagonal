using Library.Domain.Entities;
using Library.Domain.SecondaryPorts;
using Library.Persistence.ContextClasses;

namespace Library.Persistence.RepositoryConcretes
{
    public class BookRepository(MyContext context) : BaseRepository<Book>(context), IBookRepository
    {

    }
}
