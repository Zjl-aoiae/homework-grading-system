<template>
  <div class="homework-management-container">
    <!-- 顶部提示栏 -->
    <div class="top-alert-bar">
      <span class="alert-dot"></span>
      <span class="alert-text">若学生多次提交作业，成绩计算以评分规则为准</span>
    </div>

    <!-- 作业选择和标签栏 -->
    <div class="header-section">
      <!-- 作业选择下拉框 -->
      <div class="homework-selector">
        <span class="selector-label">当前作业：</span>
        <a-select v-model:value="currentHomework" style="width: 200px">
          <a-select-option value="homework1">作业1：Java基础编程</a-select-option>
          <a-select-option value="homework2">作业2：数据结构练习</a-select-option>
          <a-select-option value="homework3">作业3：算法设计</a-select-option>
        </a-select>
      </div>
      
      <!-- 作业标签栏 -->
      <div class="tab-navigation">
        <a-tabs v-model:activeKey="activeTab" centered @change="onTabChange">
          <a-tab-pane key="grade" tab="作业批改"></a-tab-pane>
          <a-tab-pane key="statistics" tab="成绩统计"></a-tab-pane>
        </a-tabs>
      </div>
    </div>

    <!-- 核心功能模块 -->
    <div class="core-content">
      <!-- 作业批改模块 -->
      <div v-show="activeTab === 'grade'" class="grading-section">
        <!-- 筛选栏 -->
        <div class="filter-bar">
          <div class="filter-controls">
            <a-select v-model:value="filters.college" style="width: 120px" placeholder="学院">
              <a-select-option value="all">全部</a-select-option>
              <a-select-option value="computer">计算机学院</a-select-option>
              <a-select-option value="math">数学学院</a-select-option>
            </a-select>
            
            <a-select v-model:value="filters.grade" style="width: 120px" placeholder="年级">
              <a-select-option value="all">全部</a-select-option>
              <a-select-option value="freshman">大一</a-select-option>
              <a-select-option value="sophomore">大二</a-select-option>
              <a-select-option value="junior">大三</a-select-option>
              <a-select-option value="senior">大四</a-select-option>
            </a-select>
            
            <a-select v-model:value="filters.class" style="width: 120px" placeholder="班级">
              <a-select-option value="all">全部</a-select-option>
              <a-select-option value="class1">1班</a-select-option>
              <a-select-option value="class2">2班</a-select-option>
              <a-select-option value="class3">3班</a-select-option>
            </a-select>
            
            <a-select v-model:value="filters.status" style="width: 120px" placeholder="状态">
              <a-select-option value="all">全部</a-select-option>
              <a-select-option value="notSubmitted">未交</a-select-option>
              <a-select-option value="submitted">已交</a-select-option>
              <a-select-option value="graded">已批改</a-select-option>
            </a-select>
            
            <a-select v-model:value="filters.batch" style="width: 120px" placeholder="批次">
              <a-select-option value="all">全部</a-select-option>
              <a-select-option value="batch1">第1次</a-select-option>
              <a-select-option value="batch2">第2次</a-select-option>
            </a-select>
          </div>
          
          <div class="action-buttons">
            <a-button type="link">建作业</a-button>
            <a-button type="link">收作业</a-button>
            <a-button type="link">补作业</a-button>
            <a-button type="link">打回重做</a-button>
            <a-button type="link">批改未交</a-button>
            <a-button type="link">登记成绩</a-button>
            <a-button type="link">统一打分</a-button>
            <a-button type="link">作业查重</a-button>
            <a-button type="link">题目统计</a-button>
            <a-button type="link">导出</a-button>
            <a-button type="link">查看补交记录</a-button>
            <a-button type="primary">设置</a-button>
          </div>
          
          <div class="search-box">
            <a-input-search placeholder="请输入学生信息" style="width: 200px" />
          </div>
        </div>
        
        <!-- 学生作业列表 -->
        <div class="student-list">
          <a-table 
            :columns="columns" 
            :data-source="studentData" 
            :pagination="false"
            :scroll="{ y: 400 }"
            row-key="id"
          >
            <template #bodyCell="{ column, record }">
              <template v-if="column.key === 'status'">
                <span :style="{ color: record.status === '未交' ? 'red' : '' }">{{ record.status }}</span>
              </template>
              <template v-else-if="column.key === 'originalScore'">
                <a-input v-model:value="record.originalScore" />
              </template>
              <template v-else-if="column.key === 'duplicateRate'">
                <a-input v-model:value="record.duplicateRate" />
              </template>
              <template v-else-if="column.key === 'finalScore'">
                <a-input v-model:value="record.finalScore" />
              </template>
              <template v-else-if="column.key === 'remark'">
                <a-input v-model:value="record.remark" />
              </template>
              <template v-else-if="column.key === 'actions'">
                <a-button type="link" size="small"><EditOutlined /></a-button>
                <a-button type="link" size="small"><EyeOutlined /></a-button>
              </template>
            </template>
          </a-table>
          
          <!-- 分页组件 -->
          <div class="pagination-container">
            <a-pagination
              v-model:current="pagination.current"
              v-model:page-size="pagination.pageSize"
              :total="pagination.total"
              show-size-changer
              :page-size-options="['10', '20', '50', '100']"
              show-quick-jumper
              show-less-items
              @change="handlePageChange"
            />
          </div>
        </div>
      </div>

      <!-- 成绩统计模块 -->
      <div v-show="activeTab === 'statistics'" class="statistics-section">
        <!-- 统计筛选栏 -->
        <div class="filter-bar">
          <div class="filter-controls">
            <a-select v-model:value="statFilters.college" style="width: 120px" placeholder="学院">
              <a-select-option value="all">全部</a-select-option>
              <a-select-option value="computer">计算机学院</a-select-option>
              <a-select-option value="math">数学学院</a-select-option>
            </a-select>
            
            <a-select v-model:value="statFilters.grade" style="width: 120px" placeholder="年级">
              <a-select-option value="all">全部</a-select-option>
              <a-select-option value="freshman">大一</a-select-option>
              <a-select-option value="sophomore">大二</a-select-option>
              <a-select-option value="junior">大三</a-select-option>
              <a-select-option value="senior">大四</a-select-option>
            </a-select>
            
            <a-select v-model:value="statFilters.class" style="width: 120px" placeholder="班级">
              <a-select-option value="all">全部</a-select-option>
              <a-select-option value="class1">1班</a-select-option>
              <a-select-option value="class2">2班</a-select-option>
              <a-select-option value="class3">3班</a-select-option>
            </a-select>
            
            <a-select v-model:value="statFilters.batch" style="width: 120px" placeholder="批次">
              <a-select-option value="all">全部</a-select-option>
              <a-select-option value="batch1">第1次</a-select-option>
              <a-select-option value="batch2">第2次</a-select-option>
            </a-select>
          </div>
          
          <div class="action-buttons">
            <a-button type="primary">导出</a-button>
          </div>
          
          <div class="search-box">
            <a-input-search placeholder="请输入学生信息" style="width: 200px" />
          </div>
        </div>
        
        <!-- 统计图表和数据 -->
        <div class="statistics-content">
          <!-- 统计概览 -->
          <div class="stats-overview">
            <a-row :gutter="16">
              <a-col :span="6">
                <div class="stat-card">
                  <div class="stat-value">{{ statistics.totalStudents }}</div>
                  <div class="stat-label">总人数</div>
                </div>
              </a-col>
              <a-col :span="6">
                <div class="stat-card">
                  <div class="stat-value">{{ statistics.submittedCount }}</div>
                  <div class="stat-label">已提交</div>
                </div>
              </a-col>
              <a-col :span="6">
                <div class="stat-card">
                  <div class="stat-value">{{ statistics.gradedCount }}</div>
                  <div class="stat-label">已批改</div>
                </div>
              </a-col>
              <a-col :span="6">
                <div class="stat-card">
                  <div class="stat-value">{{ statistics.averageScore }}</div>
                  <div class="stat-label">平均分</div>
                </div>
              </a-col>
            </a-row>
          </div>
          
          <!-- 成绩分布图表 -->
          <div class="chart-section">
            <div class="chart-container">
              <div class="chart-placeholder">
                <div class="chart-title">成绩分布</div>
                <div class="chart-area">
                  <div class="bar-chart">
                    <div class="bar-item" v-for="(item, index) in scoreDistribution" :key="index">
                      <div class="bar" :style="{ height: item.height }"></div>
                      <div class="bar-label">{{ item.label }}</div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
          
          <!-- 成绩详情表格 -->
          <div class="details-table">
            <a-table 
              :columns="statColumns" 
              :data-source="statData" 
              :pagination="false"
              :scroll="{ y: 300 }"
              row-key="id"
            >
              <template #bodyCell="{ column, record }">
                <template v-if="column.key === 'score'">
                  <span :style="{ color: getScoreColor(record.score) }">{{ record.score }}</span>
                </template>
              </template>
            </a-table>
            
            <!-- 分页组件 -->
            <div class="pagination-container">
              <a-pagination
                v-model:current="statPagination.current"
                v-model:page-size="statPagination.pageSize"
                :total="statPagination.total"
                show-size-changer
                :page-size-options="['10', '20', '50', '100']"
                show-quick-jumper
                show-less-items
                @change="handleStatPageChange"
              />
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue';
import { EditOutlined, EyeOutlined } from '@ant-design/icons-vue';

// 当前选择的作业
const currentHomework = ref('homework1');

// 当前激活的标签页
const activeTab = ref('grade');

// 标签页切换处理
const onTabChange = (key) => {
  activeTab.value = key;
};

// 作业批改筛选条件
const filters = reactive({
  college: 'all',
  grade: 'all',
  class: 'all',
  status: 'all',
  batch: 'all'
});

// 成绩统计筛选条件
const statFilters = reactive({
  college: 'all',
  grade: 'all',
  class: 'all',
  batch: 'all'
});

// 作业批改分页配置
const pagination = reactive({
  current: 1,
  pageSize: 10,
  total: 45,
  showSizeChanger: true,
  pageSizeOptions: ['10', '20', '50', '100']
});

// 成绩统计分页配置
const statPagination = reactive({
  current: 1,
  pageSize: 10,
  total: 45,
  showSizeChanger: true,
  pageSizeOptions: ['10', '20', '50', '100']
});

// 分页改变处理
const handlePageChange = (page, pageSize) => {
  pagination.current = page;
  pagination.pageSize = pageSize;
  // 这里应该重新加载数据
  console.log(`切换到第${page}页，每页${pageSize}条`);
};

// 成绩统计分页改变处理
const handleStatPageChange = (page, pageSize) => {
  statPagination.current = page;
  statPagination.pageSize = pageSize;
  // 这里应该重新加载数据
  console.log(`切换到第${page}页，每页${pageSize}条`);
};

// 作业批改表格列定义
const columns = [
  { title: '', key: 'selection' },
  { title: '序号', key: 'index', dataIndex: 'index' },
  { title: '人员编号', key: 'studentId', dataIndex: 'studentId' },
  { title: '姓名', key: 'name', dataIndex: 'name' },
  { title: '状态', key: 'status', dataIndex: 'status' },
  { title: '附件大小', key: 'attachmentSize', dataIndex: 'attachmentSize' },
  { title: '最后提交时间', key: 'submitTime', dataIndex: 'submitTime' },
  { title: '原始成绩', key: 'originalScore', dataIndex: 'originalScore' },
  { title: '平台内容重复率', key: 'duplicateRate', dataIndex: 'duplicateRate' },
  { title: '最终成绩', key: 'finalScore', dataIndex: 'finalScore' },
  { title: '操作', key: 'actions' },
  { title: '备注', key: 'remark', dataIndex: 'remark' }
];

// 成绩统计表格列定义
const statColumns = [
  { title: '序号', key: 'index', dataIndex: 'index' },
  { title: '人员编号', key: 'studentId', dataIndex: 'studentId' },
  { title: '姓名', key: 'name', dataIndex: 'name' },
  { title: '班级', key: 'class', dataIndex: 'class' },
  { title: '提交状态', key: 'status', dataIndex: 'status' },
  { title: '成绩', key: 'score', dataIndex: 'score' },
  { title: '排名', key: 'rank', dataIndex: 'rank' },
  { title: '操作', key: 'actions' }
];

// 作业批改学生数据
const studentData = ref([
  {
    id: 1,
    index: 1,
    studentId: '119022022651',
    name: '卢思瑜',
    status: '未交',
    attachmentSize: '无附件',
    submitTime: '',
    originalScore: '',
    duplicateRate: '',
    finalScore: '',
    remark: ''
  },
  {
    id: 2,
    index: 2,
    studentId: '119022022652',
    name: '欧汉',
    status: '未交',
    attachmentSize: '无附件',
    submitTime: '',
    originalScore: '',
    duplicateRate: '',
    finalScore: '',
    remark: ''
  },
  {
    id: 3,
    index: 3,
    studentId: '119022022653',
    name: '张三',
    status: '未交',
    attachmentSize: '无附件',
    submitTime: '',
    originalScore: '',
    duplicateRate: '',
    finalScore: '',
    remark: ''
  },
  {
    id: 4,
    index: 4,
    studentId: '119022022654',
    name: '李四',
    status: '未交',
    attachmentSize: '无附件',
    submitTime: '',
    originalScore: '',
    duplicateRate: '',
    finalScore: '',
    remark: ''
  },
  {
    id: 5,
    index: 5,
    studentId: '119022022655',
    name: '王五',
    status: '未交',
    attachmentSize: '无附件',
    submitTime: '',
    originalScore: '',
    duplicateRate: '',
    finalScore: '',
    remark: ''
  }
]);

// 成绩统计数据
const statistics = reactive({
  totalStudents: 45,
  submittedCount: 38,
  gradedCount: 32,
  averageScore: 82.5
});

// 成绩分布数据
const scoreDistribution = ref([
  { label: '90-100', height: '80%' },
  { label: '80-89', height: '65%' },
  { label: '70-79', height: '45%' },
  { label: '60-69', height: '30%' },
  { label: '0-59', height: '15%' }
]);

// 成绩统计表格数据
const statData = ref([
  {
    id: 1,
    index: 1,
    studentId: '119022022651',
    name: '卢思瑜',
    class: '计算机1班',
    status: '已批改',
    score: 95,
    rank: 1
  },
  {
    id: 2,
    index: 2,
    studentId: '119022022652',
    name: '欧汉',
    class: '计算机1班',
    status: '已批改',
    score: 88,
    rank: 3
  },
  {
    id: 3,
    index: 3,
    studentId: '119022022653',
    name: '张三',
    class: '计算机2班',
    status: '已批改',
    score: 92,
    rank: 2
  },
  {
    id: 4,
    index: 4,
    studentId: '119022022654',
    name: '李四',
    class: '计算机2班',
    status: '已批改',
    score: 78,
    rank: 8
  },
  {
    id: 5,
    index: 5,
    studentId: '119022022655',
    name: '王五',
    class: '计算机1班',
    status: '已批改',
    score: 85,
    rank: 5
  }
]);

// 获取成绩颜色
const getScoreColor = (score) => {
  if (score >= 90) return '#52c41a';
  if (score >= 80) return '#1890ff';
  if (score >= 70) return '#faad14';
  if (score >= 60) return '#ff7a45';
  return '#ff4d4f';
};
</script>

<style scoped>
.homework-management-container {
  padding: 20px;
  background-color: #fff;
}

/* 顶部提示栏样式 */
.top-alert-bar {
  background-color: #e6f7ff;
  padding: 12px 20px;
  margin-bottom: 20px;
  display: flex;
  align-items: center;
  border-radius: 4px;
}

.alert-dot {
  width: 8px;
  height: 8px;
  background-color: #1890ff;
  border-radius: 50%;
  margin-right: 10px;
}

.alert-text {
  color: rgba(0, 0, 0, 0.85);
  font-size: 14px;
}

/* 作业选择和标签栏区域 */
.header-section {
  margin-bottom: 20px;
}

.homework-selector {
  margin-bottom: 15px;
  display: flex;
  align-items: center;
}

.selector-label {
  margin-right: 10px;
  font-weight: bold;
}

/* 作业标签栏样式 */
.tab-navigation {
  margin-bottom: 0;
}

.tab-navigation :deep(.ant-tabs-nav) {
  margin: 0 auto;
  width: fit-content;
}

.tab-navigation :deep(.ant-tabs-tab) {
  font-weight: normal;
}

.tab-navigation :deep(.ant-tabs-tab-active) {
  position: relative;
}

.tab-navigation :deep(.ant-tabs-tab-active)::after {
  content: '';
  position: absolute;
  bottom: 0;
  left: 0;
  right: 0;
  height: 2px;
  background-color: #1890ff;
}

/* 核心内容区域 */
.core-content {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

/* 筛选栏 */
.filter-bar {
  padding: 20px;
  border: 1px solid #d9d9d9;
  border-radius: 4px;
  margin-bottom: 20px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 10px;
}

.filter-controls {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}

.action-buttons {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}

.action-buttons :deep(.ant-btn-link) {
  color: #1890ff;
  padding: 0 5px;
}

.search-box {
  min-width: 200px;
}

/* 作业批改模块 */
.grading-section {
  border: 1px solid #d9d9d9;
  border-radius: 4px;
}

/* 学生列表 */
.student-list {
  padding: 20px;
}

/* 分页容器 */
.pagination-container {
  margin-top: 20px;
  display: flex;
  justify-content: flex-end;
}

/* 成绩统计模块 */
.statistics-section {
  border: 1px solid #d9d9d9;
  border-radius: 4px;
}

/* 统计概览 */
.stats-overview {
  padding: 20px;
  border-bottom: 1px solid #d9d9d9;
}

.stat-card {
  text-align: center;
  padding: 20px;
  background-color: #f5f5f5;
  border-radius: 4px;
}

.stat-value {
  font-size: 24px;
  font-weight: bold;
  color: #1890ff;
  margin-bottom: 5px;
}

.stat-label {
  font-size: 14px;
  color: rgba(0, 0, 0, 0.45);
}

/* 图表区域 */
.chart-section {
  padding: 20px;
  border-bottom: 1px solid #d9d9d9;
}

.chart-container {
  background-color: #fafafa;
  border-radius: 4px;
  padding: 20px;
}

.chart-title {
  font-size: 16px;
  font-weight: bold;
  margin-bottom: 20px;
  text-align: center;
}

.chart-area {
  height: 200px;
  display: flex;
  align-items: flex-end;
  justify-content: center;
  gap: 20px;
}

.bar-chart {
  display: flex;
  align-items: flex-end;
  height: 100%;
  gap: 30px;
}

.bar-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
}

.bar {
  width: 40px;
  background-color: #1890ff;
  border-radius: 4px 4px 0 0;
  transition: height 0.3s ease;
}

.bar-label {
  font-size: 12px;
  color: rgba(0, 0, 0, 0.65);
}

/* 成绩详情表格 */
.details-table {
  padding: 20px;
}

/* 表格样式调整 */
:deep(.ant-table-thead > tr > th) {
  background-color: #fafafa;
}

:deep(.ant-table-tbody > tr:hover) {
  background-color: #f5f5f5;
}
</style>