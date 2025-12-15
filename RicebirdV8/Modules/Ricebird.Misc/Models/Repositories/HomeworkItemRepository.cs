using Ricebird.Framework.Database;

namespace Ricebird.Homework.Models.Repositories
{
    public class HomeworkItemRepository(RicebirdContext ctx, IServiceProvider scoped)
        : RepositoryBase<HomeworkItem>(ctx, scoped)
    {
    }
}
