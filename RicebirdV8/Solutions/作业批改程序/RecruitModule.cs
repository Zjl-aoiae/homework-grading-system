// 全局引用，在此方添加的引用都不需要在其他地方重新引用
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.DependencyInjection;
global using System.ComponentModel.DataAnnotations;
global using System.ComponentModel.DataAnnotations.Schema;
global using System.Text.Json.Serialization;
global using Ricebird.Framework;
global using Ricebird.Framework.Clients;
global using Ricebird.Framework.Configurations;
global using Ricebird.Framework.Database;
global using Ricebird.Framework.DataValidator;
global using Ricebird.Framework.Database.Searcher;
global using Ricebird.Framework.FileStorage;
global using Ricebird.Framework.Organizations;
global using Ricebird.Framework.Security;
global using Ricebird.Framework.TaskService;

// 本项目内引用
global using static Ricebird.Recruit.RecruitModule;

namespace Ricebird.Recruit
{
    public class RecruitModule : WebModule
    {
        /// <summary>
        /// 模块名称，同类名即可
        /// </summary>
        public override string Name => "Ricebird.Recruit";

        /// <summary>
        /// 模块初始化优先级，一般大于等于1400即可
        /// </summary>
        public override int Priority => 1400;

        /// <summary>
        /// 显示到前端的名称
        /// </summary>
        public override string DisplayName => MODULE_NAME;

        public override void Register(IServiceCollection services)
        {
            // 注册服务，没有则放空
        }

        public override void Use(WebApplication app)
        {
            // 应用程序启动时运行一次的代码，没有则放空
        }

        /// <summary>
        /// 模块的中文名
        /// </summary>
        public const string MODULE_NAME = "招募模块";
    }
}