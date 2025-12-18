using Ricebird.Framework.Database.Searcher;
using Ricebird.Homework.Models;
using Ricebird.Homework.Models.Repositories;
namespace Ricebird.Homework.Services
{
    public record HomeworkItemSearchResult(
            string id,
            string HomeworkName,
            string SubmitterName,
            string ClassName,
            DateTime submitTime,
            int revisionCount,
            double score
            );


    public class HomeworkItemSearcher(HomeworkItemRepository repo) : AbstractPaginationSearcher<HomeworkItemSearchResult>
    {
        // 搜索字段区域
        #region 搜索字段
        public string homewoekName { get; set; } = string.Empty;
        public string submitterName { get; set; } = string.Empty;
        public string className { get; set; } = string.Empty;
        public DateTime? submitTime { get; set; }
        public double score { get; set; }
        #endregion
        public override IQueryable<HomeworkItemSearchResult> BuildQuery()
        {
            IQueryable<HomeworkItem> query = repo.DbSet;
            // 添加搜索条件
            query = query.WhereIf(!string.IsNullOrEmpty(homewoekName),
                                 e => e.HomeworkName.Contains(homewoekName));

            query = query.WhereIf(!string.IsNullOrEmpty(submitterName),
                                 e => e.SubmitterName.Contains(submitterName));

            query = query.WhereIf(!string.IsNullOrEmpty(className),
                                 e => e.SubmitterName.Contains(className));

            query = query.WhereIf(submitTime.HasValue,
                                 e => e.SubmitTime.Date == submitTime.Value.Date);

            query = query.WhereIf(score >= 0, 
                         e => e.Score == score);
            // 排序并投影到搜索结果类型
            var finalQuery = query
                .OrderByDescending(e => e.SubmitTime)  // 按提交时间降序排列
        .Select(e => new HomeworkItemSearchResult(
            e.id,
            e.HomeworkName,
            e.SubmitterName,
            e.ClassName,
            e.SubmitTime,
            e.RevisionCount,
            e.Score
        ));
            return finalQuery;
        }
    }
}