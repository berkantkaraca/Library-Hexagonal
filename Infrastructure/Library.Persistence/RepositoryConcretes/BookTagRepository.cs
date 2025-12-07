using Library.Domain.Entities;
using Library.Domain.SecondaryPorts;
using Library.Persistence.ContextClasses;

namespace Library.Persistence.RepositoryConcretes
{
    public class BookTagRepository(MyContext context) : BaseRepository<BookTag>(context), IBookTagRepository
    {

    }
}
