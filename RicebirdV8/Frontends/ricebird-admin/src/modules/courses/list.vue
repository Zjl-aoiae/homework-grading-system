<template>
<div id="course-list" class="tab-page-container">
    <a-tabs>
        <template #leftExtra>
            <div class="page-title-area">
                课程管理
            </div>
        </template>
        <template #rightExtra>
            <div style="display:flex; align-items:center; gap:8px;">
                <a-button type="primary" @click="editItem(app.GUID_EMPTY)" v-if="app.succeed('保存课程')">
                    <a-icon icon="plus-outlined" /> 添加课程
                </a-button>
            </div>
        </template>
    </a-tabs>
    <div class="page-pane no-padding-bottom">
        <a-space class="searcher-area">
            <a-input placeholder="请输入课程名称" class="searcher" v-model:value="params.name"></a-input>
            <a-input placeholder="请输入教师名" class="searcher" v-model:value="params.teacher"></a-input>
            <a-date-picker 
                placeholder="选择创建日期" 
                style="width: 180px" 
                v-model:value="params.createdOn"
                format="YYYY-MM-DD"
            />
            <a-button type="primary" @click="load">搜索</a-button>
            <a-button @click="resetSearch">重置</a-button>
        </a-space>
        <!-- 已移除顶部测试按钮 -->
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
                <template v-if="column.key === 'CourseName'">
                    <span class="a-link" @click="openHomework(record.id || record.ID)">{{ record.CourseName }}</span>
                </template>
                <template v-if="column.key === 'createdOn'">
                    {{ formatDate(record.createdOn) }}
                </template>
                <template v-if="column.key === 'operation'">
                    <span class="a-btn" v-if="app.succeed('保存课程')" @click="editItem(record.id || record.ID)">[编辑]</span>
                    <span class="a-btn" v-if="app.succeed('删除课程')" @click="removeItem(record.id || record.ID)">[删除]</span>
                </template>
            </template>
        </a-table>
        <editCourse ref="editorRef" @success="load" />
    </div>
</div>
</template>

<script setup>
import axios from '@/axios'
import app from '@/app'
import { message } from 'ant-design-vue'
import { SyncOutlined } from '@ant-design/icons-vue'
import editCourse from './edit-course/edit-course.vue'
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import dayjs from 'dayjs'

// 数据源（初始示例数据，便于本地展示和测试）
const dataSource = ref([
    { id: 'C-1001', CourseName: '课程 C-1001', Teacher: '张三', createdOn: '2024-01-10T10:00:00' },
    { id: 'C-1002', CourseName: '课程 C-1002', Teacher: '李四', createdOn: '2024-02-05T14:30:00' },
    { ID: 'C-2001', CourseName: '课程 C-2001', Teacher: '王五', createdOn: '2023-12-01T08:00:00' }
])
const loading = ref(false)

// 搜索参数 - 根据后端接口定义
const params = reactive({
    name: "",           // 课程名
    teacher: "",        // 教师名
    createdOn: null     // 创建日期
})

// 分页配置
const pagination = reactive({
    current: 1,
    pageSize: 10,
    total: 0,
    showSizeChanger: true,
    showQuickJumper: true,
    showTotal: (total) => `共 ${total} 条`
})

// 表格列配置 - 根据数据库表字段
const columns = ref([
    {
        title: "课程名称",
        dataIndex: "CourseName",
        key: "CourseName",
        width: 200,
    },
    {
        title: "任课教师",
        dataIndex: "Teacher",
        key: "Teacher",
        width: 150,
    },
    {
        title: "创建时间",
        dataIndex: "createdOn",
        key: "createdOn",
        width: 180,
    },
    {
        title: "操作",
        dataIndex: "operation",
        key: "operation",
        width: 150,
        fixed: 'right'
    },
])

const router = useRouter()

function openHomework(courseId) {
    if (!courseId) return
    router.push({ name: 'homework-list', query: { courseId } })
}

// 格式化日期
function formatDate(dateStr) {
    if (!dateStr) return '-'
    try {
        return dayjs(dateStr).format('YYYY-MM-DD HH:mm:ss')
    } catch {
        return dateStr
    }
}

// 加载课程列表数据
async function load() {
    loading.value = true
    try {
        // 构建请求参数 - 只传有值的参数
        const queryParams = {}
        if (params.name) queryParams.name = params.name
        if (params.teacher) queryParams.teacher = params.teacher
        if (params.createdOn) {
            queryParams.createdOn = dayjs(params.createdOn).format('YYYY-MM-DD')
        }
        
        let msg = await axios.get('/api/course/GetCourseList', {
            params: queryParams
        })
        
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
        // message.error('请求失败')
        // console.error(error)
        // dataSource.value = []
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
    params.name = ""
    params.teacher = ""
    params.createdOn = null
    pagination.current = 1
    load()
}

// 删除课程
async function removeItem(id) {
    let confirm = await app.modals.removeConfirm("是否要删除此课程，该操作无法还原。")
    if (!confirm) return
    
    try {
        // 使用后端定义的 RemoveCourse 接口，传入 id 参数
        let msg = await axios.post("/api/course/RemoveCourse", { id: id })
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

// 编辑/添加课程
const editorRef = ref()
async function editItem(courseId) {
    if (!editorRef.value || !editorRef.value.showModal) return
    await editorRef.value.showModal(courseId)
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
