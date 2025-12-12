using Ricebird.Framework.Database.Searcher;
using Ricebird.Homework.Models.Repositories;
namespace Ricebird.Homework.Services
{
    public record HomeWorkSearchResult(
            int id,
            string HomworkName,
            DateTime Starttime,
            DateTime Endtime,
            int SubmitNum
            );


    public class HomeworkSearcher(HomeworkRepository repo) : AbstractPaginationSearcher<HomeWorkSearchResult>
    {
        // 搜索字段区域
        #region 搜索字段
        public string HomeworkName { get; set; } = string.Empty;
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        #endregion
        public override IQueryable<HomeWorkSearchResult> BuildQuery()
        {
            IQueryable<> query = repo.DbSet;
            // 添加条件
            if (!string.IsNullOrEmpty(HomeworkName))
            {
                query = query.Where(e => e.HomeworkName.Contains(HomeworkName));
            }
            if (StartTime.HasValue)
            {
                query = query.Where(e => e.StartTime == StartTime.Value);
            }
            if (EndTime.HasValue)
            {
                query = query.Where(e => e.EndTime == EndTime.Value);
            }
            // 排序
            var finalQuery = query
                .OrderByDescending(e => e.CreatedOn)
                .Select(e => new HomeWorkSearchResult(
                    e.id,
                    e.HomeworkName,
                    e.StartTime,
                    e.EndTime,
                    e.SubmidNum
                );
            // 投影
            return finalQuery;
        }
    }
}