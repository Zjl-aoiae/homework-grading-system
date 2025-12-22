<template>
    <div id="homework-summit-list" class="tab-page-container">
        <a-tabs>
            <template #leftExtra>
                <div class="page-title-area">
                    提交作业
                </div>
            </template>
        </a-tabs>
        <div style="padding:8px 16px; background:#fafafa; border-bottom:1px solid #f0f0f0;">
            当前 homeworkId: <strong>{{ route.query.homeworkId || '-' }}</strong>
        </div>
    <div class="page-pane no-padding-bottom">
        <a-space class="searcher-area">
            <a-input placeholder="请输入作业名称" class="searcher" v-model:value="params.Name"></a-input> 
            <a-button type="primary">搜索</a-button>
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
                    <template v-if="column.key === 'operation'">
                        <span class="a-btn" v-if="app.succeed('保存菜单')" @click="editItem(record.ID)">[修改得分]</span>
                    </template>
                </template>
        </a-table>
     </div>
    <!-- 编辑得分模态 -->
    <a-modal v-model:open="scoreModalOpen" title="修改得分" :okText="'保存'" :cancelText="'取消'" @ok="saveScore" :confirmLoading="savingScore">
        <div style="padding: 8px 0">
            <a-form-item label="得分">
                <a-input-number v-model:value="scoreValue" :min="0" :max="100" style="width:100%" />
            </a-form-item>
        </div>
    </a-modal>
    </div>
</template>
<script setup>
    import axios from '@/axios'
    import { ref, reactive, onMounted } from 'vue'
    import { useRoute } from 'vue-router'
    import app from '@/app'
    import { message } from 'ant-design-vue'
    const route = useRoute()

    // 提交列表数据源（默认空，后面会回退到 sampleSubmissions）
    const dataSource = ref([])
    const params = reactive({
        Name: "",
        Code: "",
        HomeworkId: "",
        page:1,
        pageSize: 99999
    });

    // 本地示例提交数据，按 homeworkId 映射
    const sampleSubmissions = {
        'H-1001-1': [
            { ID: 'S-1001-1', Homework_Name: '作业 A（C-1001）', SubmitterName: '学生甲', ClassName: '班级1', SubmitTime: '2024-03-02 10:00', RevisionCount: 1, Score: 85 },
            { ID: 'S-1001-2', Homework_Name: '作业 A（C-1001）', SubmitterName: '学生乙', ClassName: '班级2', SubmitTime: '2024-03-03 12:30', RevisionCount: 2, Score: 90 }
        ],
        'H-1001-2': [
            { ID: 'S-1001-3', Homework_Name: '作业 B（C-1001）', SubmitterName: '学生丙', ClassName: '班级1', SubmitTime: '2024-04-02 09:20', RevisionCount: 0, Score: null }
        ],
        'H-1002-1': [
            { ID: 'S-1002-1', Homework_Name: '作业 A（C-1002）', SubmitterName: '学生丁', ClassName: '班级3', SubmitTime: '2024-02-21 15:00', RevisionCount: 1, Score: 75 }
        ]
    }

function refreshPage() {
    window.location.reload()
}

    // 加载提交列表数据，若后端不可用则根据 route.query.homeworkId 回退到 sampleSubmissions
    const apiFailedShown = ref(false)
    async function load () {
        try {
            const msg = await axios.get('/homework/submissions', params)
            if (msg) {
                const list = msg.data?.list || msg.data || msg
                if (Array.isArray(list)) {
                    dataSource.value = list
                    return
                }
                // 非数组视为异常，抛出以触发回退
                throw new Error('后端返回格式异常')
            }
            throw new Error('后端未返回预期数据')
        } catch (err) {
            if (!apiFailedShown.value) {
                message.error('无法连接到后端 API（提交列表），已切换到本地示例数据')
                console.error('homework summit_list API error:', err)
                apiFailedShown.value = true
            }
        }

        // 回退：如果提供了 homeworkId 查询参数，则尝试用映射的示例数据
        const hwId = route.query?.homeworkId
        if (hwId && sampleSubmissions[hwId]) {
            dataSource.value = sampleSubmissions[hwId]
            return
        }

        // 否则保留空列表
        dataSource.value = []
    }
    
    // 编辑得分相关状态
    const scoreModalOpen = ref(false)
    const editingId = ref("")
    const scoreValue = ref(0)
    const savingScore = ref(false)
    const   SCORE_SAVE_API = '/homework/score' // 如需调整，请修改此处

    function editItem(id) {
        // 找到记录并打开 modal
        const rec = dataSource.value.find(r => r.ID === id)
        editingId.value = id
        scoreValue.value = (rec && (rec.Score !== undefined)) ? rec.Score : 0
        scoreModalOpen.value = true
    }

    async function saveScore() {
        try {
            savingScore.value = true
            const payload = { ID: editingId.value, Score: scoreValue.value }
            const res = await axios.post(SCORE_SAVE_API, payload)
            savingScore.value = false
            if (!res || res.success === false) {
                message.error(res?.msg || '保存得分失败')
                return
            }
            // 更新本地表格数据
            const rec = dataSource.value.find(r => r.ID === editingId.value)
            if (rec) rec.Score = scoreValue.value
            scoreModalOpen.value = false
            message.success('得分已保存')
        } catch (e) {
            savingScore.value = false
            console.error(e)
            message.error('保存得分出错')
        }
    }
    const columns = ref([
    {
        title: "ID",
        dataIndex: "ID",
        width: 100,
    },
    {
        title: "作业名称",
        dataIndex: "Homework_Name",
        width: 285,
    },
    {
        title: "提交人",
        dataIndex: "SubmitterName",
        key: "SubmitterName",
        width: 150,
    },
    {
        title: "班级名称",
        dataIndex: "ClassName,",
        key: "ClassName,",
        width: 150,
    },        
    {
        title: "提交时间",
        dataIndex: "SubmitTime,",
        key: "SubmitTime,",
        width: 150,
    },
    {
        title: "修改次数",
        dataIndex: "RevisionCount,",
        key: "RevisionCount,",
        width: 150,
    },
    {
        title: "得分",
        dataIndex: "Score,",
        key: "Score,",
        width: 150,
    },
    {
    title: "操作",
    dataIndex: "operation",
    key: "operation",
    width: 200,
    },
    ]);

onMounted(() => {
    if (route && route.query && route.query.homeworkId) {
        params.HomeworkId = route.query.homeworkId
    }
    load()
})
</script>
<style>
</style>

<style>
.a-link {
    cursor: pointer;
    color: #1890ff;
}

.a-link:hover {
    color: #40a9ff;
}
</style>