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
            当前 HomeworkItemId: <strong>{{ route.query.HomeworkItemId || '-' }}</strong>
        </div>
        <div class="page-pane no-padding-bottom">
            <a-space class="searcher-area">
                <a-input placeholder="请输入作业名" class="searcher" v-model:value="params.HomeworkName"></a-input> 
                <a-input placeholder="请输入提交人姓名" class="searcher" v-model:value="params.SubmitterName"></a-input> 
                <a-input placeholder="请输入分数" class="searcher" v-model:value="params.Score"></a-input>            
                <a-button type="primary" @click="load">搜索</a-button>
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
                            <span class="a-btn"  @click="goToDetail(record)">[批改]</span>
                        </template>
                    </template>
            </a-table>
        </div>
        <!-- 详情弹窗 -->
        <a-modal
            v-model:open="detailModalOpen"
            title="作业详情 - 评分工作台"
            :width="1200"  
            :maskClosable="false"  
            :footer="null"  
            destroyOnClose  
            :bodyStyle="{ height: '80vh', overflow: 'auto' }"
        >
            <!-- 嵌套 grading-workspace 组件，传递详情数据 -->
            <GradingWorkspace 
            :record="currentRecord" 
            :homework-item-id="route.query.HomeworkItemId"
            />
        </a-modal>
    </div>
</template>
<script setup>
    import axios from '@/axios'
    import { ref, reactive, onMounted } from 'vue'
    import { useRoute,} from 'vue-router'
    import app from '@/app'
    import { message } from 'ant-design-vue'
    import GradingWorkspace from './grading-workspace.vue' 

    const route = useRoute()
    // 控制详情弹窗显示/隐藏
    const detailModalOpen = ref(false)
    // 存储要传递的条目详情
    const currentRecord = ref({})

    // 提交列表数据源（默认空，后面会回退到 sampleSubmissions）
    const dataSource = ref([])
    const params = reactive({
        HomeworkName: "",
        SubmitterName: "",
        ClassName: "",
        Score:"",
        page:1,
        pageSize: 99999
    });

    // 本地示例提交数据，按 HomeworkItemId 映射
    // const sampleSubmissions = {
    //     'H-1001-1': [
    //         { ID: 'S-1001-1', Homework_Name: '作业 A（C-1001）', SubmitterName: '学生甲', ClassName: '班级1', SubmitTime: '2024-03-02 10:00', RevisionCount: 1, Score: 85 },
    //         { ID: 'S-1001-2', Homework_Name: '作业 A（C-1001）', SubmitterName: '学生乙', ClassName: '班级2', SubmitTime: '2024-03-03 12:30', RevisionCount: 2, Score: 90 }
    //     ],
    //     'H-1001-2': [
    //         { ID: 'S-1001-3', Homework_Name: '作业 B（C-1001）', SubmitterName: '学生丙', ClassName: '班级1', SubmitTime: '2024-04-02 09:20', RevisionCount: 0, Score: null }
    //     ],
    //     'H-1002-1': [
    //         { ID: 'S-1002-1', Homework_Name: '作业 A（C-1002）', SubmitterName: '学生丁', ClassName: '班级3', SubmitTime: '2024-02-21 15:00', RevisionCount: 1, Score: 75 }
    //     ]
    // }

function refreshPage() {
    window.location.reload()
}

    // 加载提交列表数据，若后端不可用则根据 route.query.HomeworkItemId 回退到 sampleSubmissions
    const apiFailedShown = ref(false)
    async function load () {
        try {
            // 构建请求参数 - 只传有值的参数
            const queryParams = {}
            if (params.HomeworkName)queryParams.HomeworkName = params.HomeworkName
            if (route.query.HomeworkName) {
                queryParams.HomeworkName = route.query.HomeworkName;
                params.HomeworkName = route.query.HomeworkName;
            }
            if (params.SubmitterName)queryParams.SubmitterName = params.SubmitterName
            if (params.Score) queryParams.Score = params.Score
            
            const msg = await axios.get('/api/homeworkItem/GetHomeworkItemList', {params:queryParams})
            if (msg) {
                const list = msg.data?.list || msg.data || msg
                console.log("list:" , list)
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

        // 回退：如果提供了 HomeworkItemId 查询参数，则尝试用映射的示例数据
        const hwId = route.query?.HomeworkItemId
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

    function goToDetail(record) {
        if (!record) {
            message.warning('暂无作业详情数据');
            return;
        }
        currentRecord.value = record; // 存储当前条目详情
        detailModalOpen.value = true; // 打开弹窗
    }
    const columns = ref([
    {
        title: "作业名称",
        dataIndex: "HomeworkName",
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
        dataIndex: "ClassName",
        key: "ClassName",
        width: 150,
    },        
    {
        title: "提交时间",
        dataIndex: "SubmitTime",
        key: "SubmitTime",
        width: 150,
    },
    
    {
        title: "得分",
        dataIndex: "Score",
        key: "Score",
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
    if (route && route.query && route.query.HomeworkItemId) {
        params.HomeworkId = route.query.HomeworkItemId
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