using Ricebird.Framework.Database;

namespace Ricebird.Homework.Models.Repositories
{
    public class LessonRepository(RicebirdContext ctx, IServiceProvider scoped)
        : RepositoryBase<Lesson>(ctx, scoped)
    {
    }
}
