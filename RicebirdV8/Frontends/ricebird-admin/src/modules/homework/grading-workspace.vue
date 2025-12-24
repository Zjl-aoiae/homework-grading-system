<template>
  <div class="grading-workspace">
    <!-- 顶部导航栏 -->
    <a-layout-header class="workspace-header">
      <div class="browser-tabs">
        <!-- 显示当前作业名称 -->
        <span class="current-homework-name">{{ record.HomeworkName || '作业批改工作台' }}</span>
      </div>
      <div class="system-operations">
        <!-- 系统操作栏 -->
      </div>
    </a-layout-header>

    <a-layout class="workspace-layout">
      <!-- 左侧筛选区 -->
      <a-layout-sider width="20%" class="filter-panel">
        <div class="filter-content">
          <h3 class="filter-title">批改作业</h3>
          
          <!-- 状态筛选 -->
          <div class="filter-section">
            <label class="filter-label">状态</label>
            <a-select 
              v-model:value="filters.status" 
              placeholder="请选择状态"
              style="width: 100%"
              :options="statusOptions"
            >
            </a-select>
          </div>
          
          <!-- 提交状态筛选 -->
          <div class="filter-section">
            <label class="filter-label">提交状态</label>
            <a-select 
              v-model:value="filters.submitStatus" 
              placeholder="请选择提交状态"
              style="width: 100%"
              :options="submitStatusOptions"
            >
            </a-select>
          </div>
          
          <!-- 辅导学生筛选（默认选中当前提交人） -->
          <div class="filter-section">
            <label class="filter-label">辅导学生</label>
            <a-select 
              v-model:value="filters.student" 
              placeholder="请选择学生"
              style="width: 100%"
              :options="studentOptions"
              :default-value="record.SubmitterName ? record.SubmitterName : undefined"
            >
            </a-select>
            
            <!-- 学生翻页 -->
            <div class="student-pagination">
              <span class="page-info">1/2</span>
              <a-button size="small" @click="prevStudent">上一个</a-button>
              <a-button size="small" @click="nextStudent">下一个</a-button>
            </div>
          </div>
          
          <!-- 关联文件 -->
          <div class="filter-section">
            <label class="filter-label">关联文件</label>
            <div class="file-list">
              <div class="file-item">需求原型 3.docx</div>
              <div class="file-item">实验 2.zip</div>
            </div>
          </div>
        </div>
      </a-layout-sider>

      <!-- 中间作业展示区（替换为只读文本框） -->
      <a-layout-content class="content-panel">
        <div class="content-wrapper">
          <!-- 只读文本框：展示作业详情 -->
          <div class="homework-detail-container">
            <!-- 作业基础信息 -->
            <div class="homework-base-info">
              <div class="info-item"><span class="label">提交人：</span>{{ record.SubmitterName || '未知' }}</div>
              <div class="info-item"><span class="label">班级：</span>{{ record.ClassName || '未知' }}</div>
              <div class="info-item"><span class="label">提交时间：</span>{{ record.SubmitTime || '未知' }}</div>
              <div class="info-item"><span class="label">当前得分：</span>{{ record.Score || '未评分' }}</div>
            </div>
            
            <!-- 核心：只读文本框展示作业内容 -->
            <a-textarea
              v-model:value="homeworkContent"
              placeholder="该学生的作业内容将展示在此处..."
              class="homework-content-textarea"
              :rows="20"
              readonly  
              bordered  
            />
            
            <!-- 作业翻页按钮
            <div class="content-navigation">
              <a-button shape="circle" size="large" class="nav-button prev-button">
                <a-icon icon="left-outlined" />
              </a-button>
              <a-button shape="circle" size="large" class="nav-button next-button">
                <a-icon icon="right-outlined" />
              </a-button>
            </div> -->
          </div>
        </div>
      </a-layout-content>

      <!-- 右侧操作区 -->
      <a-layout-sider width="20%" class="action-panel">
        <div class="action-content">
          <!-- AI辅助批改 -->
          <div class="action-section ai-grading">
            <h4>AI 辅助批改</h4>
            <a-button type="primary" danger class="ai-button">
              AI 辅助批改
            </a-button>
            <div class="ai-score">可加分: 1000</div>
          </div>
          
          <!-- 教师评分（默认填充当前得分） -->
          <div class="action-section teacher-scoring">
            <h4>教师评分</h4>
            <a-input 
              v-model:value="score" 
              placeholder="请输入成绩"
              type="number"
              :default-value="record.Score || ''"
            >
              <template #addonAfter>
                <a-select v-model:value="scoreType" style="width: 80px" :options="scoreTypeOptions" />
              </template>
            </a-input>
          </div>
          
          <!-- 评语 -->
          <div class="action-section comments">
            <h4>评语</h4>
            <a-textarea 
              v-model:value="comment" 
              placeholder="请输入对该学生作业的评语"
              :rows="4"
            />
          </div>
          
          <!-- 操作按钮 -->
          <div class="action-section buttons">
            <a-button class="action-btn">催交作业</a-button>
            <a-button class="action-btn">设为已交</a-button>
          </div>
          
          <!-- 批改附件 -->
          <div class="action-section attachments">
            <h4>批改附件</h4>
            <a-button class="attachment-btn">添加批改附件</a-button>
          </div>
          <div class="action-section confirm">
            <a-button type="primary" danger class="confirm" @click="save" > 确认并保存 </a-button>
          </div>
        </div>
      </a-layout-sider>
    </a-layout>
  </div>
</template>

<script setup>
import { ref, reactive,watch } from 'vue'
import { message } from 'ant-design-vue'
import axios from '@/axios'
// 定义props接收父组件传递的作业记录和HomeworkItemId
const props = defineProps({
  record: {
    type: Object,
    default: () => ({})  // 默认空对象
  },
  homeworkItemId: {
    type: String,
    default: ''
  }
})
// 本地响应式数据（复制props.record，避免直接修改props）
const localRecord = ref({ ...props.record })
// 保存加载状态
const saving = ref(false)

// 筛选条件
const filters = reactive({
  status: undefined,
  submitStatus: undefined,
  student: undefined
})

// 状态选项
const statusOptions = [
  { label: '全部', value: 'all' },
  { label: '进行中', value: 'in_progress' },
  { label: '已完成', value: 'completed' }
]

// 提交状态选项
const submitStatusOptions = [
  { label: '全部', value: 'all' },
  { label: '已提交', value: 'submitted' },
  { label: '未提交', value: 'not_submitted' }
]

// 学生选项
const studentOptions = ref([
  // { label: '卢思博 [1190232202561]', value: '1' },
  // { label: '张三 [1190232202562]', value: '2' },
  ...(props.record.SubmitterName ? [{ label: props.record.SubmitterName, value: props.record.ID }] : [])
])

// 分数相关
const score = ref(props.record.Score || '')
const scoreType = ref('分')
const scoreTypeOptions = [
  { label: '分', value: '分' },
  { label: '%', value: '%' }
]

// 评语
const comment = ref(props.record.TeacherComment || '')

// 作业内容
const homeworkContent = ref(props.record.Content || `### 作业详情
作业名称：${props.record.HomeworkName || '未命名'}
提交人：${props.record.SubmitterName || '未知'}
提交时间：${props.record.SubmitTime || '未知'}
该学生的作业正文内容展示在此处...
（可根据实际业务从接口/record中读取作业正文）`)

// 学生翻页方法
// const prevStudent = () => {
//   console.log('上一个学生')
// }

// const nextStudent = () => {
//   console.log('下一个学生')
// }

// 监听record变化，同步更新分数和作业内容
watch(() => props.record, (newRecord) => {
  // 同步本地record
  localRecord.value = { ...newRecord }
  // 同步表单值
  score.value = newRecord.Score || ''
  homeworkContent.value = newRecord.Content || `### 作业详情
作业名称：${newRecord.HomeworkName || '未命名'}
提交人：${newRecord.SubmitterName || '未知'}
提交时间：${newRecord.SubmitTime || '未知'}

该学生的作业正文内容展示在此处...`
}, { immediate: true })

// 核心：保存分数（子组件直接调用API）
const save = async () => {
  // 1. 基础验证
  
  if (score.value === '' || isNaN(Number(score.value))) {
    message.warning('请输入有效的分数（0-100）！')
    return
  }
  const scoreNum = Number(score.value)
  if (scoreNum < 0 || scoreNum > 100) {
    message.warning('分数必须在0-100之间！')
    return
  }
  // 2. 标记保存中
  saving.value = true
  console.log("test:",props.record)
  try {
    // 3. 组装保存参数（匹配后端.NET接口的DTO）
    const saveParams = {
      id: localRecord.value.id, // 作业提交记录ID
      Score: scoreNum, // 分数（转为数字）
      TeacherComment: comment.value, // 评语
      SubmitterName:props.record.SubmitterName,
      HomeworkName:props.record.HomeworkName,
      ClassName:props.record.ClassName,
      Content:props.record.Content
    }
    
    // 4. 调用后端保存API（根据实际接口调整URL和请求方式）
    const res = await axios.post('/api/homeworkItem/SaveHomeworkItem', saveParams)

    // 5. 处理响应
    if (res && res.success) {
      message.success('分数保存成功！')
      // 同步更新本地数据（页面实时显示修改后的分数）
      localRecord.value = { ...localRecord.value, Score: scoreNum, Comment: comment.value }
    } else {
      message.error(res?.msg || '保存失败，后端返回异常！')
    }
  } catch (error) {
    // 6. 异常处理
    console.error('保存分数API调用失败：', error)
    message.error(`保存失败：${error.message || '网络异常，请重试'}`)
  } finally {
    // 7. 取消加载状态
    saving.value = false
  }
}
</script>

<style lang="less" scoped>
.grading-workspace {
  height: 100%;
  background: #fff;
  
  .workspace-header {
    height: 48px;
    background: #f0f2f5;
    padding: 0 16px;
    display: flex;
    justify-content: space-between;
    align-items: center;
    border-bottom: 1px solid #e8e8e8;
    
    .browser-tabs {
      // 浏览器标签栏样式
    }
    
    .system-operations {
      // 系统操作栏样式
    }
  }
  
  .workspace-layout {
    height: calc(100vh - 48px);
    
    .filter-panel {
      background: #fafafa;
      border-right: 1px solid #e8e8e8;
      padding: 16px;
      
      .filter-content {
        .filter-title {
          font-size: 16px;
          font-weight: 500;
          margin-bottom: 16px;
        }
        
        .filter-section {
          margin-bottom: 20px;
          
          .filter-label {
            display: block;
            margin-bottom: 8px;
            font-weight: 500;
          }
          
          .student-pagination {
            display: flex;
            align-items: center;
            gap: 8px;
            margin-top: 8px;
            
            .page-info {
              font-size: 12px;
              color: #666;
            }
          }
          
          .file-list {
            .file-item {
              padding: 4px 0;
              font-size: 12px;
              color: #1890ff;
              cursor: pointer;
              
              &:hover {
                text-decoration: underline;
              }
            }
          }
        }
      }
    }
    
    .content-panel {
      background: #fff;
      position: relative;
      
      .content-wrapper {
        height: 100%;
        padding: 20px;
        justify-content: center;
        align-items: center;
        
        .empty-state {
          text-align: center;
          
          .empty-icon {
            position: relative;
            width: 80px;
            height: 80px;
            margin: 0 auto 16px;
            
            :deep(.anticon) {
              font-size: 40px;
              position: absolute;
              
              &:first-child {
                top: 0;
                left: 0;
              }
              
              &:last-child {
                bottom: 0;
                right: 0;
                color: #40a9ff;
              }
            }
          }
        }
        
        .content-navigation {
          position: absolute;
          top: 50%;
          left: 0;
          right: 0;
          transform: translateY(-50%);
          display: flex;
          justify-content: space-between;
          padding: 0 24px;
          
          .nav-button {
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.15);
          }
        }
      }
    }
    
    .action-panel {
      background: #fafafa;
      border-left: 1px solid #e8e8e8;
      padding: 16px;
      
      .action-content {
        .action-section {
          margin-bottom: 24px;
          
          h4 {
            font-size: 14px;
            font-weight: 500;
            margin-bottom: 8px;
          }
          
          &.ai-grading {
            .ai-button {
              width: 100%;
              margin-bottom: 8px;
            }
            
            .ai-score {
              text-align: center;
              font-size: 12px;
              color: #666;
            }
          }
          
          &.teacher-scoring {
            :deep(.ant-input-group-addon) {
              padding: 0;
            }
          }
          
          &.buttons {
            display: flex;
            gap: 8px;
            
            .action-btn {
              flex: 1;
            }
          }
          
          &.attachments {
            .attachment-btn {
              width: 100%;
            }
          }
        }
      }
    }
  }
}
</style>