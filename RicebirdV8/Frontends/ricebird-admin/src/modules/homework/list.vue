<template>
<div id="homework-list" class="tab-page-container">
    <a-tabs>
        <template #leftExtra>
            <div class="page-title-area">
                作业列表
            </div>
        </template>
        <!-- <template #rightExtra>
            <div style="display:flex; align-items:center; gap:8px;">
                <a-button type="primary" @click="editItem(app.GUID_EMPTY)" v-if="app.succeed('保存作业')"><a-icon icon="plus-outlined" /> 添加作业</a-button>
            </div>
        </template> -->
    </a-tabs>
     <div class="page-pane no-padding-bottom">
        <a-space class="searcher-area">
            <a-input placeholder="请输入作业名称" class="searcher" v-model:value="params.Name"></a-input> 
            <a-button type="primary">搜索</a-button>
            <a-button type="primary" @click="editItem(app.GUID_EMPTY)" v-if="app.succeed('保存作业')"><a-icon icon="plus-outlined" /> 添加作业</a-button>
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
                        <span class="a-btn" v-if="app.succeed('保存菜单')" @click="editItem(record.ID)">[编辑]</span>
                        <span class="a-btn" v-if="app.succeed('删除菜单')" @click="removeItem(record.ID)">[删除]</span>
                    </template>
            </template>
        </a-table>
        <editHomework ref="editorRef" />
     </div>
</div>
</template>

<script setup>
    import axios from '@/axios'
    import app from '@/app'
    import { SyncOutlined } from '@ant-design/icons-vue'
    import editHomework from './edit-homework/edit-homework.vue';
    import { ref, reactive } from 'vue'

    const dataSource = ref([
        { ID: "100", Name: "作业1", CreateTime: "2023-01-01", AuthorizeLevel: "授权等级" }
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
    const columns = ref([
    {
        title: "作业ID",
        dataIndex: "ID",
        width: 100,
    },
    {
        title: "作业名称",
        dataIndex: "Name",
        width: 200,
    },
    {
        title: "创建时间",
        dataIndex: "CreateTime",
        key: "CreateTime",
        width: 200,
    },
    {
        title: "作业开始时间",
        dataIndex: "StartTime",
        key: "StartTime",
        width: 200,
    },
    {
        title: "作业结束时间",
        dataIndex: "EndTime",
        key: "EndTime",
        width: 200,
    },
    {
        title: "课程名称",
        dataIndex: "CourseName",
        key: "CourseName",
        width: 200,
    },
    {
        title: "已提交数量",
        dataIndex: "SubmitCount",
        key: "SubmitCount",
        width: 200,
    },
    {
        title: "操作",
        dataIndex: "operation",
        key: "operation",
        width: 200,
    },
]);

async function removeItem(id) {
    let confirm = await app.modals.removeConfirm("是否要删除此项，该操作无法还原。");
    if (!confirm) return;
    let msg = await axios.post("/api/menu/RemoveMenu", { id });
    if (!msg.success) {
        message.error(msg.msg);
    } else {
        message.success("成功删除");
    }
    load();
}

const editorRef = ref();
async function editItem (userId) {
    if (!editorRef.value || !editorRef.value.showModal) return;
    await editorRef.value.showModal(userId);
    await load();
}
</script>

<style>
</style>