using Ricebird.Framework.Database;
using Ricebird.Framework.DataValidator;
using System.ComponentModel.DataAnnotations;

namespace Ricebird.Homework.Models
{
    public class HomeworkItem : ValidateEntity
    {
        #region 数据库字段

        /// <summary>
        /// 提交作业的id
        /// </summary>
        //[StringLength(60)]
        //public string id { get; set; } = string.Empty;

        /// <summary>
        /// 接受作业提交的作业名称
        /// </summary>
        [StringLength(100)]
        public string HomeworkName { get; set; } = string.Empty;

        /// <summary>
        /// 提交人姓名
        /// </summary>
        [StringLength(60)]
        public string SubmitterName { get; set; } = string.Empty;

        /// <summary>
        /// 班级
        /// </summary>
        [StringLength(100)]
        public string ClassName { get; set; } = string.Empty;

        /// <summary>
        /// 提交时间
        /// </summary>
        public DateTime SubmitTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 正文内容
        /// </summary>
        [StringLength(4000)]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 修改次数
        /// </summary>
        public int RevisionCount { get; set; } = 0;

        /// <summary>
        /// 分数
        /// </summary>
        public double Score { get; set; } = 0;

        /// <summary>
        /// 教师评语
        /// </summary>
        [StringLength(1000)]
        public string TeacherComment { get; set; } = string.Empty;

        #endregion
        #region 非数据库字段
        // 可根据需要添加计算属性或后备字段
        #endregion
        public override FluentValidator BuildValidator()
        {
            var fluent = new FluentValidator<HomeworkItem>();
            fluent.AutoRulesByAttributes(); // 自动验证属性标注的规则

            // 必填字段验证
            fluent.RuleFor(e => e.SubmitterName).Required("必须填写提交人姓名");
            fluent.RuleFor(e => e.ClassName).Required("必须填写班级");
            fluent.RuleFor(e => e.HomeworkName).Required("必须填写作业名");
            fluent.RuleFor(e => e.Content).Required("必须填写正文内容");

            return fluent;
        }
    }
}
