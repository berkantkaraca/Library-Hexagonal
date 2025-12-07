using Library.Domain.Entities;
using Library.Domain.SecondaryPorts;
using Library.Persistence.ContextClasses;

namespace Library.Persistence.RepositoryConcretes
{
    public class TagRepository(MyContext context) : BaseRepository<Tag>(context), ITagRepository
    {

    }
}
