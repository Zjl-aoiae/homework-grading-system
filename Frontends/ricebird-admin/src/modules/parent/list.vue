<template>
  <div class="parent-manage-container">
    <a-card :bordered="false">
      <!-- 搜索栏 -->
      <div class="search-bar">
        <a-space>
          <a-input
            v-model:value="searchForm.keyword"
            placeholder="请输入家长姓名或手机号"
            style="width: 250px"
            @press-enter="handleSearch"
          >
            <template #prefix>
              <search-outlined />
            </template>
          </a-input>
          <a-button type="primary" @click="handleSearch">
            <search-outlined />
            搜索
          </a-button>
          <a-button @click="handleReset">重置</a-button>
          <a-button type="primary" @click="handleAdd">
            <plus-outlined />
            新增家长
          </a-button>
        </a-space>
      </div>

      <!-- 数据表格 -->
      <a-table
        :columns="columns"
        :data-source="dataSource"
        :loading="loading"
        :pagination="pagination"
        :row-key="(record) => record.id"
        @change="handleTableChange"
        class="parent-table"
      >
        <template #bodyCell="{ column, record }">
          <template v-if="column.key === 'avatar'">
            <a-avatar :src="record.avatar" :size="40">
              <template #icon>
                <user-outlined />
              </template>
            </a-avatar>
          </template>

          <template v-if="column.key === 'status'">
            <a-tag :color="record.status === 1 ? 'green' : 'red'">
              {{ record.status === 1 ? '正常' : '禁用' }}
            </a-tag>
          </template>

          <template v-if="column.key === 'action'">
            <a-space>
              <a-button type="link" size="small" @click="handleEdit(record)">
                编辑
              </a-button>
              <a-button type="link" size="small" @click="handleView(record)">
                查看
              </a-button>
              <a-popconfirm
                title="确定要删除该家长吗?"
                @confirm="handleDelete(record)"
                ok-text="确定"
                cancel-text="取消"
              >
                <a-button type="link" size="small" danger>
                  删除
                </a-button>
              </a-popconfirm>
            </a-space>
          </template>
        </template>
      </a-table>
    </a-card>

    <!-- 新增/编辑弹窗 -->
    <a-modal
      v-model:visible="modalVisible"
      :title="modalTitle"
      :width="700"
      @ok="handleSubmit"
      @cancel="handleCancel"
    >
      <a-form
        ref="formRef"
        :model="formData"
        :rules="formRules"
        :label-col="{ span: 5 }"
        :wrapper-col="{ span: 17 }"
      >
        <a-form-item label="家长姓名" name="name">
          <a-input v-model:value="formData.name" placeholder="请输入家长姓名" />
        </a-form-item>

        <a-form-item label="性别" name="gender">
          <a-radio-group v-model:value="formData.gender">
            <a-radio :value="1">男</a-radio>
            <a-radio :value="2">女</a-radio>
          </a-radio-group>
        </a-form-item>

        <a-form-item label="手机号" name="phone">
          <a-input v-model:value="formData.phone" placeholder="请输入手机号" />
        </a-form-item>

        <a-form-item label="邮箱" name="email">
          <a-input v-model:value="formData.email" placeholder="请输入邮箱" />
        </a-form-item>

        <a-form-item label="身份证号" name="idCard">
          <a-input v-model:value="formData.idCard" placeholder="请输入身份证号" />
        </a-form-item>

        <a-form-item label="关系" name="relationship">
          <a-select v-model:value="formData.relationship" placeholder="请选择与学生关系">
            <a-select-option value="父亲">父亲</a-select-option>
            <a-select-option value="母亲">母亲</a-select-option>
            <a-select-option value="爷爷">爷爷</a-select-option>
            <a-select-option value="奶奶">奶奶</a-select-option>
            <a-select-option value="外公">外公</a-select-option>
            <a-select-option value="外婆">外婆</a-select-option>
            <a-select-option value="其他">其他</a-select-option>
          </a-select>
        </a-form-item>

        <a-form-item label="职业" name="occupation">
          <a-input v-model:value="formData.occupation" placeholder="请输入职业" />
        </a-form-item>

        <a-form-item label="工作单位" name="workplace">
          <a-input v-model:value="formData.workplace" placeholder="请输入工作单位" />
        </a-form-item>

        <a-form-item label="家庭住址" name="address">
          <a-textarea
            v-model:value="formData.address"
            placeholder="请输入家庭住址"
            :rows="3"
          />
        </a-form-item>

        <a-form-item label="状态" name="status">
          <a-radio-group v-model:value="formData.status">
            <a-radio :value="1">正常</a-radio>
            <a-radio :value="0">禁用</a-radio>
          </a-radio-group>
        </a-form-item>

        <a-form-item label="备注" name="remark">
          <a-textarea
            v-model:value="formData.remark"
            placeholder="请输入备注信息"
            :rows="3"
          />
        </a-form-item>
      </a-form>
    </a-modal>

    <!-- 查看详情弹窗 -->
    <a-modal
      v-model:visible="detailVisible"
      title="家长详情"
      :width="700"
      :footer="null"
    >
      <a-descriptions :column="2" bordered>
        <a-descriptions-item label="家长姓名">
          {{ detailData.name }}
        </a-descriptions-item>
        <a-descriptions-item label="性别">
          {{ detailData.gender === 1 ? '男' : '女' }}
        </a-descriptions-item>
        <a-descriptions-item label="手机号">
          {{ detailData.phone }}
        </a-descriptions-item>
        <a-descriptions-item label="邮箱">
          {{ detailData.email }}
        </a-descriptions-item>
        <a-descriptions-item label="身份证号">
          {{ detailData.idCard }}
        </a-descriptions-item>
        <a-descriptions-item label="关系">
          {{ detailData.relationship }}
        </a-descriptions-item>
        <a-descriptions-item label="职业">
          {{ detailData.occupation }}
        </a-descriptions-item>
        <a-descriptions-item label="工作单位">
          {{ detailData.workplace }}
        </a-descriptions-item>
        <a-descriptions-item label="家庭住址" :span="2">
          {{ detailData.address }}
        </a-descriptions-item>
        <a-descriptions-item label="状态">
          <a-tag :color="detailData.status === 1 ? 'green' : 'red'">
            {{ detailData.status === 1 ? '正常' : '禁用' }}
          </a-tag>
        </a-descriptions-item>
        <a-descriptions-item label="创建时间" :span="2">
          {{ detailData.createTime }}
        </a-descriptions-item>
        <a-descriptions-item label="备注" :span="2">
          {{ detailData.remark }}
        </a-descriptions-item>
      </a-descriptions>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue';
import { message } from 'ant-design-vue';
import {
  SearchOutlined,
  PlusOutlined,
  UserOutlined,
} from '@ant-design/icons-vue';
import type { TableProps } from 'ant-design-vue';

// 定义数据类型
interface ParentItem {
  id: number;
  name: string;
  gender: number;
  phone: string;
  email: string;
  idCard: string;
  relationship: string;
  occupation: string;
  workplace: string;
  address: string;
  status: number;
  remark: string;
  avatar?: string;
  createTime?: string;
}

// 搜索表单
const searchForm = reactive({
  keyword: '',
});

// 表格列定义
const columns = [
  {
    title: '头像',
    key: 'avatar',
    width: 80,
    align: 'center',
  },
  {
    title: '家长姓名',
    dataIndex: 'name',
    key: 'name',
    width: 120,
  },
  {
    title: '性别',
    dataIndex: 'gender',
    key: 'gender',
    width: 80,
    customRender: ({ text }: any) => (text === 1 ? '男' : '女'),
  },
  {
    title: '手机号',
    dataIndex: 'phone',
    key: 'phone',
    width: 130,
  },
  {
    title: '关系',
    dataIndex: 'relationship',
    key: 'relationship',
    width: 100,
  },
  {
    title: '职业',
    dataIndex: 'occupation',
    key: 'occupation',
    width: 120,
  },
  {
    title: '状态',
    key: 'status',
    width: 100,
    align: 'center',
  },
  {
    title: '创建时间',
    dataIndex: 'createTime',
    key: 'createTime',
    width: 180,
  },
  {
    title: '操作',
    key: 'action',
    width: 200,
    align: 'center',
    fixed: 'right',
  },
];

// 表格数据
const dataSource = ref<ParentItem[]>([]);
const loading = ref(false);

// 分页配置
const pagination = reactive({
  current: 1,
  pageSize: 10,
  total: 0,
  showSizeChanger: true,
  showQuickJumper: true,
  showTotal: (total: number) => `共 ${total} 条`,
});

// 弹窗相关
const modalVisible = ref(false);
const modalTitle = ref('新增家长');
const formRef = ref();

// 表单数据 - 新建时为空
const formData = reactive<Partial<ParentItem>>({
  name: '',
  gender: 1,
  phone: '',
  email: '',
  idCard: '',
  relationship: '',
  occupation: '',
  workplace: '',
  address: '',
  status: 1,
  remark: '',
});

// 表单验证规则
const formRules = {
  name: [{ required: true, message: '请输入家长姓名', trigger: 'blur' }],
  gender: [{ required: true, message: '请选择性别', trigger: 'change' }],
  phone: [
    { required: true, message: '请输入手机号', trigger: 'blur' },
    { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的手机号', trigger: 'blur' },
  ],
  email: [
    { type: 'email', message: '请输入正确的邮箱地址', trigger: 'blur' },
  ],
  idCard: [
    { pattern: /(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/, message: '请输入正确的身份证号', trigger: 'blur' },
  ],
  relationship: [{ required: true, message: '请选择与学生关系', trigger: 'change' }],
};

// 详情弹窗
const detailVisible = ref(false);
const detailData = ref<Partial<ParentItem>>({});

// 获取数据列表
const getDataList = async () => {
  loading.value = true;
  try {
    // TODO: 调用实际API
    // const res = await api.getParentList({
    //   keyword: searchForm.keyword,
    //   page: pagination.current,
    //   pageSize: pagination.pageSize,
    // });
    // dataSource.value = res.data.list;
    // pagination.total = res.data.total;

    // 模拟数据
    setTimeout(() => {
      dataSource.value = [];
      pagination.total = 0;
      loading.value = false;
    }, 500);
  } catch (error) {
    message.error('获取数据失败');
    loading.value = false;
  }
};

// 搜索
const handleSearch = () => {
  pagination.current = 1;
  getDataList();
};

// 重置
const handleReset = () => {
  searchForm.keyword = '';
  pagination.current = 1;
  getDataList();
};

// 表格变化
const handleTableChange: TableProps['onChange'] = (pag) => {
  pagination.current = pag.current || 1;
  pagination.pageSize = pag.pageSize || 10;
  getDataList();
};

// 新增
const handleAdd = () => {
  modalTitle.value = '新增家长';
  // 重置表单为空数据
  Object.assign(formData, {
    name: '',
    gender: 1,
    phone: '',
    email: '',
    idCard: '',
    relationship: '',
    occupation: '',
    workplace: '',
    address: '',
    status: 1,
    remark: '',
  });
  modalVisible.value = true;
};

// 编辑
const handleEdit = (record: ParentItem) => {
  modalTitle.value = '编辑家长';
  Object.assign(formData, record);
  modalVisible.value = true;
};

// 查看
const handleView = (record: ParentItem) => {
  detailData.value = { ...record };
  detailVisible.value = true;
};

// 删除
const handleDelete = async (record: ParentItem) => {
  try {
    // TODO: 调用实际API
    // await api.deleteParent(record.id);
    message.success('删除成功');
    getDataList();
  } catch (error) {
    message.error('删除失败');
  }
};

// 提交表单
const handleSubmit = async () => {
  try {
    await formRef.value.validate();
    // TODO: 调用实际API
    // if (formData.id) {
    //   await api.updateParent(formData);
    // } else {
    //   await api.createParent(formData);
    // }
    message.success(formData.id ? '编辑成功' : '新增成功');
    modalVisible.value = false;
    getDataList();
  } catch (error) {
    console.error('表单验证失败:', error);
  }
};

// 取消
const handleCancel = () => {
  formRef.value?.resetFields();
  modalVisible.value = false;
};

// 页面加载
onMounted(() => {
  getDataList();
});
</script>

<style scoped lang="less">
.parent-manage-container {
  padding: 20px;

  .search-bar {
    margin-bottom: 20px;
  }

  .parent-table {
    :deep(.ant-table) {
      font-size: 14px;
    }
  }
}
</style>
