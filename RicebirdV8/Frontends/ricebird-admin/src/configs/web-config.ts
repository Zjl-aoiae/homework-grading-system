// 此文件在app.ts前初始化，不允许使用app.ts，axios.js
export interface WebConfig {
    name: string,
    requestKey: string,
}

const webConfig : WebConfig = {
    name: "中小学AI作业批改系统",
    requestKey: "access_token",
}

export default webConfig;