// 此文件在app.ts前初始化，不允许使用app.ts，axios.js 
import MenuItem from '@/routers/MenuItem'

const dashboard = "/manage/courses/list"
const login = '/authen/login';

// 所有layout 都必须延迟调用
const BasicLayout = () => import('@layouts/V4Layout.vue'); // BasicLayout
const LoginLayout = () => import('@layouts/LoginLayout.vue');

const modules : MenuItem[] = [];

const schedules : MenuItem[] = [
    {
        display: "任务管理",
        icon: "calendar-outlined", // 修正建议：通常任务用 calendar
        name: "schedule-base",
        component: BasicLayout,
        manual: true,
        children: [
            {
                display: "我的任务",
                name: "my-schedule",
                path: "/manage/schedules",
                allAccesss: true,
                component: () =>import(/* webpackChunkName: "cores" */"@vc/schedules/index.vue"),
            }
        ]
    }
];

const cms: MenuItem = {
    display: "内容管理",
    path: "/manage/cms",
    icon: "pic-left-outlined",
    name: "cms-manager",
    component: BasicLayout,
    
    children: [
        {
            display: "栏目管理",
            path: "/manage/cms/categories",

            name: "cms-categories",
            component: () =>
                import(/* webpackChunkName: "cores" */ "@vc/cms/Categories/index.vue"),
        },
        {
            display: "内容管理",
            path: "/manage/cms/content",

            name: "cms-content",
            component: () =>
                import(/* webpackChunkName: "cores" */ "@vc/cms/Contents/index.vue"),
        },
        {
            display: "内容详细",
            path: "/manage/cms/content-detail",
            as: "/manage/cms/content",
            manual: true,

            name: "cms-detail",
            component: () =>
                import(/* webpackChunkName: "cores" */ "@vc/cms/Contents/edit-content.vue"),
        }
    ]
};

const security : Array<MenuItem> = [
    {
        display: "组织机构",
        icon: "idcard-outlined",
        name: "security-modules",
        component: BasicLayout,
        children: [
            {
                display: "用户管理",
                path: "/manage/security/users",
                name: "user-manager",
                component: () =>
                    import(/* webpackChunkName: "cores" */ "@vc/security/organizations/users/index.vue"),
            },
            {
                display: "部门管理",
                path: "/manage/security/departs",
                name: "depart-manager",
                component: () =>
                    import(/* webpackChunkName: "cores" */ "@vc/security/organizations/departs/index.vue"),
            },
            {
                display: "组织关系管理",
                path: "/manage/security/relationships",
                name: "relationship-manager",
                component: () =>
                    import(/* webpackChunkName: "cores" */ "@vc/security/organizations/relationships/index.vue"),
            },
        ],
    },
];

const configurations: Array<MenuItem> = [
    {
        display: "系统配置",
        icon: "setting-outlined",
        name: "configurations",
        component: BasicLayout,
        children: [
            {
                display: "角色管理",
                path: "/manage/security/roles",
                name: "role-schema-manager",
                component: () =>
                    import(/* webpackChunkName: "cores" */ "@vc/security/roleSchemas/index.vue"),
            },
            {
                display: "菜单管理",
                path: "/manage/security/menus",
                name: "menu-manager",
                component: () =>
                    import(/* webpackChunkName: "cores" */ "@vc/security/menus/index.vue"),
            },
            {
                display: "数据字典管理",
                name: "data-dictionary",
                path: "/manage/config/dict",
                component: () =>
                    import(/* webpackChunkName: "cores" */ "@vc/configurations/data-dictionary/index.vue"),
            },
            {
                display: "系统功能列表",
                name: "api-list",
                path: "/manage/security/func-list",
                component: () =>
                    import(/* webpackChunkName: "cores" */ "@vc/security/apis/index.vue"),
            },
        ]
    }
];

const logins : Array<MenuItem> = [
    {
        display: "登录与注册",
        icon: "login-outlined",
        name: "login-base",
        component: LoginLayout,
        manual: true,
        children: [
            {
                display: "着陆页",
                name: "landing-page",
                path: "/",
                component: () =>
                    import(/* webpackChunkName: "authen" */ "@vc/login/login.vue"),
            },
            {
                display: "登录页",
                name: "login",
                path: "/authen/login",
                component: () =>
                    import(
            /* webpackChunkName: "authen"*/  import.meta.env.MODE === "production" 
                            ? "@vc/login/login.vue"
                            : "@vc/login/login-development.vue"
                    ),
            }
        ]
    }
];

const homework : Array<MenuItem> = [
    {
        display: "作业批改",
        icon: "edit-outlined", // 建议图标
        name: "Homework",
        component: BasicLayout,
        manual: true,
        children: [
            {
                display: "作业列表",
                path: "/manage/homework/list",
                name: "homework-list",
                component: () =>
                    import( "@vm/homework/list.vue"),
            },
            {
                display: "提交作业列表",
                path: "/manage/homework/summit-list",
                name: "homework-summit-list",
                component: () =>
                    import( "@vm/homework/summit_list.vue"),
            },
            {
                display: "布置作业",
                path: "/manage/homework/create",
                name: "homework-create",
                component: () =>
                    import( "@vm/homework/create.vue"),
            },
            {
                display: "管理作业",
                path: "/manage/homework/manage",
                name: "homework-manage",
                component: () =>
                    import( "@vm/homework/manage.vue"),
            },
            // {
            //     display: "批改作业",
            //     path: "/manage/homework/grading-workspace",
            //     name: "homework-grading-workspace",
            //     component: () =>
            //         import( "@vm/homework/grading-workspace.vue"),
            // },
            {
                display: "提交作业列表（学生）",
                path: "/manage/homework/summit_list_student",
                name: "homework-summit_list_student",
                component: () =>
                    import( "@vm/homework/summit_list_student.vue"),
            },
            {
                display: "提交作业",
                path: "/manage/homework/summit",
                name: "homework-summit",
                component: () =>
                    import( "@vm/homework/summit.vue"),
            },
            {
                display: "作业列表(学生)",
                path: "/manage/homework/list_student",
                name: "homework-list_student",
                component: () =>
                    import( "@vm/homework/list_student.vue"),
            },
        ]
    }
];

const _class : Array<MenuItem> = [
    {
        display: "班级",
        icon: "setting-outlined",
        name: "ClassManage",
        component: BasicLayout,
        manual: true,
        children: [
            {
                display: "班级管理",
                path: "/manage/homework/list",
                name: "homework-list",
                component: () =>
                    import( "@vm/homework/list.vue"),
            },
        ]
    }
];
// // --- 新增：学生管理模块 ---
// const students : Array<MenuItem> = [
//     {
//         display: "学生管理",
//         icon: "user-outlined",
//         name: "student-management",
//         component: BasicLayout,
//         manual: true,
//         children: [
//             {
//                 display: "学生列表",
//                 path: "/manage/students/list",
//                 name: "student-list",
//                 component: () =>
//                     import("@vm/student/list.vue"),
//             },
//         ]
//     }
// ];

// // 教师管理模块
// const teachers : Array<MenuItem> = [
//     {
//         display: "教师管理",
//         icon: "user-outlined",
//         name: "TeacherManage",
//         component: BasicLayout,
//         manual: true,
//         children: [
//             {
//                 display: "教师列表",
//                 path: "/manage/teacher/list",
//                 name: "teacher-list",
//                 component: () =>
//                     import("@vm/teacher/list.vue"),
//             },
//         ]
//     }
// ];

// // --- 新增:家长管理模块 ---
// const parents : Array<MenuItem> = [
//     {
//         display: "家长管理",
//         icon: "team-outlined",
//         name: "ParentManage",
//         component: BasicLayout,
//         manual: true,
//         children: [
//             {
//                 display: "家长列表",
//                 path: "/manage/parents/list",
//                 name: "parent-list",
//                 component: () =>
//                     import("@vm/parent/list.vue"),
//             },
//         ]
//     }
// ];
const courses: Array<MenuItem> = [
    {
        display: "课程管理",
        icon: "book-outlined",
        name: "course-manage",
        component: BasicLayout,
        manual: true,
        children: [
            {
                display: "课程列表",
                path: "/manage/courses/list",
                name: "course-list",
                component: () =>
                    import("@vm/courses/list.vue"),
            },
        ]
    }
];

// 导出所有模块
export default [ 
    ...modules, 
    ...security, 
    ...configurations, 
    ...schedules, 
    ...logins, 
    cms, 
    ...homework, 
    ...courses,
    
];

export {
    dashboard,
    login
}