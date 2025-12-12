namespace Ricebird.Homework.Services
{
    public record RecruitSearchResult(
            string HomworkName,
            DateTime Starttime,
            DateTime Endtime,
            int SubmitNum
            );
    public class HomeworkSearcher
    {
        #region 搜索字段
        /// <summary>
        /// 作业名称
        /// </summary>
        public string HomeworkName { get; set; } = string.Empty;
        /// <summary>
        /// 开始时间-起始范围
        /// </summary>
        public DateTime? StartTime{ get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? EndTime{ get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        #endregion

    }
}
