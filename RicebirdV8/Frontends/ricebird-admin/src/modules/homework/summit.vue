<template>
    <div id="edit-content" class="tab-page-container">
         <a-tabs>
            <template #leftExtra>
                <div class="page-title-area">
                    作业提交
                </div>
            </template>
            <a-tab-pane key="1" tab="编辑页面">
            </a-tab-pane>
            <template #rightExtra>
            <div style="display:flex; align-items:center; gap:8px;">
                <a-button type="primary" @click="editItem(app.GUID_EMPTY)">编辑</a-button>
            </div>
        </template>
        </a-tabs>
        <a-row :gutter="16" class="page-pane no-padding-bottom">
            <a-col span="19">
                <a-card>
                    <!-- 作业标题区域 -->
                    <a-input 
                        size="large" 
                        placeholder="请输入作业标题" 
                        v-model:value="homeworkItem.Topic" 
                        style="margin-bottom: 8px;"
                    />
                    <a-input 
                        class="optional" 
                        placeholder="请输入作业副标题（选填）" 
                        v-model:value="homeworkItem.SubTopic" 
                        style="margin-bottom: 16px;"
                    />
                    
                    <!-- 文本输入框替换富文本编辑器 -->
                    <div class="optional">
                        <a-textarea 
                            v-model:value="homeworkItem.Content" 
                            placeholder="请输入作业内容" 
                            :rows="15" 
                            style="width: 100%" 
                        />
                    </div>
                </a-card>
            </a-col>
            <a-col span="5">
                <a-card>
                    <a-form 
                        layout="vertical" 
                        :model="homeworkItem"
                        :rules="formRules"  
                        ref="formRef"     
                    >
                        <!-- 替换 h1 为 AntD 标题组件 -->
                        <a-typography-title >基本信息</a-typography-title>
                        
                        <a-form-item label="提交人" name="SubmitterName">
                            <a-input v-model:value="homeworkItem.SubmitterName" placeholder="请输入提交人姓名" />
                        </a-form-item>
                        
                        <a-form-item label="班级" name="ClassName">
                            <a-input v-model:value="homeworkItem.ClassName" placeholder="请输入班级" />
                        </a-form-item>
                        
                        <!-- 作业名称（从路由获取，只读） -->
                        <a-form-item label="所属作业">
                            <a-input 
                                v-model:value="homeworkItem.HomeworkName" 
                                disabled 
                                placeholder="未关联作业"
                            />
                        </a-form-item>
                       
                        <a-form-item> 
                            <a-space>
                                <!-- 提交按钮：主按钮，绑定loading -->
                                <a-button type="primary" @click="submit()" :loading="loading">提交</a-button>
                                <!-- 取消按钮：默认样式，区分提交 -->
                                <a-button @click="cancel()" :loading="loading">取消</a-button>
                            </a-space>
                        </a-form-item>
                    </a-form>
                </a-card>
            </a-col>
        </a-row>
    </div>
</template>

<script setup>
import axios from '@/axios';
import { reactive, ref, onMounted } from 'vue';
import { useRoute,useRouter } from 'vue-router'
import { message, Form } from 'ant-design-vue';
import app from '@/app'

const route = useRoute();
const router = useRouter();
// 定义缺失的变量
const loading = ref(false);          // 按钮loading状态
const formRef = ref();              // 表单引用

// 表单校验规则
const formRules = {
    SubmitterName: [{ required: true, message: '请输入提交人姓名', trigger: 'blur' }],
    ClassName: [{ required: true, message: '请输入班级', trigger: 'blur' }],
};

// 作业数据对象（补充默认值，移除硬编码）
let homeworkItem = reactive({
    Topic: "",
    SubTopic: "",
    Content: "",
    SubmitterName: "",
    ClassName: "6年级1班",  
    HomeworkName: ""
});


// 页面挂载时：从路由获取作业名称，若为编辑页则加载已有数据
onMounted(() => {
    // 从路由获取作业名称
    if (route.query.HomeworkName) {
        homeworkItem.HomeworkName = route.query.HomeworkName;
    }
    // 若有作业ID（编辑场景），加载已有数据
    if (route.query.HomeworkItemId) {
        // loadHomeworkData(route.query.HomeworkItemId); // 可扩展编辑逻辑
    }
});

// 取消：返回作业列表页
async function cancel() {
    await router.push({
        path: '/manage/homework/list_student',
    });
}

async function submit() {
    // 先做前端表单校验
    try {
        await formRef.value.validateFields();
    } catch (error) {
        return;
    }
    
    // 验证文本内容
    if (!homeworkItem.Content || homeworkItem.Content.trim() === '') {
        message.error('请填写作业内容');
        return;
    }

    loading.value = true; // 开启loading，防重复提交
    try {
        // 直接使用文本内容，无需处理富文本
        const submitData = {
            ...homeworkItem
        };
        
        const msg = await axios.post('/api/homeworkItem/SaveHomeworkItem', submitData);
        
        if (msg && msg.success) {
            message.success('作业提交成功！');
            // 提交成功后跳回列表页
            setTimeout(() => {
                cancel(); // 复用取消的跳转逻辑
            }, 1000);
        } else {
            message.error(msg?.msg || '提交失败，后端返回异常！');
        }
    } catch (err) {
        apiFailedShown.value = true;
        message.error('作业提交失败：' + (err.message || '网络异常，请重试'));
        console.error('homework submit error:', err);
    } finally {
        loading.value = false; // 关闭loading
    }
}

</script>

<style scoped>
.tab-page-container {
    height: 100%;
    display: flex;
    flex-direction: column;
    padding: 16px;
}

.page-title-area {
    font-size: 18px;
    font-weight: 500;
    margin-bottom: 8px;
}

.page-pane {
    flex: 1;
    overflow: auto;
}

.optional {
    margin-top: 8px;
}
</style>