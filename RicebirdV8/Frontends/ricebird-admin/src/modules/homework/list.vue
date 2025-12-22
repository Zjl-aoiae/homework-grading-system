<template>
<div id="homework-list" class="tab-page-container">
    <a-tabs>
        <template #leftExtra>
            <div class="page-title-area">
                作业列表
            </div>
        </template>
        <template #rightExtra>
            <div style="display:flex; align-items:center; gap:8px;">
                <a-button type="primary" @click="editItem(app.GUID_EMPTY)" v-if="app.succeed('保存作业')"><a-icon icon="plus-outlined" /> 添加作业</a-button>
            </div>
        </template>
    </a-tabs>
    <div style="padding:8px 16px; background:#fafafa; border-bottom:1px solid #f0f0f0;">
        当前 courseId: <strong>{{ route.query.courseId || '-' }}</strong>
    </div>
     <div class="page-pane no-padding-bottom">
        <a-space class="searcher-area">
            <a-input placeholder="请输入作业名称" class="searcher" v-model:value="params.Name"></a-input> 
            <a-button type="primary">搜索</a-button>
            <a-button type="primary" @click="editItem(app.GUID_EMPTY)" v-if="app.succeed('保存作业')"><a-icon icon="plus-outlined" /> 添加作业</a-button>
        </a-space>
        <a-table class="table-area" :columns="columns" :pagination="false"  :data-source="dataSource">
            <template #headerCell="{ column }">
                <template v-if="column.key === 'operation'">
                    <span>
                        <a-button type="link" size="small" @click="refreshPage">
                            <sync-outlined /> 刷新
                        </a-button>
                    </span>
                </template>
            </template>
            <template #bodyCell="{ column, text, record }">
                    <template v-if="column.dataIndex === 'ID'">
                        <span class="a-link" @click="openSummit(record.ID)">{{ record.ID }}</span>
                    </template>
                    <template v-if="column.dataIndex === 'Name'">
                        <span class="a-link" @click="openSummit(record.ID)">{{ record.Name }}</span>
                    </template>
                    <template v-if="column.key === 'operation'">
                        <span class="a-btn" v-if="app.succeed('保存菜单')" @click="editItem(record.ID)">[编辑]</span>
                        <span class="a-btn" v-if="app.succeed('删除菜单')" @click="removeItem(record.ID)">[删除]</span>
                    </template>
            </template>
        </a-table>
        <editHomework ref="editorRef" />
     </div>
</div>
</template>

<script setup>
    import axios from '@/axios'
    import app from '@/app'
    import { SyncOutlined } from '@ant-design/icons-vue'
    import { message } from 'ant-design-vue'
    import editHomework from './edit-homework/edit-homework.vue';
    import { ref, reactive, onMounted } from 'vue'
    import { useRoute, useRouter } from 'vue-router'

    const dataSource = ref([
        { ID: "C-1001", Name: "作业1", CreateTime: "2023-01-01", AuthorizeLevel: "授权等级" }
    ]);
    // 本地示例数据，按课程 ID 映射（用于演示和离线测试）
    const sampleHomeworks = {
        'C-1001': [
            { ID: 'H-1001-1', Name: '作业 A（C-1001）', CreateTime: '2024-03-01', CourseName: '课程 C-1001', SubmitCount: 3 },
            { ID: 'H-1001-2', Name: '作业 B（C-1001）', CreateTime: '2024-04-01', CourseName: '课程 C-1001', SubmitCount: 1 }
        ],
        'C-1002': [
            { ID: 'H-1002-1', Name: '作业 A（C-1002）', CreateTime: '2024-02-20', CourseName: '课程 C-1002', SubmitCount: 0 }
        ],
        'C-2001': [
            { ID: 'H-2001-1', Name: '作业 A（C-2001）', CreateTime: '2023-12-15', CourseName: '课程 C-2001', SubmitCount: 5 }
        ]
    }
    const params = reactive({
        Name: "",
        Code: "",
        page:1,
        pageSize: 99999
    });
    const route = useRoute()
    const router = useRouter()
    const apiFailedShown = ref(false)
    console.log('homework list mounted, route.query.courseId =', route.query.courseId)
// 加载作业列表数据
async function load () {
    try {
        let msg = await axios.get('/homework/list', params);
        // 兼容不同后端返回格式：优先使用 msg.data 或 msg.data.list，否则使用 msg 本身
        if (msg) {
            const list = msg.data?.list || msg.data || msg
            if (Array.isArray(list)) {
                dataSource.value = list
                return
            }
            // 非数组返回视为异常，抛出以触发回退并显示错误
            throw new Error('后端返回数据格式异常')
        }
        throw new Error('后端未返回预期数据')
    } catch (err) {
        // 显示一次性错误提示并记录到控制台
        if (!apiFailedShown.value) {
            message.error('无法连接到后端 API，已切换到本地示例数据')
            console.error('homework list API error:', err)
            apiFailedShown.value = true
        }

        // 回退逻辑：如果存在 courseId（来自 params.Code 或 route.query），使用本地示例数据
        const courseId = params.Code || route.query?.courseId
        if (courseId && sampleHomeworks[courseId]) {
            dataSource.value = sampleHomeworks[courseId]
        } else {
            // 否则保留已有示例或清空
            dataSource.value = dataSource.value || []
        }
    }
}

function openSummit(homeworkId) {
    if (!homeworkId) return
    router.push({ name: 'homework-summit-list', query: { homeworkId } })
}

function refreshPage() {
    window.location.reload()
}
    const columns = ref([
    {
        title: "作业ID",
        dataIndex: "ID",
        width: 100,
    },
    {
        title: "作业名称",
        dataIndex: "Name",
        width: 200,
    },
    {
        title: "创建时间",
        dataIndex: "CreateTime",
        key: "CreateTime",
        width: 200,
    },
    {
        title: "作业开始时间",
        dataIndex: "StartTime",
        key: "StartTime",
        width: 200,
    },
    {
        title: "作业结束时间",
        dataIndex: "EndTime",
        key: "EndTime",
        width: 200,
    },
    {
        title: "课程名称",
        dataIndex: "CourseName",
        key: "CourseName",
        width: 200,
    },
    {
        title: "已提交数量",
        dataIndex: "SubmitCount",
        key: "SubmitCount",
        width: 200,
    },
    {
        title: "操作",
        dataIndex: "operation",
        key: "operation",
        width: 200,
    },
]);

async function removeItem(id) {
    let confirm = await app.modals.removeConfirm("是否要删除此项，该操作无法还原。");
    if (!confirm) return;
    let msg = await axios.post("/api/menu/RemoveMenu", { id });
    if (!msg.success) {
        message.error(msg.msg);
    } else {
        message.success("成功删除");
    }
    load();
}

    const editorRef = ref();
async function editItem (userId) {
    if (!editorRef.value || !editorRef.value.showModal) return;
    await editorRef.value.showModal(userId);
    await load();
}

onMounted(() => {
    if (route && route.query && route.query.courseId) {
        params.Code = route.query.courseId
    }
    load()
})
</script>

<style>
.a-link {
    cursor: pointer;
    color: #1890ff;
}

.a-link:hover {
    color: #40a9ff;
}
</style>