<template>
  <div class="course-manage-container">
    <a-card :bordered="false">
      <!-- 搜索栏 -->
      <div class="search-bar">
        <a-space>
          <a-input
            v-model:value="searchForm.keyword"
            placeholder="请输入课程名称或代码"
            style="width: 250px"
            @press-enter="handleSearch"
          >
            <template #prefix>
              <search-outlined />
            </template>
          </a-input>
          
          <a-select
            v-model:value="searchForm.courseType"
            placeholder="课程类型"
            style="width: 150px"
            allowClear
          >
            <a-select-option value="">全部</a-select-option>
            <a-select-option value="必修">必修课</a-select-option>
            <a-select-option value="选修">选修课</a-select-option>
            <a-select-option value="实践">实践课</a-select-option>
          </a-select>

          <a-select
            v-model:value="searchForm.status"
            placeholder="课程状态"
            style="width: 150px"
            allowClear
          >
            <a-select-option value="">全部</a-select-option>
            <a-select-option :value="1">启用</a-select-option>
            <a-select-option :value="0">停用</a-select-option>
          </a-select>

          <a-button type="primary" @click="handleSearch">
            <search-outlined />
            搜索
          </a-button>
          <a-button @click="handleReset">重置</a-button>
          <a-button type="primary" @click="handleAdd">
            <plus-outlined />
            新增课程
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
        class="course-table"
      >
        <template #bodyCell="{ column, record }">
          <template v-if="column.key === 'courseCover'">
            <a-image
              :src="record.courseCover || '/default-course.png'"
              :width="60"
              :height="40"
              style="border-radius: 4px"
            />
          </template>

          <template v-if="column.key === 'courseType'">
            <a-tag :color="getCourseTypeColor(record.courseType)">
              {{ record.courseType }}
            </a-tag>
          </template>

          <template v-if="column.key === 'status'">
            <a-tag :color="record.status === 1 ? 'green' : 'red'">
              {{ record.status === 1 ? '启用' : '停用' }}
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
                title="确定要删除该课程吗?"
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
      :width="800"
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
        <a-form-item label="课程代码" name="courseCode">
          <a-input v-model:value="formData.courseCode" placeholder="请输入课程代码" />
        </a-form-item>

        <a-form-item label="课程名称" name="courseName">
          <a-input v-model:value="formData.courseName" placeholder="请输入课程名称" />
        </a-form-item>

        <a-form-item label="课程类型" name="courseType">
          <a-select v-model:value="formData.courseType" placeholder="请选择课程类型">
            <a-select-option value="必修">必修课</a-select-option>
            <a-select-option value="选修">选修课</a-select-option>
            <a-select-option value="实践">实践课</a-select-option>
          </a-select>
        </a-form-item>

        <a-form-item label="学分" name="credit">
          <a-input-number
            v-model:value="formData.credit"
            :min="0"
            :max="10"
            :step="0.5"
            style="width: 100%"
            placeholder="请输入学分"
          />
        </a-form-item>

        <a-form-item label="总课时" name="totalHours">
          <a-input-number
            v-model:value="formData.totalHours"
            :min="0"
            style="width: 100%"
            placeholder="请输入总课时"
          />
        </a-form-item>

        <a-form-item label="理论课时" name="theoryHours">
          <a-input-number
            v-model:value="formData.theoryHours"
            :min="0"
            style="width: 100%"
            placeholder="请输入理论课时"
          />
        </a-form-item>

        <a-form-item label="实践课时" name="practiceHours">
          <a-input-number
            v-model:value="formData.practiceHours"
            :min="0"
            style="width: 100%"
            placeholder="请输入实践课时"
          />
        </a-form-item>

        <a-form-item label="授课教师" name="teacher">
          <a-input v-model:value="formData.teacher" placeholder="请输入授课教师" />
        </a-form-item>

        <a-form-item label="开课学期" name="semester">
          <a-select v-model:value="formData.semester" placeholder="请选择开课学期">
            <a-select-option value="第一学期">第一学期</a-select-option>
            <a-select-option value="第二学期">第二学期</a-select-option>
            <a-select-option value="第三学期">第三学期</a-select-option>
            <a-select-option value="第四学期">第四学期</a-select-option>
            <a-select-option value="第五学期">第五学期</a-select-option>
            <a-select-option value="第六学期">第六学期</a-select-option>
            <a-select-option value="第七学期">第七学期</a-select-option>
            <a-select-option value="第八学期">第八学期</a-select-option>
          </a-select>
        </a-form-item>

        <a-form-item label="上课时间" name="classTime">
          <a-input v-model:value="formData.classTime" placeholder="例如: 周一 1-2节" />
        </a-form-item>

        <a-form-item label="上课地点" name="classroom">
          <a-input v-model:value="formData.classroom" placeholder="请输入上课地点" />
        </a-form-item>

        <a-form-item label="选课人数上限" name="maxStudents">
          <a-input-number
            v-model:value="formData.maxStudents"
            :min="1"
            style="width: 100%"
            placeholder="请输入选课人数上限"
          />
        </a-form-item>

        <a-form-item label="考核方式" name="assessmentMethod">
          <a-select v-model:value="formData.assessmentMethod" placeholder="请选择考核方式">
            <a-select-option value="考试">考试</a-select-option>
            <a-select-option value="考查">考查</a-select-option>
            <a-select-option value="论文">论文</a-select-option>
            <a-select-option value="实践">实践</a-select-option>
          </a-select>
        </a-form-item>

        <a-form-item label="课程封面" name="courseCover">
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

        <a-form-item label="课程简介" name="description">
          <a-textarea
            v-model:value="formData.description"
            placeholder="请输入课程简介"
            :rows="4"
          />
        </a-form-item>

        <a-form-item label="教学目标" name="objectives">
          <a-textarea
            v-model:value="formData.objectives"
            placeholder="请输入教学目标"
            :rows="3"
          />
        </a-form-item>

        <a-form-item label="先修课程" name="prerequisites">
          <a-input v-model:value="formData.prerequisites" placeholder="请输入先修课程" />
        </a-form-item>

        <a-form-item label="课程状态" name="status">
          <a-radio-group v-model:value="formData.status">
            <a-radio :value="1">启用</a-radio>
            <a-radio :value="0">停用</a-radio>
          </a-radio-group>
        </a-form-item>

        <a-form-item label="备注" name="remark">
          <a-textarea
            v-model:value="formData.remark"
            placeholder="请输入备注信息"
            :rows="2"
          />
        </a-form-item>
      </a-form>
    </a-modal>

    <!-- 查看详情弹窗 -->
    <a-modal
      v-model:visible="detailVisible"
      title="课程详情"
      :width="800"
      :footer="null"
    >
      <a-descriptions :column="2" bordered>
        <a-descriptions-item label="课程封面" :span="2">
          <a-image
            v-if="detailData.courseCover"
            :src="detailData.courseCover"
            :width="200"
          />
          <span v-else>暂无封面</span>
        </a-descriptions-item>
        <a-descriptions-item label="课程代码">
          {{ detailData.courseCode }}
        </a-descriptions-item>
        <a-descriptions-item label="课程名称">
          {{ detailData.courseName }}
        </a-descriptions-item>
        <a-descriptions-item label="课程类型">
          <a-tag :color="getCourseTypeColor(detailData.courseType)">
            {{ detailData.courseType }}
          </a-tag>
        </a-descriptions-item>
        <a-descriptions-item label="学分">
          {{ detailData.credit }}
        </a-descriptions-item>
        <a-descriptions-item label="总课时">
          {{ detailData.totalHours }}
        </a-descriptions-item>
        <a-descriptions-item label="理论课时">
          {{ detailData.theoryHours }}
        </a-descriptions-item>
        <a-descriptions-item label="实践课时">
          {{ detailData.practiceHours }}
        </a-descriptions-item>
        <a-descriptions-item label="授课教师">
          {{ detailData.teacher }}
        </a-descriptions-item>
        <a-descriptions-item label="开课学期">
          {{ detailData.semester }}
        </a-descriptions-item>
        <a-descriptions-item label="上课时间">
          {{ detailData.classTime }}
        </a-descriptions-item>
        <a-descriptions-item label="上课地点">
          {{ detailData.classroom }}
        </a-descriptions-item>
        <a-descriptions-item label="选课人数上限">
          {{ detailData.maxStudents }}
        </a-descriptions-item>
        <a-descriptions-item label="考核方式">
          {{ detailData.assessmentMethod }}
        </a-descriptions-item>
        <a-descriptions-item label="先修课程" :span="2">
          {{ detailData.prerequisites || '无' }}
        </a-descriptions-item>
        <a-descriptions-item label="课程简介" :span="2">
          {{ detailData.description }}
        </a-descriptions-item>
        <a-descriptions-item label="教学目标" :span="2">
          {{ detailData.objectives }}
        </a-descriptions-item>
        <a-descriptions-item label="状态">
          <a-tag :color="detailData.status === 1 ? 'green' : 'red'">
            {{ detailData.status === 1 ? '启用' : '停用' }}
          </a-tag>
        </a-descriptions-item>
        <a-descriptions-item label="创建时间">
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
} from '@ant-design/icons-vue';
import type { TableProps, UploadProps } from 'ant-design-vue';

// 定义数据类型
interface CourseItem {
  id?: number;
  courseCode: string;
  courseName: string;
  courseType: string;
  credit: number;
  totalHours: number;
  theoryHours: number;
  practiceHours: number;
  teacher: string;
  semester: string;
  classTime: string;
  classroom: string;
  maxStudents: number;
  assessmentMethod: string;
  courseCover?: string;
  description: string;
  objectives: string;
  prerequisites?: string;
  status: number;
  remark?: string;
  createTime?: string;
}

// 搜索表单
const searchForm = reactive({
  keyword: '',
  courseType: '',
  status: '',
});

// 表格列定义
const columns = [
  {
    title: '课程封面',
    key: 'courseCover',
    width: 100,
    align: 'center',
  },
  {
    title: '课程代码',
    dataIndex: 'courseCode',
    key: 'courseCode',
    width: 120,
  },
  {
    title: '课程名称',
    dataIndex: 'courseName',
    key: 'courseName',
    width: 180,
  },
  {
    title: '课程类型',
    key: 'courseType',
    width: 100,
    align: 'center',
  },
  {
    title: '学分',
    dataIndex: 'credit',
    key: 'credit',
    width: 80,
    align: 'center',
  },
  {
    title: '总课时',
    dataIndex: 'totalHours',
    key: 'totalHours',
    width: 90,
    align: 'center',
  },
  {
    title: '授课教师',
    dataIndex: 'teacher',
    key: 'teacher',
    width: 120,
  },
  {
    title: '开课学期',
    dataIndex: 'semester',
    key: 'semester',
    width: 120,
  },
  {
    title: '上课时间',
    dataIndex: 'classTime',
    key: 'classTime',
    width: 130,
  },
  {
    title: '状态',
    key: 'status',
    width: 90,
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
const dataSource = ref<CourseItem[]>([]);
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
const modalTitle = ref('新增课程');
const formRef = ref();

// 表单数据 - 新建时为空
const formData = reactive<Partial<CourseItem>>({
  courseCode: '',
  courseName: '',
  courseType: '',
  credit: undefined,
  totalHours: undefined,
  theoryHours: undefined,
  practiceHours: undefined,
  teacher: '',
  semester: '',
  classTime: '',
  classroom: '',
  maxStudents: undefined,
  assessmentMethod: '',
  courseCover: '',
  description: '',
  objectives: '',
  prerequisites: '',
  status: 1,
  remark: '',
});

// 表单验证规则
const formRules = {
  courseCode: [{ required: true, message: '请输入课程代码', trigger: 'blur' }],
  courseName: [{ required: true, message: '请输入课程名称', trigger: 'blur' }],
  courseType: [{ required: true, message: '请选择课程类型', trigger: 'change' }],
  credit: [{ required: true, message: '请输入学分', trigger: 'blur' }],
  totalHours: [{ required: true, message: '请输入总课时', trigger: 'blur' }],
  teacher: [{ required: true, message: '请输入授课教师', trigger: 'blur' }],
  semester: [{ required: true, message: '请选择开课学期', trigger: 'change' }],
  maxStudents: [{ required: true, message: '请输入选课人数上限', trigger: 'blur' }],
  assessmentMethod: [{ required: true, message: '请选择考核方式', trigger: 'change' }],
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
  // TODO: 实际项目中需要上传到服务器
  return false;
};

// 详情弹窗
const detailVisible = ref(false);
const detailData = ref<Partial<CourseItem>>({});

// 课程类型颜色
const getCourseTypeColor = (type: string) => {
  const colorMap: Record<string, string> = {
    '必修': 'red',
    '选修': 'blue',
    '实践': 'green',
  };
  return colorMap[type] || 'default';
};

// 获取数据列表
const getDataList = async () => {
  loading.value = true;
  try {
    // TODO: 调用实际API
    // const res = await api.getCourseList({
    //   keyword: searchForm.keyword,
    //   courseType: searchForm.courseType,
    //   status: searchForm.status,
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
  searchForm.courseType = '';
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
  modalTitle.value = '新增课程';
  // 重置表单为空数据
  Object.assign(formData, {
    courseCode: '',
    courseName: '',
    courseType: '',
    credit: undefined,
    totalHours: undefined,
    theoryHours: undefined,
    practiceHours: undefined,
    teacher: '',
    semester: '',
    classTime: '',
    classroom: '',
    maxStudents: undefined,
    assessmentMethod: '',
    courseCover: '',
    description: '',
    objectives: '',
    prerequisites: '',
    status: 1,
    remark: '',
  });
  fileList.value = [];
  modalVisible.value = true;
};

// 编辑
const handleEdit = (record: CourseItem) => {
  modalTitle.value = '编辑课程';
  Object.assign(formData, record);
  fileList.value = record.courseCover ? [{ url: record.courseCover }] : [];
  modalVisible.value = true;
};

// 查看
const handleView = (record: CourseItem) => {
  detailData.value = { ...record };
  detailVisible.value = true;
};

// 删除
const handleDelete = async (record: CourseItem) => {
  try {
    // TODO: 调用实际API
    // await api.deleteCourse(record.id);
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
    //   await api.updateCourse(formData);
    // } else {
    //   await api.createCourse(formData);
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
  fileList.value = [];
  modalVisible.value = false;
};

// 页面加载
onMounted(() => {
  getDataList();
});
</script>

<style scoped lang="less">
.course-manage-container {
  padding: 20px;

  .search-bar {
    margin-bottom: 20px;
  }

  .course-table {
    :deep(.ant-table) {
      font-size: 14px;
    }
  }
}
</style>
