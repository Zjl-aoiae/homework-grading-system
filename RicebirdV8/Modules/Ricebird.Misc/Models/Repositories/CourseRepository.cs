using Ricebird.Framework.Database;

namespace Ricebird.Homework.Models.Repositories
{
    public class CourseRepository(RicebirdContext ctx, IServiceProvider scoped)
        : RepositoryBase<Course>(ctx, scoped)
    {
    }
}
