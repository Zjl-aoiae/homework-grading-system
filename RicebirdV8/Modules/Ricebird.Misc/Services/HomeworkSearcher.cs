using Ricebird.Framework.Database.Searcher;
using Ricebird.Homework.Models;
using Ricebird.Homework.Models.Repositories;
namespace Ricebird.Homework.Services
{
    public record HomeworkSearchResult(
            Guid  id,
            string HomworkName,
            DateTime Starttime,
            DateTime Endtime,
            int SubmitCount
            );


    public class HomeworkSearcher(HomeworkRepository repo) : AbstractPaginationSearcher<HomeworkSearchResult>
    {
        // 搜索字段区域
        #region 搜索字段
        public string HomeworkName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; } = new DateTime(1990, 1, 1);
        public DateTime EndTime { get; set; } = new DateTime(2099, 1, 1);
        #endregion
        public override IQueryable<HomeworkSearchResult> BuildQuery()
        {
            IQueryable<Models.Homework> query = repo.DbSet;
            // 添加条件
            if (!string.IsNullOrEmpty(HomeworkName))
            {
                query = query.Where(e => e.HomeworkName.Contains(HomeworkName));
            }
            query = query.Where(e => e.StartTime == StartTime);
            query = query.Where(e => e.EndTime == EndTime);
            // 排序
            var finalQuery = query
                .OrderByDescending(e => e.CreatedOn)
                .Select(e => new HomeworkSearchResult(
                    e.ID,
                    e.HomeworkName,
                    e.StartTime,
                    e.EndTime,
                    e.SubmitNum
                ));
            // 投影
            return finalQuery;
        }
    }
}