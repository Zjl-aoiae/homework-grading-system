<template>
    <a-modal 
        :open="visible"
        :title="isEdit ? '编辑作业' : '新增作业'"
        :confirm-loading="confirmLoading"
        @ok="handleOk"
        @cancel="handleCancel"
        :width="600"
    >
        <a-form  :model="model" layout="vertical" ref="formRef"  class="form">
            
            <a-form-item label="作业名称" name="HomeworkName">
                <a-input v-model:value="model.HomeworkName" placeholder="作业名称" />
            </a-form-item>

            <a-form-item label="课程名称" name="CourseName">
                <a-input v-model:value="model.CourseName" placeholder="课程名称" />
            </a-form-item>

            <a-row>
                <a-col span="12">
                    <a-form-item label="开始时间" name="StartTime">
                        <a-date-picker v-model:value="model.StartTime" style="width:100%" value-format="YYYY-MM-DD" />
                    </a-form-item>
                </a-col>
                <a-col span="12">
                    <a-form-item label="结束时间" name="EndTime">
                        <a-date-picker v-model:value="model.EndTime" style="width:100%" value-format="YYYY-MM-DD" />
                    </a-form-item>
                </a-col>
            </a-row>
        </a-form>
    </a-modal>
</template>

<script setup>
import { ref, reactive, watch } from 'vue'
import { message } from 'ant-design-vue'
import axios from '@/axios'


const props = defineProps({
    visible: Boolean,
    HomeworkId: String
})


const emit = defineEmits(['update:visible', 'success'])

const formRef = ref()
const confirmLoading = ref(false)
const isEdit = ref(false)
const currentId = ref('')

const model = reactive({
  HomeworkName: '',
  CourseName:'',
  StartTime: '',
  EndTime: '',
})

// 监听弹窗打开
watch(() => props.visible, async (newVal) => {
  if (newVal) {
    if (props.HomeworkId) {
      isEdit.value = true
      currentId.value = props.HomeworkId
      await loadHomeworkData()
    } else {
      isEdit.value = false
      currentId.value = ''
      resetForm()
    }
  }
})


// 加载作业数据
async function loadHomeworkData() {
  try {
    const { data } = await axios.get('/api/homework/GetHomework', {
      params: { id: currentId.value }
    })
    //  console.log("data:",data)
    model.HomeworkName = data.HomeworkName || ''
    model.CourseName = data.CourseName || ''
    model.StartTime = data.StartTime || ''
    model.EndTime = data.EndTime || ''
    
  } catch (error) {
    message.error('加载作业数据失败')
    console.error(error)
  }
}

// 重置表单
function resetForm() {
  model.HomeworkName = ''
  model.CourseName = ''
  model.StartTime = ''
  model.EndTime = ''
  formRef.value?.clearValidate()
}

// 取消操作
function handleCancel() {
  emit('update:visible', false)
  resetForm()
}

// 确认提交
const handleOk = async () => {
  try {
    await formRef.value?.validateFields()
  } catch (error) {
    console.error('表单验证失败:', error)
    return
  }
  
  confirmLoading.value = true
  try {
    // 确保日期字段在提交前是正确的格式
    const submitData = {
      HomeworkName: model.HomeworkName,
      CourseName: model.CourseName,
      StartTime: model.StartTime ? model.StartTime : '',
      EndTime: model.EndTime ? model.EndTime : '',
      ...(isEdit.value && currentId.value ? { ID: currentId.value } : {})
    }
    
    const res = await axios.post('/api/homework/SavehomeWork', submitData)
    console.log("res:",res)

    if (res&&res.success) {
      message.success(isEdit.value ? '编辑成功' : '添加成功')
      emit('update:visible', false)
      emit('success')
      resetForm()
    } else {
      message.error(res.data.msg || '保存失败')
    }
  } catch (error) {
    message.error('请求失败')
    console.error(error)
  } finally {
    confirmLoading.value = false
  }
}

</script>

<style scoped lang="less">
</style>