using Ricebird.Framework.Database.Searcher;
using Ricebird.Homework.Models;
using Ricebird.Homework.Models.Repositories;

namespace Ricebird.Homework.Services
{
  
    public record CourseSearchResult(
        Guid id,
        string name,
        //string className,
        string teacher,
        DateTime createdOn
        );


    public class CourseSearcher(CourseRepository repo) : AbstractPaginationSearcher<CourseSearchResult>
    {
        // 搜索字段区域
        #region 搜索字段
        public string name {  get; set; }=string.Empty;
        public string teacher { get; set; } =string.Empty;
        //public string className { get; set; } = string.Empty;
        public DateTime createdOn { get; set; } = new DateTime(1990, 1, 1);
        #endregion
        public override IQueryable<CourseSearchResult> BuildQuery()
        {
            IQueryable<Course> query = repo.DbSet;
            // 应用搜索条件
            query = query.WhereIf(!string.IsNullOrEmpty(name), e => e.CourseName.Contains(name));
            //query = query.WhereIf(!string.IsNullOrEmpty(className), e => e.ClassName.Contains(name));
            query = query.WhereIf(!string.IsNullOrEmpty(teacher), e => e.Teacher.Contains(teacher));
            // 必须排序后才能分页
            var finalQuery = query
                .OrderByDescending(e => e.CreatedOn) // 建议按创建时间降序，可根据实际需求调整
                .Select(e => new CourseSearchResult(
            e.ID, 
            e.CourseName, 
            //e.ClassName,
            e.Teacher,
            e.CreatedOn
            ));
        
            return finalQuery;
        }
    }
}
