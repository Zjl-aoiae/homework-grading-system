using Ricebird.Framework.Database.Searcher;
using Ricebird.Homework.Models;
using Ricebird.Homework.Models.Repositories;

namespace Ricebird.Homework.Services
{
  
    public record LessonSearchResult(
        string lessonId,
        string name,
        string teacher,
        DateTime createdOn
        );


    public class LessonSearcher(LessonRepository repo) : AbstractPaginationSearcher<LessonSearchResult>
    {
        // 搜索字段区域
        #region 搜索字段
        public string name {  get; set; }=string.Empty;
        public string teacher { get; set; } =string.Empty;
        public DateTime? createdOn { get; set; }
        #endregion
        public override IQueryable<LessonSearchResult> BuildQuery()
        {
            IQueryable<Lesson> query = repo.DbSet;
            // 应用搜索条件
            query = query.WhereIf(!string.IsNullOrEmpty(name), e => e.LessonName.Contains(name));
            query = query.WhereIf(!string.IsNullOrEmpty(teacher), e => e.Teacher.Contains(teacher));
            query =query.WhereIf(createdOn.HasValue,e=>e.CreatedOn==createdOn);
            // 必须排序后才能分页
            var finalQuery = query
                .OrderByDescending(e => e.CreatedOn) // 建议按创建时间降序，可根据实际需求调整
                .Select(e => new LessonSearchResult(
            e.LessonId, 
            e.LessonName, 
            e.Teacher,
            e.CreatedOn
            ));
        
            return finalQuery;
        }
    }
}
