<template>
  <div class="grading-workspace">
    <!-- 顶部导航栏 -->
    <a-layout-header class="workspace-header">
      <div class="browser-tabs">
        <!-- 浏览器标签栏模拟 -->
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
          
          <!-- 辅导学生筛选 -->
          <div class="filter-section">
            <label class="filter-label">辅导学生</label>
            <a-select 
              v-model:value="filters.student" 
              placeholder="请选择学生"
              style="width: 100%"
              :options="studentOptions"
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

      <!-- 中间作业展示区 -->
      <a-layout-content class="content-panel">
        <div class="content-wrapper">
          <!-- 提示信息 -->
          <div class="empty-state">
            <a-empty description="当前学生尚未提交作业">
              <template #image>
                <div class="empty-icon">
                  <a-icon icon="file-text-outlined" />
                  <a-icon icon="edit-outlined" />
                </div>
              </template>
            </a-empty>
          </div>
          
          <!-- 作业翻页按钮 -->
          <div class="content-navigation">
            <a-button shape="circle" size="large" class="nav-button prev-button">
              <a-icon icon="left-outlined" />
            </a-button>
            <a-button shape="circle" size="large" class="nav-button next-button">
              <a-icon icon="right-outlined" />
            </a-button>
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
          
          <!-- 教师评分 -->
          <div class="action-section teacher-scoring">
            <h4>教师评分</h4>
            <a-input 
              v-model:value="score" 
              placeholder="请输入成绩"
              type="number"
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
        </div>
      </a-layout-sider>
    </a-layout>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'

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
const studentOptions = [
  { label: '卢思博 [1190232202561]', value: '1' },
  { label: '张三 [1190232202562]', value: '2' }
]

// 分数相关
const score = ref('')
const scoreType = ref('分')
const scoreTypeOptions = [
  { label: '分', value: '分' },
  { label: '%', value: '%' }
]

// 评语
const comment = ref('')

// 学生翻页方法
const prevStudent = () => {
  console.log('上一个学生')
}

const nextStudent = () => {
  console.log('下一个学生')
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
        display: flex;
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
                color: #ff4d4f;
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