<template>
  <div class="student-manage-container">
    <a-card :bordered="false">
      <!-- 搜索栏 -->
      <div class="search-bar">
        <a-space>
          <a-input
            v-model:value="searchForm.keyword"
            placeholder="请输入学生姓名或学号"
            style="width: 250px"
            @press-enter="handleSearch"
          >
            <template #prefix>
              <search-outlined />
            </template>
          </a-input>
          
          <a-select
            v-model:value="searchForm.grade"
            placeholder="年级"
            style="width: 150px"
            allowClear
          >
            <a-select-option value="">全部</a-select-option>
            <a-select-option value="一年级">一年级</a-select-option>
            <a-select-option value="二年级">二年级</a-select-option>
            <a-select-option value="三年级">三年级</a-select-option>
            <a-select-option value="四年级">四年级</a-select-option>
            <a-select-option value="五年级">五年级</a-select-option>
            <a-select-option value="六年级">六年级</a-select-option>
          </a-select>

          <a-select
            v-model:value="searchForm.className"
            placeholder="班级"
            style="width: 150px"
            allowClear
          >
            <a-select-option value="">全部</a-select-option>
            <!-- TODO: 动态加载班级列表 -->
          </a-select>

          <a-select
            v-model:value="searchForm.status"
            placeholder="状态"
            style="width: 150px"
            allowClear
          >
            <a-select-option value="">全部</a-select-option>
            <a-select-option :value="1">在读</a-select-option>
            <a-select-option :value="0">休学</a-select-option>
          </a-select>

          <a-button type="primary" @click="handleSearch">
            <search-outlined />
            搜索
          </a-button>
          <a-button @click="handleReset">重置</a-button>
          <a-button type="primary" @click="handleAdd">
            <plus-outlined />
            新增学生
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
        class="student-table"
      >
        <template #bodyCell="{ column, record }">
          <template v-if="column.key === 'avatar'">
            <a-avatar :src="record.avatar" :size="50">
              <template #icon>
                <user-outlined />
              </template>
            </a-avatar>
          </template>

          <template v-if="column.key === 'gender'">
            <a-tag :color="record.gender === '男' ? 'blue' : 'pink'">
              {{ record.gender }}
            </a-tag>
          </template>

          <template v-if="column.key === 'status'">
            <a-tag :color="record.status === 1 ? 'green' : 'orange'">
              {{ record.status === 1 ? '在读' : '休学' }}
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
                title="确定要删除该学生吗?"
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
      :width="900"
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
        <a-divider orientation="left">基本信息</a-divider>
        
        <a-form-item label="学号" name="studentNo">
          <a-input v-model:value="formData.studentNo" placeholder="请输入学号" />
        </a-form-item>

        <a-form-item label="姓名" name="name">
          <a-input v-model:value="formData.name" placeholder="请输入学生姓名" />
        </a-form-item>

        <a-form-item label="性别" name="gender">
          <a-radio-group v-model:value="formData.gender">
            <a-radio value="男">男</a-radio>
            <a-radio value="女">女</a-radio>
          </a-radio-group>
        </a-form-item>

        <a-form-item label="出生日期" name="birthday">
          <a-date-picker 
            v-model:value="formData.birthday" 
            style="width: 100%"
            placeholder="请选择出生日期"
          />
        </a-form-item>

        <a-form-item label="身份证号" name="idCard">
          <a-input v-model:value="formData.idCard" placeholder="请输入身份证号" />
        </a-form-item>

        <a-form-item label="民族" name="nationality">
          <a-input v-model:value="formData.nationality" placeholder="请输入民族" />
        </a-form-item>

        <a-form-item label="学生照片" name="avatar">
          <a-upload
            v-model:file-list="fileList"
            :before-upload="beforeUpload"
            list-type="picture-card"
            :max-count="1"
          >
            <div v-if="fileList.length < 1">
              <plus-outlined />
              <div style="margin-top: 8px">上传</div>
            </div>
          </a-upload>
        </a-form-item>

        <a-divider orientation="left">就读信息</a-divider>

        <a-form-item label="年级" name="grade">
          <a-select v-model:value="formData.grade" placeholder="请选择年级">
            <a-select-option value="一年级">一年级</a-select-option>
            <a-select-option value="二年级">二年级</a-select-option>
            <a-select-option value="三年级">三年级</a-select-option>
            <a-select-option value="四年级">四年级</a-select-option>
            <a-select-option value="五年级">五年级</a-select-option>
            <a-select-option value="六年级">六年级</a-select-option>
          </a-select>
        </a-form-item>

        <a-form-item label="班级" name="className">
          <a-select v-model:value="formData.className" placeholder="请选择班级">
            <!-- TODO: 动态加载班级列表 -->
          </a-select>
        </a-form-item>

        <a-form-item label="入学日期" name="enrollmentDate">
          <a-date-picker 
            v-model:value="formData.enrollmentDate" 
            style="width: 100%"
            placeholder="请选择入学日期"
          />
        </a-form-item>

        <a-form-item label="学生状态" name="status">
          <a-radio-group v-model:value="formData.status">
            <a-radio :value="1">在读</a-radio>
            <a-radio :value="0">休学</a-radio>
          </a-radio-group>
        </a-form-item>

        <a-divider orientation="left">联系信息</a-divider>

        <a-form-item label="联系电话" name="phone">
          <a-input v-model:value="formData.phone" placeholder="请输入联系电话" />
        </a-form-item>

        <a-form-item label="家长姓名" name="parentName">
          <a-input v-model:value="formData.parentName" placeholder="请输入家长姓名" />
        </a-form-item>

        <a-form-item label="家长电话" name="parentPhone">
          <a-input v-model:value="formData.parentPhone" placeholder="请输入家长电话" />
        </a-form-item>

        <a-form-item label="家庭住址" name="address">
          <a-textarea
            v-model:value="formData.address"
            placeholder="请输入家庭住址"
            :rows="3"
          />
        </a-form-item>

        <a-divider orientation="left">其他信息</a-divider>

        <a-form-item label="紧急联系人" name="emergencyContact">
          <a-input v-model:value="formData.emergencyContact" placeholder="请输入紧急联系人" />
        </a-form-item>

        <a-form-item label="紧急联系电话" name="emergencyPhone">
          <a-input v-model:value="formData.emergencyPhone" placeholder="请输入紧急联系电话" />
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
      title="学生详情"
      :width="900"
      :footer="null"
    >
      <a-descriptions :column="2" bordered>
        <a-descriptions-item label="学生照片" :span="2">
          <a-avatar 
            v-if="detailData.avatar"
            :src="detailData.avatar"
            :size="100"
          />
          <span v-else>暂无照片</span>
        </a-descriptions-item>
        
        <a-descriptions-item label="学号">
          {{ detailData.studentNo }}
        </a-descriptions-item>
        <a-descriptions-item label="姓名">
          {{ detailData.name }}
        </a-descriptions-item>
        <a-descriptions-item label="性别">
          <a-tag :color="detailData.gender === '男' ? 'blue' : 'pink'">
            {{ detailData.gender }}
          </a-tag>
        </a-descriptions-item>
        <a-descriptions-item label="出生日期">
          {{ detailData.birthday }}
        </a-descriptions-item>
        <a-descriptions-item label="身份证号">
          {{ detailData.idCard }}
        </a-descriptions-item>
        <a-descriptions-item label="民族">
          {{ detailData.nationality }}
        </a-descriptions-item>
        <a-descriptions-item label="年级">
          {{ detailData.grade }}
        </a-descriptions-item>
        <a-descriptions-item label="班级">
          {{ detailData.className }}
        </a-descriptions-item>
        <a-descriptions-item label="入学日期">
          {{ detailData.enrollmentDate }}
        </a-descriptions-item>
        <a-descriptions-item label="学生状态">
          <a-tag :color="detailData.status === 1 ? 'green' : 'orange'">
            {{ detailData.status === 1 ? '在读' : '休学' }}
          </a-tag>
        </a-descriptions-item>
        <a-descriptions-item label="联系电话">
          {{ detailData.phone }}
        </a-descriptions-item>
        <a-descriptions-item label="家长姓名">
          {{ detailData.parentName }}
        </a-descriptions-item>
        <a-descriptions-item label="家长电话">
          {{ detailData.parentPhone }}
        </a-descriptions-item>
        <a-descriptions-item label="家庭住址" :span="2">
          {{ detailData.address }}
        </a-descriptions-item>
        <a-descriptions-item label="紧急联系人">
          {{ detailData.emergencyContact }}
        </a-descriptions-item>
        <a-descriptions-item label="紧急联系电话">
          {{ detailData.emergencyPhone }}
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
import type { TableProps, UploadProps } from 'ant-design-vue';

// 定义数据类型
interface StudentItem {
  id?: number;
  studentNo: string;
  name: string;
  gender: string;
  birthday: string;
  idCard: string;
  nationality: string;
  avatar?: string;
  grade: string;
  className: string;
  enrollmentDate: string;
  status: number;
  phone: string;
  parentName: string;
  parentPhone: string;
  address: string;
  emergencyContact: string;
  emergencyPhone: string;
  remark?: string;
  createTime?: string;
}

// 搜索表单
const searchForm = reactive({
  keyword: '',
  grade: '',
  className: '',
  status: '',
});

// 表格列定义
const columns = [
  {
    title: '照片',
    key: 'avatar',
    width: 80,
    align: 'center',
  },
  {
    title: '学号',
    dataIndex: 'studentNo',
    key: 'studentNo',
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
    width: 80,
    align: 'center',
  },
  {
    title: '年级',
    dataIndex: 'grade',
    key: 'grade',
    width: 100,
  },
  {
    title: '班级',
    dataIndex: 'className',
    key: 'className',
    width: 120,
  },
  {
    title: '联系电话',
    dataIndex: 'phone',
    key: 'phone',
    width: 130,
  },
  {
    title: '家长姓名',
    dataIndex: 'parentName',
    key: 'parentName',
    width: 120,
  },
  {
    title: '家长电话',
    dataIndex: 'parentPhone',
    key: 'parentPhone',
    width: 130,
  },
  {
    title: '状态',
    key: 'status',
    width: 90,
    align: 'center',
  },
  {
    title: '入学日期',
    dataIndex: 'enrollmentDate',
    key: 'enrollmentDate',
    width: 120,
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
const dataSource = ref<StudentItem[]>([]);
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
const modalTitle = ref('新增学生');
const formRef = ref();

// 表单数据 - 新建时为空
const formData = reactive<Partial<StudentItem>>({
  studentNo: '',
  name: '',
  gender: '男',
  birthday: '',
  idCard: '',
  nationality: '',
  avatar: '',
  grade: '',
  className: '',
  enrollmentDate: '',
  status: 1,
  phone: '',
  parentName: '',
  parentPhone: '',
  address: '',
  emergencyContact: '',
  emergencyPhone: '',
  remark: '',
});

// 表单验证规则
const formRules = {
  studentNo: [{ required: true, message: '请输入学号', trigger: 'blur' }],
  name: [{ required: true, message: '请输入学生姓名', trigger: 'blur' }],
  gender: [{ required: true, message: '请选择性别', trigger: 'change' }],
  birthday: [{ required: true, message: '请选择出生日期', trigger: 'change' }],
  idCard: [
    { required: true, message: '请输入身份证号', trigger: 'blur' },
    { pattern: /(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/, message: '请输入正确的身份证号', trigger: 'blur' },
  ],
  grade: [{ required: true, message: '请选择年级', trigger: 'change' }],
  className: [{ required: true, message: '请选择班级', trigger: 'change' }],
  enrollmentDate: [{ required: true, message: '请选择入学日期', trigger: 'change' }],
  phone: [
    { required: true, message: '请输入联系电话', trigger: 'blur' },
    { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的手机号', trigger: 'blur' },
  ],
  parentName: [{ required: true, message: '请输入家长姓名', trigger: 'blur' }],
  parentPhone: [
    { required: true, message: '请输入家长电话', trigger: 'blur' },
    { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的手机号', trigger: 'blur' },
  ],
};

// 文件上传
const fileList = ref([]);

const beforeUpload: UploadProps['beforeUpload'] = (file) => {
  const isImage = file.type.startsWith('image/');
  if (!isImage) {
    message.error('只能上传图片文件!');
    return false;
  }
  const isLt2M = file.size / 1024 / 1024 < 2;
  if (!isLt2M) {
    message.error('图片大小不能超过 2MB!');
    return false;
  }
  return false;
};

// 详情弹窗
const detailVisible = ref(false);
const detailData = ref<Partial<StudentItem>>({});

// 获取数据列表
const getDataList = async () => {
  loading.value = true;
  try {
    // TODO: 调用实际API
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
  searchForm.grade = '';
  searchForm.className = '';
  searchForm.status = '';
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
  modalTitle.value = '新增学生';
  Object.assign(formData, {
    studentNo: '',
    name: '',
    gender: '男',
    birthday: '',
    idCard: '',
    nationality: '',
    avatar: '',
    grade: '',
    className: '',
    enrollmentDate: '',
    status: 1,
    phone: '',
    parentName: '',
    parentPhone: '',
    address: '',
    emergencyContact: '',
    emergencyPhone: '',
    remark: '',
  });
  fileList.value = [];
  modalVisible.value = true;
};

// 编辑
const handleEdit = (record: StudentItem) => {
  modalTitle.value = '编辑学生';
  Object.assign(formData, record);
  fileList.value = record.avatar ? [{ url: record.avatar }] : [];
  modalVisible.value = true;
};

// 查看
const handleView = (record: StudentItem) => {
  detailData.value = { ...record };
  detailVisible.value = true;
};

// 删除
const handleDelete = async (record: StudentItem) => {
  try {
    // TODO: 调用实际API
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
  fileList.value = [];
  modalVisible.value = false;
};

// 页面加载
onMounted(() => {
  getDataList();
});
</script>

<style scoped lang="less">
.student-manage-container {
  padding: 20px;

  .search-bar {
    margin-bottom: 20px;
  }

  .student-table {
    :deep(.ant-table) {
      font-size: 14px;
    }
  }
}
</style>
