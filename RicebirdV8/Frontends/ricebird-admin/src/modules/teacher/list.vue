<template>
  <div class="teacher-container">
    <div class="header-actions">
      <a-button type="primary" @click="handleAdd">
        <template #icon><PlusOutlined /></template>
        新增教师
      </a-button>
    </div>

    <a-table
      :columns="columns"
      :data-source="teacherList"
      :loading="loading"
      :pagination="pagination"
      @change="handleTableChange"
      row-key="id"
    >
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'gender'">
          {{ record.gender === 1 ? '男' : record.gender === 2 ? '女' : '未知' }}
        </template>
        
        <template v-if="column.key === 'status'">
          <a-tag :color="record.status === 1 ? 'green' : 'red'">
            {{ record.status === 1 ? '在职' : '离职' }}
          </a-tag>
        </template>

        <template v-if="column.key === 'action'">
          <a-space>
            <a-button type="link" size="small" @click="handleEdit(record)">
              编辑
            </a-button>
            <a-button type="link" size="small" danger @click="handleDelete(record)">
              删除
            </a-button>
          </a-space>
        </template>
      </template>
    </a-table>

    <!-- 新增/编辑弹窗 -->
    <a-modal
      v-model:open="modalVisible"
      :title="modalTitle"
      :width="600"
      @ok="handleSubmit"
      @cancel="handleCancel"
    >
      <a-form
        ref="formRef"
        :model="formData"
        :rules="rules"
        :label-col="{ span: 6 }"
        :wrapper-col="{ span: 16 }"
      >
        <a-form-item label="工号" name="employeeNo">
          <a-input v-model:value="formData.employeeNo" placeholder="请输入工号" />
        </a-form-item>

        <a-form-item label="姓名" name="name">
          <a-input v-model:value="formData.name" placeholder="请输入姓名" />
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

        <a-form-item label="学科" name="subject">
          <a-input v-model:value="formData.subject" placeholder="请输入任教学科" />
        </a-form-item>

        <a-form-item label="职称" name="title">
          <a-select v-model:value="formData.title" placeholder="请选择职称">
            <a-select-option value="助教">助教</a-select-option>
            <a-select-option value="讲师">讲师</a-select-option>
            <a-select-option value="副教授">副教授</a-select-option>
            <a-select-option value="教授">教授</a-select-option>
          </a-select>
        </a-form-item>

        <a-form-item label="状态" name="status">
          <a-radio-group v-model:value="formData.status">
            <a-radio :value="1">在职</a-radio>
            <a-radio :value="0">离职</a-radio>
          </a-radio-group>
        </a-form-item>

        <a-form-item label="备注" name="remark">
          <a-textarea 
            v-model:value="formData.remark" 
            placeholder="请输入备注"
            :rows="3"
          />
        </a-form-item>
      </a-form>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue';
import { message, Modal } from 'ant-design-vue';
import { PlusOutlined } from '@ant-design/icons-vue';
import type { FormInstance } from 'ant-design-vue';

// 表格列定义
const columns = [
  {
    title: '工号',
    dataIndex: 'employeeNo',
    key: 'employeeNo',
    width: 120,
  },
  {
    title: '姓名',
    dataIndex: 'name',
    key: 'name',
    width: 120,
  },
  {
    title: '性别',
    key: 'gender',
    dataIndex: 'gender',
    width: 80,
  },
  {
    title: '手机号',
    dataIndex: 'phone',
    key: 'phone',
    width: 130,
  },
  {
    title: '邮箱',
    dataIndex: 'email',
    key: 'email',
    width: 180,
  },
  {
    title: '学科',
    dataIndex: 'subject',
    key: 'subject',
    width: 100,
  },
  {
    title: '职称',
    dataIndex: 'title',
    key: 'title',
    width: 100,
  },
  {
    title: '状态',
    key: 'status',
    dataIndex: 'status',
    width: 80,
  },
  {
    title: '操作',
    key: 'action',
    fixed: 'right',
    width: 150,
  },
];

// 数据定义
interface Teacher {
  id?: number;
  employeeNo: string;
  name: string;
  gender: number;
  phone: string;
  email: string;
  subject: string;
  title: string;
  status: number;
  remark: string;
}

const teacherList = ref<Teacher[]>([]);
const loading = ref(false);
const modalVisible = ref(false);
const modalTitle = ref('新增教师');
const formRef = ref<FormInstance>();
const isEdit = ref(false);
const currentId = ref<number>();

// 分页配置
const pagination = reactive({
  current: 1,
  pageSize: 10,
  total: 0,
  showSizeChanger: true,
  showQuickJumper: true,
  showTotal: (total: number) => `共 ${total} 条`,
});

// 表单数据 - 新建时完全空白
const formData = reactive<Teacher>({
  employeeNo: '',
  name: '',
  gender: 1,
  phone: '',
  email: '',
  subject: '',
  title: '',
  status: 1,
  remark: '',
});

// 表单验证规则
const rules = {
  employeeNo: [
    { required: true, message: '请输入工号', trigger: 'blur' },
  ],
  name: [
    { required: true, message: '请输入姓名', trigger: 'blur' },
  ],
  phone: [
    { required: true, message: '请输入手机号', trigger: 'blur' },
    { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的手机号', trigger: 'blur' },
  ],
  email: [
    { required: true, message: '请输入邮箱', trigger: 'blur' },
    { type: 'email', message: '请输入正确的邮箱格式', trigger: 'blur' },
  ],
  subject: [
    { required: true, message: '请输入学科', trigger: 'blur' },
  ],
};

// 重置表单数据
const resetFormData = () => {
  formData.employeeNo = '';
  formData.name = '';
  formData.gender = 1;
  formData.phone = '';
  formData.email = '';
  formData.subject = '';
  formData.title = '';
  formData.status = 1;
  formData.remark = '';
};

// 加载教师列表
const loadTeacherList = async () => {
  loading.value = true;
  try {
    // TODO: 替换为实际的API调用
    // const response = await fetch('/api/teachers', {
    //   method: 'POST',
    //   headers: { 'Content-Type': 'application/json' },
    //   body: JSON.stringify({
    //     page: pagination.current,
    //     pageSize: pagination.pageSize,
    //   }),
    // });
    // const data = await response.json();
    
    // 模拟数据
    setTimeout(() => {
      teacherList.value = [];
      pagination.total = 0;
      loading.value = false;
    }, 500);
  } catch (error) {
    message.error('加载失败');
    loading.value = false;
  }
};

// 新增教师
const handleAdd = () => {
  isEdit.value = false;
  modalTitle.value = '新增教师';
  resetFormData(); // 完全清空表单
  modalVisible.value = true;
};

// 编辑教师
const handleEdit = (record: Teacher) => {
  isEdit.value = true;
  modalTitle.value = '编辑教师';
  currentId.value = record.id;
  
  // 填充表单数据
  Object.assign(formData, record);
  modalVisible.value = true;
};

// 删除教师
const handleDelete = (record: Teacher) => {
  Modal.confirm({
    title: '确认删除',
    content: `确定要删除教师 ${record.name} 吗?`,
    okText: '确定',
    cancelText: '取消',
    onOk: async () => {
      try {
        // TODO: 替换为实际的API调用
        // await fetch(`/api/teachers/${record.id}`, { method: 'DELETE' });
        
        message.success('删除成功');
        loadTeacherList();
      } catch (error) {
        message.error('删除失败');
      }
    },
  });
};

// 提交表单
const handleSubmit = async () => {
  try {
    await formRef.value?.validate();
    
    // TODO: 替换为实际的API调用
    // const url = isEdit.value ? `/api/teachers/${currentId.value}` : '/api/teachers';
    // const method = isEdit.value ? 'PUT' : 'POST';
    // await fetch(url, {
    //   method,
    //   headers: { 'Content-Type': 'application/json' },
    //   body: JSON.stringify(formData),
    // });
    
    message.success(isEdit.value ? '编辑成功' : '新增成功');
    modalVisible.value = false;
    loadTeacherList();
  } catch (error) {
    console.error('表单验证失败:', error);
  }
};

// 取消
const handleCancel = () => {
  modalVisible.value = false;
  formRef.value?.resetFields();
};

// 表格变化
const handleTableChange = (pag: any) => {
  pagination.current = pag.current;
  pagination.pageSize = pag.pageSize;
  loadTeacherList();
};

// 初始化
onMounted(() => {
  loadTeacherList();
});
</script>

<style scoped lang="less">
.teacher-container {
  padding: 20px;
  background: #fff;
  border-radius: 4px;

  .header-actions {
    margin-bottom: 16px;
  }
}
</style>
