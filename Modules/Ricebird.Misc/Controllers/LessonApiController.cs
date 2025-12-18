using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ricebird.Framework;
using Ricebird.Framework.Security;
using Ricebird.Homework.Models.Repositories;
using Ricebird.Homework.Services;

namespace Ricebird.Homework.Controllers
{
    [Route("~/api/lesson/[action]"), ApiGroup("课程管理")]
    public class LessonApiController(LessonRepository repo) : ApiController
    {
        #region 数据库基本操作
        /// <summary>
        /// 查询列表接口
        /// </summary>
        /// <returns></returns>
        public ActionResult GetLessonItemList()
        {
            var searcher = Client.FillResolveObject<HomeworkItemSearcher>();
            var (totalRow, page, pageSize, data) = searcher.BuildPaginationData();
            return Ok(new
            {
                success = true,
                msg = "",
                totalRow,
                page,
                pageSize,
                data
            });
        }
        /// <summary>
        /// 查询单个实体接口
        /// </summary>
        /// <returns></returns>
        public ActionResult GetLessonItem()
        {
            Guid id = Get(nameof(id), Guid.Empty);

            var entity = repo.DbSet.FirstOrDefault(e => e.ID == id);
            if (entity == null)
            {
                return Fail("找不到ID对应的课程");
            }

            return Ok(new
            {
                success = true,
                msg = "",
                data = entity,
            });
        }

        /// <summary>
        /// 保存接口
        /// </summary>
        /// <returns></returns>
        public ActionResult SaveLessonItem()
        {
            string[] ignore = ["CreatedOn"];
            var (opera, entity, old) = repo.FillEntityWithOld(Client, ignore);

            var result = entity.Validate(Client);
            if (!result)
            {
                return ValidateError(result);
            }

            repo.SaveChanges();

            return Ok(new
            {
                success = true,
                msg = "",
                data = entity,
            });
        }

        /// <summary>
        /// 删除接口
        /// </summary>
        /// <returns></returns>
        public ActionResult RemoveLessonItem()
        {
            Guid id = Get(nameof(id), Guid.Empty);

            var entity = repo.DbSet.FirstOrDefault(e => e.ID == id);
            if (entity == null) return Ok();

            repo.DbSet.Where(e => e.ID == id).ExecuteDelete();
            return Ok();
        }
        #endregion
    }
}
