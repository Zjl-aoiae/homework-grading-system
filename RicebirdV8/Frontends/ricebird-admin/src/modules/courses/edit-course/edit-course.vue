<template>
  <a-modal
    :open="visible"
    :title="isEdit ? '编辑课程' : '新增课程'"
    :confirm-loading="confirmLoading"
    @ok="handleOk"
    @cancel="handleCancel"
    :width="600"
  >
    <a-form
      ref="formRef"
      :model="formState"
      :label-col="{ span: 6 }"
      :wrapper-col="{ span: 16 }"
    >
      <a-form-item
        label="课程名称"
        name="CourseName"
        :rules="[{ required: true, message: '请输入课程名称' }]"
      >
        <a-input
          v-model:value="formState.CourseName"
          placeholder="请输入课程名称"
          :maxlength="100"
        />
      </a-form-item>

      <a-form-item
        label="任课教师"
        name="Teacher"
        :rules="[{ required: true, message: '请输入任课教师' }]"
      >
        <a-input
          v-model:value="formState.Teacher"
          placeholder="请输入任课教师"
          :maxlength="60"
        />
      </a-form-item>
    </a-form>
  </a-modal>
</template>

<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import { message } from 'ant-design-vue'
import axios from 'axios'

interface CourseForm {
  CourseName: string
  Teacher: string
}

const props = defineProps<{
  visible: boolean
  courseId?: string
}>()

const emit = defineEmits<{
  (e: 'update:visible', value: boolean): void
  (e: 'success'): void
}>()

const formRef = ref()
const confirmLoading = ref(false)
const isEdit = ref(false)
const currentId = ref<string>('')

const formState = reactive<CourseForm>({
  CourseName: '',
  Teacher: ''
})

// 监听弹窗打开
watch(() => props.visible, async (newVal) => {
  if (newVal) {
    if (props.courseId) {
      isEdit.value = true
      currentId.value = props.courseId
      await loadCourseData()
    } else {
      isEdit.value = false
      currentId.value = ''
      resetForm()
    }
  }
})

// 加载课程数据
async function loadCourseData() {
  try {
    const { data } = await axios.get('/api/course/GetCourse', {
      params: { id: currentId.value }
    })
    
    if (data.success) {
      formState.CourseName = data.data.CourseName || ''
      formState.Teacher = data.data.Teacher || ''
    } else {
      message.error(data.msg || '加载课程数据失败')
    }
  } catch (error) {
    message.error('加载课程数据失败')
    console.error(error)
  }
}

// 重置表单
function resetForm() {
  formState.CourseName = ''
  formState.Teacher = ''
  formRef.value?.clearValidate()
}

// 取消操作
function handleCancel() {
  emit('update:visible', false)
  resetForm()
}

// 确认提交
async function handleOk() {
  try {
    await formRef.value.validateFields()
  } catch (error) {
    return
  }
  
  confirmLoading.value = true
  try {
    const submitData = {
      CourseName: formState.CourseName,
      Teacher: formState.Teacher,
      ...(isEdit.value && currentId.value ? { ID: currentId.value } : {})
    }
    
    const { data } = await axios.post('/api/course/SaveCourse', submitData)
    
    if (data.success) {
      message.success(isEdit.value ? '编辑成功' : '添加成功')
      emit('update:visible', false)
      emit('success')
      resetForm()
    } else {
      message.error(data.msg || '保存失败')
    }
  } catch (error) {
    message.error('请求失败')
    console.error(error)
  } finally {
    confirmLoading.value = false
  }
}
</script>

<style scoped>
/* 根据需要添加样式 */
</style>
