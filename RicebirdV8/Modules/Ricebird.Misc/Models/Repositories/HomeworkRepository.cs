using Ricebird.Framework.Database;

namespace Ricebird.Homework.Models.Repositories
{
    public class HomeworkRepository(RicebirdContext ctx, IServiceProvider scoped)
        : RepositoryBase<Homework>(ctx,scoped)
    {
    }
}
