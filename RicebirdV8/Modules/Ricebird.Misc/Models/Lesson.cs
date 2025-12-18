using Ricebird.Framework.Database;
using Ricebird.Framework.DataValidator;
using System.ComponentModel.DataAnnotations;

namespace Ricebird.Homework.Models
{
    public class Lesson : ValidateEntity
    {
        #region 数据库字段

        /// <summary>
        /// 课程名
        /// </summary>
        [StringLength(100)]
        public string LessonName { get; set; } = string.Empty;

        /// <summary>
        /// 课程 ID （业务标识符，如课程编号）
        /// </summary>
        [StringLength(50)]
        public string LessonId { get; set; } = string.Empty;

        /// <summary>
        /// 任课教师
        /// </summary>
        [StringLength(60)]
        public string Teacher { get; set; } = string.Empty;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        #endregion
        #region 非数据库字段
        // 可根据需要添加计算属性或后备字段
        #endregion
        public override FluentValidator BuildValidator()
        {
            var fluent = new FluentValidator<Lesson>();
            fluent.AutoRulesByAttributes(); // 自动验证属性标注的规则

            // 必填字段验证
            fluent.RuleFor(e => e.LessonName).Required("必须填写课程名");
            fluent.RuleFor(e => e.LessonId).Required("必须填写课程 ID");
            fluent.RuleFor(e => e.Teacher).Required("必须填写任课教师");

            return fluent;
        }
    }
}
