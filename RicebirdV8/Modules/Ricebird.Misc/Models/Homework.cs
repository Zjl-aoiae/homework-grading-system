using Ricebird.Framework.Database;
using Ricebird.Framework.DataValidator;
using System.ComponentModel.DataAnnotations;


namespace Ricebird.Homework.Models
{
    public class Homework : ValidateEntity
    {
        #region 数据库字段

        /// <summary>
        /// 作业id
        /// </summary>
        ///public int Id { get; set; }

        /// <summary>
        /// 作业名称
        /// </summary>
        public string HomeworkName { get; set; }

        /// <summary>
        /// 作业创建时间
        /// </summary>
        public DateTime CreatedOn {  get; set; }

        /// <summary>
        /// 作业开始时间
        /// </summary>
        public DateTime StartTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 作业结束时间
        /// </summary>
        public DateTime EndTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 课程名称
        /// </summary>
        [StringLength(50)]
        public string CourseName { get; set; } = string.Empty;

        /// <summary>
        /// 已提交数量
        /// </summary>
        public int SubmitNum { get; set; } = 0;

        #endregion
        #region 非数据库字段
        // 可根据需要添加计算属性或后备字段
        #endregion
        public override FluentValidator BuildValidator()
        {
            var fluent = new FluentValidator<Homework>();
            fluent.AutoRulesByAttributes(); // 自动验证属性标注的规则

            // 必填字段验证
            fluent.RuleFor(e => e.HomeworkName).Required("必须填写作业名称");
            fluent.RuleFor(e => e.CourseName).Required("必须填写课程名称");
            fluent.RuleFor(e => e.StartTime).Required("必须指定作业开始时间");
            fluent.RuleFor(e => e.EndTime).Required("必须指定作业结束时间");

            // 时间逻辑验证（结束时间需晚于开始时间）
            fluent.RuleFor(e => e.EndTime).Should((c, r, o) =>
            {
                if (o.EndTime <= o.StartTime)
                {
                    r.SetFailure(nameof(EndTime), "结束时间必须晚于开始时间");
                }
            });

            return fluent;
        }
    }
}

