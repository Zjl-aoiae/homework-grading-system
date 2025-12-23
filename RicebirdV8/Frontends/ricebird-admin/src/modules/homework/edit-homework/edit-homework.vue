<template>
    <a-modal 
        :open="visible"
        :title="isEdit ? '编辑作业' : '新增作业'"
        :confirm-loading="confirmLoading"
        @ok="handleOk"
        @cancel="handleCancel"
        :width="600"
    >
        <a-form  :model="model" layout="vertical" ref="formRef" class="form">
            
            <a-form-item label="作业名称" name="Name">
                <a-input v-model:value="model.HomeworkName" placeholder="作业名称" />
            </a-form-item>

            <a-form-item label="课程名称" name="CourseName">
                <a-input v-model:value="model.CourseName" placeholder="课程名称" />
            </a-form-item>

            <a-row>
                <a-col span="12">
                    <a-form-item label="开始时间" name="StartTime">
                        <a-date-picker v-model:value="model.StartTime" style="width:100%" />
                    </a-form-item>
                </a-col>
                <a-col span="12">
                    <a-form-item label="结束时间" name="EndTime">
                        <a-date-picker v-model:value="model.EndTime" style="width:100%" />
                    </a-form-item>
                </a-col>
            </a-row>
        </a-form>
    </a-modal>
</template>

<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import { message } from 'ant-design-vue'
import axios from 'axios'

interface HomeworkName{
  HomeworkName: string
  CourseName:string
  StartTime: string
  EndTime: string  
}


const props = defineProps<
    {
        visible: boolean
        HomeworkId?: string
    }
>()


const emit = defineEmits<{
  (e: 'update:visible', value: boolean): void
  (e: 'success'): void
}>()

const formRef = ref()
const confirmLoading = ref(false)
const isEdit = ref(false)
const currentId = ref<string>('')

const model = reactive<HomeworkName>({
  HomeworkName: '',
  CourseName:'',
  StartTime: '',
  EndTime:'',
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
    
    if (data.success) {
      model.HomeworkName = data.data.CourseName || ''
      model.StartTime = data.data.StartTime || ''
      model.EndTime = data.data.EndTimr || ''
    } else {
      message.error(data.msg || '加载课作业数据失败')
    }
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
async function handleOk() {
  try {
    await formRef.value.validateFields()
  } catch (error) {
    return
  }
  
  confirmLoading.value = true
  try {
    const submitData = {
      HomeworkName: model.HomeworkName,
      CourseName:model.CourseName,
      StartTime: model.StartTime,
      EndTime: model.EndTime,
      ...(isEdit.value && currentId.value ? { ID: currentId.value } : {})
    }
    
    const { data } = await axios.post('/api/homework/SavehomeWork', submitData)
    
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

<style scoped lang="less">
</style>