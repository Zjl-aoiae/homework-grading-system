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
            </a-table>
     </div>
    </div>
</template>
<script setup>
    import axios from '@/axios'
    import { ref, reactive } from 'vue'

    const dataSource = ref([
        { ID: "", Name: "作业1", ApiType: "作业类型", AuthorizeLevel: "授权等级" }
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
            title: "作业名称",
            dataIndex: "Name",
            width: 285,
        },
        {
            title: "作业类型",
            dataIndex: "ApiType",
            key: "ApiType",
            width: 150,
        },
    ]);
</script>
<style>
</style>