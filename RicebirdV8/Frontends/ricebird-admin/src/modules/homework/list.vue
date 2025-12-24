<template>
<div id="course-list" class="tab-page-container">
    <a-tabs>
        <template #leftExtra>
            <div class="page-title-area">
                作业管理
            </div>
        </template>
        <template #rightExtra>
            <div style="display:flex; align-items:center; gap:8px;">
                <a-button type="primary" @click="editItem(app.GUID_EMPTY)" ></a-button>
            </div>
        </template>
    </a-tabs>
    <div class="page-pane no-padding-bottom">
        <a-space class="searcher-area">
            <a-input placeholder="请输入作业名称" class="searcher" v-model:value="params.HomeworkName"></a-input>
            <a-date-picker placeholder="开始时间" v-model:value="params.StartTime" style="width:100%" />
            <a-date-picker placeholder="结束时间" v-model:value="params.EndTime" style="width:100%" />            
            <a-button type="primary" @click="editItem('')">新增</a-button>
            <a-button type="primary" @click="load">搜索</a-button>
            <a-button @click="resetSearch">重置</a-button>

        </a-space>
        <a-table 
            class="table-area" 
            :columns="columns" 
            :pagination="pagination"
            :data-source="dataSource"
            :loading="loading"
            @change="handleTableChange"
            :rowKey="record => record.id || record.ID"
        >
            <template #headerCell="{ column }">
                <template v-if="column.key === 'operation'">
                    <span>
                        <div class="reflush" @click="load">
                            <sync-outlined />刷新
                        </div>
                    </span>
                </template>
            </template>
            <template #bodyCell="{ column, text, record }">
                <template v-if="column.key === 'operation'">
                    <span class="a-btn"  @click="goToSubmitList(record)">[详情]</span>
                    <span class="a-btn"  @click="editItem(record.id || record.ID)">[编辑]</span>
                    <span class="a-btn"  @click="removeItem(record.id || record.ID)">[删除]</span>
                </template>
            </template>
        </a-table>
        <editHomework 
            :visible="isEditorVisible" 
            :HomeworkId="editorHomeworkId" 
            @update:visible="isEditorVisible = $event"  
            @success="load" 
        />
    </div>
</div>
</template>

<script setup>
    import axios from '@/axios'
    import app from '@/app'
    import { SyncOutlined } from '@ant-design/icons-vue'
    import { Empty, message } from 'ant-design-vue'
    import editHomework from './edit-homework/edit-homework.vue';
    import { ref, reactive, onMounted } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    
    // 控制编辑弹窗显示/隐藏（默认隐藏）
    const isEditorVisible = ref(false)
    // 存储当前要编辑的作业ID（新增时为空）
    const editorHomeworkId = ref('')
    const loading = ref(false)
    const router = useRouter()
    const dataSource = ref([
        {  HomeworkName: "作业1", StartTime: "2023-01-01", EndTime: "2023-01-05" }
    ]);
    // // 本地示例数据，按课程 ID 映射（用于演示和离线测试）
    // const sampleHomeworks = {
    //     'C-1001': [
    //         { ID: 'H-1001-1', Name: '作业 A（C-1001）', CreateTime: '2024-03-01', CourseName: '课程 C-1001', SubmitCount: 3 },
    //         { ID: 'H-1001-2', Name: '作业 B（C-1001）', CreateTime: '2024-04-01', CourseName: '课程 C-1001', SubmitCount: 1 }
    //     ],
    //     'C-1002': [
    //         { ID: 'H-1002-1', Name: '作业 A（C-1002）', CreateTime: '2024-02-20', CourseName: '课程 C-1002', SubmitCount: 0 }
    //     ],
    //     'C-2001': [
    //         { ID: 'H-2001-1', Name: '作业 A（C-2001）', CreateTime: '2023-12-15', CourseName: '课程 C-2001', SubmitCount: 5 }
    //     ]
    // }
    const params = reactive({
        HomeworkName: "",
        StartTime: "",
        EndTime:"",
    });
    // 分页配置
    const pagination = reactive({
        current: 1,
        pageSize: 10,
        total: 0,
        showSizeChanger: true,
        showQuickJumper: true,
        showTotal: (total) => `共 ${total} 条`
    })
    const route = useRoute()
    const apiFailedShown = ref(true)

    const columns = ref([
        {
            title: "作业名称",
            dataIndex: "HomeworkName",
            key:"HomeworkName",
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
        // {
        //     title: "已提交数量",
        //     dataIndex: "SubmitCount",
        //     key: "SubmitCount",
        //     width: 200,
        // },
        {
            title: "操作",
            dataIndex: "operation",
            key: "operation",
            width: 250,
        },
    ]);

    // 跳转至提交作业列表页
    const goToSubmitList = async (record) => {
        if (!record || !record.HomeworkName) {
            message.warning('作业名称为空，无法跳转！');
            return;
        }
        // 跳转至提交作业列表页
        await router.push({
            path: '/manage/homework/summit-list', // 请替换为提交作业页面的真实路由
            query: {
                HomeworkName: record.HomeworkName // 作业名称（用于过滤）
            }
        });
    }

    // 加载作业列表数据
    async function load () {
         loading.value = true
        try {
            // 构建请求参数 - 只传有值的参数
            const queryParams = {}
            if (params.HomeworkName) queryParams.HomeworkName = params.HomeworkName
            if (params.StartTime) queryParams.StartTime = params.StartTime
            if (params.EndTime)queryParams.EndTime = params.EndTime
            
            let msg = await axios.get('/api/homework/GetHomeworkList', {
                params: queryParams
            })
            console.log('请求', queryParams);
            if (msg.success) {
                // 处理返回的数据
                const list = msg.data?.list || msg.data || []
                dataSource.value = list
                
                // 前端分页处理
                pagination.total = list.length
            } else {
                message.error(msg.msg || '加载失败')
                dataSource.value = []
            }
        } catch (error) {
            // 请求失败时暂不弹出错误提示，保留现有示例数据以便本地测试
            message.error('请求失败')
            console.error(error)
            dataSource.value = []
        } finally {
            loading.value = false
        }
    }

    // 表格分页变化（前端分页）
    function handleTableChange(pag) {
        pagination.current = pag.current
        pagination.pageSize = pag.pageSize
    }

    // 重置搜索
    function resetSearch() {
        params.HomeworkName = ""
        params.StartTime = ""
        params.EndTime = ""
        pagination.current = 1
        load()
    }
    // 删除作业
    async function removeItem(id) {
        let confirm = await app.modals.removeConfirm("是否要删除此课程，该操作无法还原。")
        if (!confirm) return
        
        try {
            // 使用后端定义的 RemoveCourse 接口，传入 id 参数
            let msg = await axios.post("/api/homework/RemoveHomework", { id: id })
            if (!msg.success) {
                message.error(msg.msg || '删除失败')
            } else {
                message.success("成功删除")
                load()
            }
        } catch (error) {
            message.error('请求失败')
            console.error(error)
        }
    }

    // 编辑/添加作业
    async function editItem(homeworkId) {
        editorHomeworkId.value = homeworkId // 传递作业ID
        isEditorVisible.value = true // 显示弹窗

    }

    // 页面挂载时加载数据
    onMounted(() => {
        load()
    })
    </script>

    <style scoped>
    .searcher-area {
        margin-bottom: 16px;
    }

    .searcher {
        width: 180px;
    }

    .reflush {
        cursor: pointer;
        color: #1890ff;
    }

    .reflush:hover {
        color: #40a9ff;
    }

    .a-btn {
        cursor: pointer;
        color: #1890ff;
        margin-right: 8px;
    }

    .a-btn:hover {
        color: #40a9ff;
    }

    .tab-page-container {
        height: 100%;
        display: flex;
        flex-direction: column;
    }

    .a-link {
        cursor: pointer;
        color: #1890ff;
    }

    .a-link:hover {
        color: #40a9ff;
    }

    .page-pane {
        flex: 1;
        overflow: auto;
        padding: 16px;
    }

    .page-title-area {
        font-size: 16px;
        font-weight: 500;
    }
</style>