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
        </a-tabs>
        <a-row :gutter="16" class="page-pane no-padding-bottom">
            <a-col span="19">
                <a-card>
                    <a-input size="large" placeholder="文章标题" v-model:value="homeworkItem.Topic" />
                    <a-input class="optional" placeholder="文章的副标题" v-model:value="homeworkItem.SubTopic" />
                    
                    <div class="optional" >
                        <ueditor v-model="homeworkItem.Content" style="width: 100%" height="800" :topOffset="0" />
                    </div>
                </a-card>
            </a-col>
            <a-col span="5">
                <a-card>
                    <a-form layout="vertical">
                        <h1>基本信息</h1>
                        <a-form-item label="提交人">
                            <a-input v-model:value="homeworkItem.SubmitterName" />
                        </a-form-item>
                       
                        <a-form-item> 
                            <a-space>
                                <a-button type="primary" @click="submit" >提交</a-button>
                                <a-button type="primary" @click="cancel" >取消</a-button>
                                <!-- <a-button @click="createNew()">新建文章</a-button> -->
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
import { useRoute, useRouter } from 'vue-router'
import { message } from 'ant-design-vue';
import app from '@/app';

const router = useRouter();
const route  = useRoute();
const apiFailedShown = ref(false)


let homeworkItem = reactive({
    Topic:"",
    SubTopic:"",
    Content:"",
    SubmitterName:"",
    ClassName:"6年级1班",
    HomeworkName:""
});

// 跳转至提交作业列表页
async function cancel (){
     // 检测是否有未保存的内容，避免丢失
    if (hasUnsavedChanges()) {
        const confirm = await app.modals.confirm({
        title: "提示",
        content: "你有未保存的作业内容，确定要取消并返回列表吗？",
        });
    if (!confirm) return; // 用户取消，则不跳转
    }

  try {
    
    await router.push({
      path: '/manage/homework/list_student', 
    });
  } catch (err) {
    console.error('返回作业列表失败：', err);
    message.error('跳转失败，请重试或联系管理员');
  }
}

function hasUnsavedChanges() {
  // 示例：判断作业标题/内容是否有输入但未提交
  return !!homeworkItem.Topic || !!homeworkItem.Content || !!homeworkItem.SubmitterName;
}

async function submit () {
        try {
            console.log(route.query.HomeworkName);  
            // 构建请求参数 - 只传有值的参数
            const queryParams = {}
            if (route.query.HomeworkName) {
                queryParams.HomeworkName = route.query.HomeworkName;
                homeworkItem.HomeworkName = route.query.HomeworkName;
            }
            if (homeworkItem.SubmitterName)queryParams.SubmitterName = homeworkItem.SubmitterName;
            queryParams.ClassName=homeworkItem.ClassName;
            queryParams.Content=homeworkItem.Content; 
                     
            const msg = await axios.post('/api/homeworkItem/SaveHomeworkItem', queryParams)
            if (msg&& msg.success) {            
                message.success('保存成功！')
            } else {
                message.error(msg?.msg || '保存失败，后端返回异常！')
            }
               
        } catch (err) {
            if (!apiFailedShown.value) {
                message.error('无法连接到后端 API（提交列表），已切换到本地示例数据')
                console.error('homework summit_list_student API error:', err)
                apiFailedShown.value = true
            }
        }
    }
// onMounted(() => {
//   console.log('挂载后完整route：', route); // 看query是否有HomeworkName
//   console.log('挂载后HomeworkName：', route.query.HomeworkName);
//   console.log('URL原生参数：', window.location.search); // 原生JS解析，对比结果
// });
</script>