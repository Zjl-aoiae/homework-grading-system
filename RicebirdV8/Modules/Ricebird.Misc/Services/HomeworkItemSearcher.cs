using Ricebird.Framework.Database.Searcher;
using Ricebird.Homework.Models;
using Ricebird.Homework.Models.Repositories;
namespace Ricebird.Homework.Services
{
    public record HomeworkItemSearchResult(
            Guid id,
            string HomeworkName,
            string SubmitterName,
            string ClassName,
            DateTime SubmitTime,
            int RevisionCount,
            double Score,
            string Content,
            string TeacherComment
            );


    public class HomeworkItemSearcher(HomeworkItemRepository repo) : AbstractPaginationSearcher<HomeworkItemSearchResult>
    {
        // 搜索字段区域
        #region 搜索字段
        public string HomeworkName { get; set; } = string.Empty;
        public string SubmitterName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public DateTime SubmitTime { get; set; }= new DateTime(1990,1,1);
        public double Score { get; set; }
        #endregion
        public override IQueryable<HomeworkItemSearchResult> BuildQuery()
        {
            IQueryable<HomeworkItem> query = repo.DbSet;
            // 添加搜索条件
            if(string.IsNullOrEmpty(HomeworkName))
                Console.WriteLine("empty");
            query = query.WhereIf(!string.IsNullOrEmpty(HomeworkName),
                                 e => e.HomeworkName==HomeworkName);

            query = query.WhereIf(!string.IsNullOrEmpty(SubmitterName),
                                 e => e.SubmitterName==SubmitterName);

            query = query.WhereIf(!string.IsNullOrEmpty(ClassName),
                                 e => e.ClassName==ClassName);

            query = query.WhereIf(Score >= 0, 
                         e => e.Score >= Score);
            // 排序并投影到搜索结果类型
            var finalQuery = query
                .OrderByDescending(e => e.SubmitTime)  // 按提交时间降序排列
        .Select(e => new HomeworkItemSearchResult(
            e.ID,
            e.HomeworkName,
            e.SubmitterName,
            e.ClassName,
            e.SubmitTime,
            e.RevisionCount,
            e.Score,
            e.Content,
            e.TeacherComment
        ));
            return finalQuery;
        }
    }
}