using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ricebird.Framework;
using Ricebird.Framework.Database;
using Ricebird.Framework.Security;
using Ricebird.Homework.Models.Repositories;
using Ricebird.Homework.Services;

namespace Ricebird.Homework.Controllers
{
    [Route("~/api/homework/[action]"), ApiGroup("作业管理")]
    public class HomeworkApiController(HomeworkRepository repo) : ApiController
    {
        #region 数据库基本操作
        /// <summary>
        /// 查询列表接口
        /// </summary>
        /// <returns></returns>
        public ActionResult GetHomeworkList()
        {
            var searcher = Client.FillResolveObject<HomeworkSearcher>();
            var (totalRow, page, pageSize, data) = searcher.BuildPaginationData();
            return Ok(new
            {
                success = true,
                msg = "",
                totalRow,
                page, pageSize, data
            });
        }
        /// <summary>
        /// 查询单个实体接口
        /// </summary>
        /// <returns></returns>
        public ActionResult GetHomework()
        {
            Guid id = Get(nameof(id), Guid.Empty);

            var entity = repo.DbSet.FirstOrDefault(e => e.ID == id);
            if (entity == null)
            {
                return Fail("找不到ID对应的作业");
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
        public ActionResult SaveHomework()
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
        public ActionResult RemoveHomework()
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
