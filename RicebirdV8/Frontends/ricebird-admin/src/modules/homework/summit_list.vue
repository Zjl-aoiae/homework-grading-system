<template>
    <div id="homework-summit-list" class="tab-page-container">
        <a-tabs>
            <template #leftExtra>
                <div class="page-title-area">
                    提交作业
                </div>
            </template>
        </a-tabs>
    <div class="page-pane no-padding-bottom">
        <a-space class="searcher-area">
            <a-input placeholder="请输入作业名称" class="searcher" v-model:value="params.Name"></a-input> 
            <a-button type="primary">搜索</a-button>
        </a-space>
        <a-table class="table-area" :columns="columns" :pagination="false"  :data-source="dataSource">
            <template #headerCell="{ column }">
                <template v-if="column.key === 'operation'">
                    <span>
                        <div class="reflush" @click="load" v-if="app.succeed('重新加载菜单')">
                            <sync-outlined />刷新
                        </div>
                    </span>
                </template>
            </template>
                <template #bodyCell="{ column, text, record }">
                    <template v-if="column.key === 'operation'">
                        <span class="a-btn" v-if="app.succeed('保存菜单')" @click="editItem(record.ID)">[修改得分]</span>
                    </template>
                </template>
        </a-table>
     </div>
    <!-- 编辑得分模态 -->
    <a-modal v-model:open="scoreModalOpen" title="修改得分" :okText="'保存'" :cancelText="'取消'" @ok="saveScore" :confirmLoading="savingScore">
        <div style="padding: 8px 0">
            <a-form-item label="得分">
                <a-input-number v-model:value="scoreValue" :min="0" :max="100" style="width:100%" />
            </a-form-item>
        </div>
    </a-modal>
    </div>
</template>
<script setup>
    import axios from '@/axios'
    import { ref, reactive } from 'vue'
    import app from '@/app'
    import { message } from 'ant-design-vue'
    const dataSource = ref([
        { ID: "", Homework_Name: "作业1", ApiType: "作业类型", AuthorizeLevel: "授权等级" }
    ]);
    const params = reactive({
        Name: "",
        Code: "",
        page:1,
        pageSize: 99999
    });
// 加载作业列表数据
    async function load () {
    let msg = await axios.get('/homework/list', params);
        dataSource.value = msg.data;
    }
    
    // 编辑得分相关状态
    const scoreModalOpen = ref(false)
    const editingId = ref("")
    const scoreValue = ref(0)
    const savingScore = ref(false)
    const   SCORE_SAVE_API = '/homework/score' // 如需调整，请修改此处

    function editItem(id) {
        // 找到记录并打开 modal
        const rec = dataSource.value.find(r => r.ID === id)
        editingId.value = id
        scoreValue.value = (rec && (rec.Score !== undefined)) ? rec.Score : 0
        scoreModalOpen.value = true
    }

    async function saveScore() {
        try {
            savingScore.value = true
            const payload = { ID: editingId.value, Score: scoreValue.value }
            const res = await axios.post(SCORE_SAVE_API, payload)
            savingScore.value = false
            if (!res || res.success === false) {
                message.error(res?.msg || '保存得分失败')
                return
            }
            // 更新本地表格数据
            const rec = dataSource.value.find(r => r.ID === editingId.value)
            if (rec) rec.Score = scoreValue.value
            scoreModalOpen.value = false
            message.success('得分已保存')
        } catch (e) {
            savingScore.value = false
            console.error(e)
            message.error('保存得分出错')
        }
    }
    const columns = ref([
    {
        title: "ID",
        dataIndex: "ID",
        width: 100,
    },
    {
        title: "作业名称",
        dataIndex: "Homework_Name",
        width: 285,
    },
    {
        title: "提交人",
        dataIndex: "SubmitterName",
        key: "SubmitterName",
        width: 150,
    },
    {
        title: "班级名称",
        dataIndex: "ClassName,",
        key: "ClassName,",
        width: 150,
    },        
    {
        title: "提交时间",
        dataIndex: "SubmitTime,",
        key: "SubmitTime,",
        width: 150,
    },
    {
        title: "修改次数",
        dataIndex: "RevisionCount,",
        key: "RevisionCount,",
        width: 150,
    },
    {
        title: "得分",
        dataIndex: "Score,",
        key: "Score,",
        width: 150,
    },
    {
    title: "操作",
    dataIndex: "operation",
    key: "operation",
    width: 200,
    },
    ]);
</script>
<style>
</style>