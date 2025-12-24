<template>
  <!-- 作业评价详情（教师评语展示） -->
  <div class="submit-student-container">
    <a-card title="教师评语" bordered="false" class="comment-card">
      <!-- 空值提示 -->
      <div v-if="!props.record?.TeacherComment" class="empty-tip">
        <a-typography-paragraph type="secondary">暂无教师评语</a-typography-paragraph>
      </div>
      <!-- 只读文本域显示评语（支持多行） -->
      <a-textarea
        v-else
        v-model:value="props.record.TeacherComment"
        disabled
        rows="10"
        placeholder="暂无教师评语"
        class="comment-textarea"
      />
    </a-card>
  </div>
</template>

<script setup>
import { defineProps, defineEmits, watch } from 'vue';
import { message } from 'ant-design-vue';


// 定义组件属性：接收弹窗显示状态、作业详情记录
const props = defineProps({
  // 控制弹窗显示/隐藏（v-model绑定）
  visible: {
    type: Boolean,
    default: false
  },
  // 作业详情记录（包含TeacherComment字段）
  record: {
    type: Object,
    default: () => ({})
  }
});
console.log("TeacherComment: ",props.record.TeacherComment)
// 定义组件事件：通知父组件关闭弹窗
const emit = defineEmits(['update:visible']);

// 关闭弹窗
const handleClose = () => {
  emit('update:visible', false);
};

// 监听visible变化（可选：弹窗打开时校验数据）
watch(
  () => props.visible,
  (newVal) => {
    if (newVal && !props.record) {
        
        message.warning('未获取到作业详情数据');
        handleClose();
    }
    
  },
  { immediate: true }
);
</script>

<style scoped>
.submit-student-container {
  padding: 16px;
  height: 100%;
  display: flex;
  flex-direction: column;
  box-sizing: border-box;
}

.comment-card {
  flex: 1;
  margin-bottom: 16px;
}

.empty-tip {
  display: flex;
  align-items: center;
  justify-content: center;
  height: 200px;
  color: #999;
}

.comment-textarea {
  width: 100%;
  resize: none;
  background-color: #fafafa;
}

.footer-actions {
  display: flex;
  justify-content: center;
  margin-top: 16px;
}
</style>