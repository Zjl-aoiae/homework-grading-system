<template>
  <div id="homework-create" class="tab-page-container">
    <a-tabs>
      <template #leftExtra>
        <div class="page-title-area">
          新增作业
        </div>
      </template>
    </a-tabs>
    <div class="page-pane no-padding-bottom">
      <!-- 基础信息区 -->
      <a-card class="basic-info-card">
        <a-form :model="basicInfo" layout="vertical">
          <!-- 课程/单元选择 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="*课程/单元" required>
                <a-select v-model:value="basicInfo.course" placeholder="请选择课程/单元">
                  <a-select-option value="experiment1">实验一</a-select-option>
                  <a-select-option value="experiment2">实验二</a-select-option>
                  <a-select-option value="experiment3" selected>实验三</a-select-option>
                </a-select>
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 选择作业 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="*选择作业" required>
                <a-select v-model:value="basicInfo.homeworkTemplate" placeholder="请选择作业模板">
                  <a-select-option value="new">&lt;新增作业&gt;</a-select-option>
                  <a-select-option value="template1">作业模板1</a-select-option>
                  <a-select-option value="template2">作业模板2</a-select-option>
                </a-select>
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 作业标题 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="*作业标题" required>
                <a-input v-model:value="basicInfo.title" placeholder="请输入作业标题" />
                <div class="ai-generate-link">
                  <a href="javascript:void(0)">AI 生成作业标题，说明</a>
                </div>
              </a-form-item>
            </a-col>
          </a-row>
        </a-form>
      </a-card>
      
      <!-- 作业内容区 -->
      <a-card class="content-card">
        <!-- 作业说明 -->
        <a-form-item label="作业说明">
          <ueditor 
            v-model="basicInfo.description" 
            :height="300" 
            :config="ueditorConfig"
            style="width: 100%"
          />
          <div class="ai-tip">
            <a href="javascript:void(0)">如何使用 AI 的功能？</a>
          </div>
        </a-form-item>
        
        <!-- 知识点 -->
        <a-row :gutter="16">
          <a-col :span="12">
            <a-form-item label="知识点">
              <a-button>
                <PlusOutlined /> 关联知识点
              </a-button>
            </a-form-item>
          </a-col>
        </a-row>
        
        <!-- 作业附件 -->
        <a-row :gutter="16">
          <a-col :span="12">
            <a-form-item label="作业附件">
              <a-button>
                <PaperClipOutlined /> 添加文件
              </a-button>
            </a-form-item>
          </a-col>
        </a-row>
      </a-card>
      
      <!-- 规则设置区 -->
      <a-card class="rules-card">
        <a-form :model="rules" layout="vertical">
          <!-- 开始时间 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="开始时间">
                <a-date-picker 
                  v-model:value="rules.startTime" 
                  show-time 
                  placeholder="请选择开始时间"
                  style="width: 100%" 
                />
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 结束时间 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="*结束时间" required>
                <a-date-picker 
                  v-model:value="rules.endTime" 
                  show-time 
                  placeholder="请选择结束时间"
                  style="width: 100%" 
                />
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 提交次数 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="提交次数">
                <a-radio-group v-model:value="rules.submitLimitType">
                  <a-radio value="unlimited">无限制</a-radio>
                  <a-radio value="custom">自定义</a-radio>
                </a-radio-group>
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 计分规则 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="计分规则">
                <a-select v-model:value="rules.scoringRule" style="width: 200px">
                  <a-select-option value="highest">最高分</a-select-option>
                  <a-select-option value="average">平均分</a-select-option>
                  <a-select-option value="latest">最新分</a-select-option>
                </a-select>
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 成绩比例 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="成绩比例">
                <a-slider 
                  v-model:value="rules.gradeRatio" 
                  :min="0" 
                  :max="100" 
                  style="width: 300px; margin-right: 20px"
                />
                <a-input-number 
                  v-model:value="rules.gradeRatio" 
                  addon-after="%"
                  :min="0" 
                  :max="100" 
                  style="width: 100px"
                />
                <div class="grade-ratio-tip">总成绩比例不超过 100%，剩余 {{ 100 - rules.gradeRatio }}%</div>
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 公布成绩 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="公布成绩">
                <a-radio-group v-model:value="rules.publishGrade">
                  <a-radio value="immediately">马上公布</a-radio>
                  <a-radio value="notPublish">不公布</a-radio>
                  <a-radio value="delayed">过时公布</a-radio>
                </a-radio-group>
                <div class="publish-grade-tip">评分之后，学生看到自己的成绩</div>
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 应用环节 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="应用环节">
                <a-radio-group v-model:value="rules.applicationStage">
                  <a-radio value="beforeClass">课前</a-radio>
                  <a-radio value="inClass">课中</a-radio>
                  <a-radio value="afterClass">课后</a-radio>
                  <a-radio value="midterm">期中</a-radio>
                  <a-radio value="final">期末</a-radio>
                  <a-radio value="undetermined">未确定</a-radio>
                </a-radio-group>
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 教学模式 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="教学模式">
                <a-radio-group v-model:value="rules.teachingMode">
                  <a-radio value="online">线上</a-radio>
                  <a-radio value="offline">线下</a-radio>
                </a-radio-group>
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 完成标准 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="完成标准">
                <a-select v-model:value="rules.completionStandard" style="width: 200px">
                  <a-select-option value="submit">提交作业</a-select-option>
                  <a-select-option value="pass">通过作业</a-select-option>
                  <a-select-option value="perfect">完美完成</a-select-option>
                </a-select>
                <div class="completion-standard-tip">
                  设置 [完成标准] 后，学生要达到标准才算完成，没达到标准将进入到补考环节或需要你的再评价等功能对学生的成绩再评定
                </div>
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 学生撤回 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item label="学生撤回">
                <a-radio-group v-model:value="rules.studentWithdrawal">
                  <a-radio value="allow">允许</a-radio>
                  <a-radio value="disallow">不允许</a-radio>
                </a-radio-group>
              </a-form-item>
            </a-col>
          </a-row>
          
          <!-- 更多高级设置 -->
          <a-row :gutter="16">
            <a-col :span="12">
              <a-form-item>
                <a-button @click="toggleAdvancedSettings">
                  {{ showAdvancedSettings ? '收起' : '更多高级设置' }}
                  <DownOutlined v-if="!showAdvancedSettings" />
                  <UpOutlined v-else />
                </a-button>
              </a-form-item>
              
              <!-- 高级设置内容 -->
              <div v-if="showAdvancedSettings" class="advanced-settings">
                <p>这里是更多高级设置的内容</p>
              </div>
            </a-col>
          </a-row>
        </a-form>
      </a-card>
      
      <!-- 操作按钮区 -->
      <div class="action-area">
        <a-space>
          <a-button type="primary">保存</a-button>
          <a-button type="primary">保存并发布</a-button>
          <a-button>取消</a-button>
        </a-space>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'
import { message } from 'ant-design-vue'
import { PlusOutlined, PaperClipOutlined, DownOutlined, UpOutlined } from '@ant-design/icons-vue'

// 基础信息
const basicInfo = reactive({
  course: 'experiment3', // 默认选中"实验三"
  homeworkTemplate: 'new', // 默认选中"<新增作业>"
  title: '',
  description: '' // 富文本编辑器内容
})

// 规则设置
const rules = reactive({
  startTime: null,
  endTime: null,
  submitLimitType: 'unlimited', // 提交次数类型
  scoringRule: 'highest', // 计分规则
  gradeRatio: 0, // 成绩比例
  publishGrade: 'immediately', // 公布成绩
  applicationStage: 'undetermined', // 应用环节
  teachingMode: 'online', // 教学模式
  completionStandard: 'submit', // 完成标准
  studentWithdrawal: 'allow' // 学生撤回
})

// 显示更多高级设置
const showAdvancedSettings = ref(false)

// UEditor配置
const ueditorConfig = {
  toolbars: [
    [
      'fullscreen', 'source', '|',
      'bold', 'italic', 'underline', 'strikethrough', '|',
      'forecolor', 'backcolor', '|',
      'justifyleft', 'justifycenter', 'justifyright', 'justifyjustify', '|',
      'insertorderedlist', 'insertunorderedlist', '|',
      'link', 'unlink', '|',
      'horizontal', 'spechars', 'blockquote', '|',
      'inserttable', 'deletetable', 'insertparagraphbeforetable', 'insertrow', 'deleterow', 'insertcol', 'deletecol', '|',
      'imagenone', 'imageleft', 'imageright', 'imagecenter', '|',
      'insertimage', 'insertvideo', '|',
      'undo', 'redo'
    ]
  ],
  autoHeightEnabled: true,
  initialFrameHeight: 300
}

// 切换高级设置显示
function toggleAdvancedSettings() {
  showAdvancedSettings.value = !showAdvancedSettings.value
}

// 保存作业
function saveHomework() {
  // 验证必填项
  if (!basicInfo.course) {
    message.error('请选择课程/单元')
    return
  }
  
  if (!basicInfo.homeworkTemplate) {
    message.error('请选择作业模板')
    return
  }
  
  if (!basicInfo.title.trim()) {
    message.error('请输入作业标题')
    return
  }
  
  if (!rules.endTime) {
    message.error('请选择结束时间')
    return
  }
  
  // 模拟保存操作
  message.loading('正在保存作业...', 0.5)
  setTimeout(() => {
    message.success('作业保存成功')
  }, 500)
}
</script>

<style scoped lang="less">
.basic-info-card, .content-card, .rules-card {
  margin-bottom: 20px;
}

.ai-generate-link {
  text-align: right;
  margin-top: 5px;
}

.ai-tip {
  text-align: right;
  margin-top: 5px;
}

.grade-ratio-tip {
  margin-top: 5px;
  font-size: 12px;
  color: #666;
}

.publish-grade-tip, .completion-standard-tip {
  margin-top: 5px;
  font-size: 12px;
  color: #666;
}

.advanced-settings {
  margin-top: 10px;
  padding: 10px;
  border: 1px dashed #ddd;
  border-radius: 4px;
}

.action-area {
  text-align: right;
  padding: 20px 0;
}
</style>