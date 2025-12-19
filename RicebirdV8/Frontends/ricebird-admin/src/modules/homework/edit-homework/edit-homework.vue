<template>
    <a-modal :attrs="$attrs" v-model:open="open" destroyOnClose :maskClosable="false">
        <a-form :rules="rules" :model="model" layout="vertical" ref="formRef" class="form">
            <a-alert class="error" v-if="errors.length" type="error" showIcon :message="`保存作业时发生错误：`">
                <template #description>
                    <ul>
                        <li v-for="(v, k) in errors" :key="k">{{ v }}</li>
                    </ul>
                </template>
            </a-alert>

            <a-form-item label="作业ID" name="ID">
                <a-input v-model:value="model.ID" placeholder="作业ID（只读或新建时留空）" />
            </a-form-item>

            <a-form-item label="作业名称" name="Name">
                <a-input v-model:value="model.Name" placeholder="作业名称" />
            </a-form-item>

            <a-form-item label="课程名称" name="CourseName">
                <a-input v-model:value="model.CourseName" placeholder="课程名称" />
            </a-form-item>

            <a-row>
                <a-col span="12">
                    <a-form-item label="创建时间" name="CreateTime">
                        <a-date-picker v-model:value="model.CreateTime" style="width:100%" />
                    </a-form-item>
                </a-col>
            </a-row>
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
        <template #footer>
            <a-button key="back" @click="onCancel">取消</a-button>
            <a-button key="submit" type="primary" :loading="loading" @click="onOk">提交</a-button>
        </template>
    </a-modal>
</template>

<script setup>
import app from '@/app'
import { ref, reactive } from 'vue'
import useModal from '@/components/modals/useModal'
import axios from '@/axios'
import { message } from 'ant-design-vue'

// useModal 驱动的 modal 状态与行为
const {
    open, loading,
    onOk, onCancel,
    close, showModal
} = useModal(onOpen, processor);

// 空模型
const emptyModel = {
    ID: app.GUID_EMPTY,
    Name: "",
    CourseName: "",
    CreateTime: null,
    StartTime: null,
    EndTime: null
}

const model = reactive({ ...emptyModel })
const rules = { Name: { required: true } }
const formRef = ref(null)
const errors = ref([])

function bindModel(input) {
    if (!input) {
        Object.assign(model, emptyModel)
        return
    }
    Object.assign(model, emptyModel, input)
}

async function onOpen(input) {
    errors.value = []
    // 若传入 ID，则从后端加载
    if (input && input.ID && input.ID !== app.GUID_EMPTY) {
        try {
            const res = await axios.get('/homework/get', { id: input.ID })
            if (res && res.data) bindModel(res.data)
        } catch (e) {
            console.error(e)
        }
    } else {
        bindModel(input)
    }
}

async function processor() {
    try {
        if (formRef.value && formRef.value.validate) {
            await formRef.value.validate()
        }
        const payload = Object.assign({}, model)
        const res = await axios.post('/homework/save', payload)
        if (!res || res.success === false) {
            errors.value = res?.errorStrings || [res?.msg || '保存失败']
            return
        }
        message.success('保存成功')
        close()
    } catch (err) {
        console.error(err)
        errors.value = [err?.message || '保存出错']
    }
}

defineExpose({ showModal })
</script>

<style scoped lang="less">
</style>