<template>
    <div>
        <a-alert v-if="error.length" type="error" showIcon style="margin-bottom: 24px;"
            :message="error" />
        <a-alert v-if="success" type="success" showIcon style="margin-bottom: 24px;"
            message="注册成功!正在跳转到登录页面..." />
        
        <a-form-item name="token" :rules="[
            { required: true, message: '请输入工号' },
            { min: 3, message: '工号至少3个字符' }
        ]">
            <a-input size="large" type="text" placeholder="请输入工号" v-model:value="registerModel.token">
                <template #prefix>
                    <a-icon icon="UserOutlined" :style="{ color: 'rgba(0,0,0,.25)' }" />
                </template>
            </a-input>
        </a-form-item>

        <a-form-item name="name" :rules="[{ required: true, message: '请输入姓名' }]">
            <a-input size="large" type="text" placeholder="请输入姓名" v-model:value="registerModel.name">
                <template #prefix>
                    <a-icon icon="IdcardOutlined" :style="{ color: 'rgba(0,0,0,.25)' }" />
                </template>
            </a-input>
        </a-form-item>

        <a-form-item name="email" :rules="[
            { required: true, message: '请输入邮箱' },
            { type: 'email', message: '请输入有效的邮箱地址' }
        ]">
            <a-input size="large" type="email" placeholder="请输入邮箱" v-model:value="registerModel.email">
                <template #prefix>
                    <a-icon icon="MailOutlined" :style="{ color: 'rgba(0,0,0,.25)' }" />
                </template>
            </a-input>
        </a-form-item>

        <a-form-item name="password" :rules="[
            { required: true, message: '请输入密码' },
            { min: 6, message: '密码至少6个字符' }
        ]">
            <a-input-password size="large" placeholder="请输入密码" v-model:value="registerModel.password">
                <template #prefix>
                    <a-icon icon="lock-outlined" :style="{ color: 'rgba(0,0,0,.25)' }" />
                </template>
            </a-input-password>
        </a-form-item>

        <a-form-item name="confirmPassword" :rules="[
            { required: true, message: '请确认密码' },
            { validator: validateConfirmPassword }
        ]">
            <a-input-password size="large" placeholder="请再次输入密码" v-model:value="registerModel.confirmPassword">
                <template #prefix>
                    <a-icon icon="lock-outlined" :style="{ color: 'rgba(0,0,0,.25)' }" />
                </template>
            </a-input-password>
        </a-form-item>

        <a-form-item style="margin-top:24px">
            <a-button size="large" type="primary" class="login-button" @click="register" :loading="loading" block>
                注册账号
            </a-button>
        </a-form-item>
    </div>
</template>

<script setup>
import axios from "@/axios"
import app from '@/app'
import { reactive, ref } from 'vue'

const emits = defineEmits(['onRegisterSuccess'])

const registerModel = reactive({
    token: "",
    name: "",
    email: "",
    password: "",
    confirmPassword: ""
});

const loading = ref(false);
const error = ref("");
const success = ref(false);

const validateConfirmPassword = async (rule, value) => {
    if (value !== registerModel.password) {
        return Promise.reject('两次输入的密码不一致');
    }
    return Promise.resolve();
};

async function register() {
    // 基础验证
    if (!registerModel.token || !registerModel.name || !registerModel.email || 
        !registerModel.password || !registerModel.confirmPassword) {
        error.value = "请填写完整信息";
        return;
    }

    if (registerModel.token.length < 3) {
        error.value = "工号至少3个字符";
        return;
    }

    if (registerModel.password.length < 6) {
        error.value = "密码至少6个字符";
        return;
    }

    if (registerModel.password !== registerModel.confirmPassword) {
        error.value = "两次输入的密码不一致";
        return;
    }

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(registerModel.email)) {
        error.value = "请输入有效的邮箱地址";
        return;
    }

    loading.value = true;
    error.value = "";

    try {
        // 调用注册API
        let msg = await axios.post("/api/authorize/register", {
            token: registerModel.token,
            name: registerModel.name,
            email: registerModel.email,
            password: app.sha1(registerModel.password) // 使用SHA1加密密码
        });

        if (msg.success) {
            success.value = true;
            error.value = "";
            
            // 2秒后触发成功回调
            setTimeout(() => {
                emits('onRegisterSuccess', {
                    token: registerModel.token
                });
            }, 2000);
        } else {
            error.value = msg.msg || "注册失败，请重试";
            success.value = false;
        }
    } catch (err) {
        error.value = "网络错误，请稍后重试";
        success.value = false;
    } finally {
        loading.value = false;
    }
}
</script>

<style lang="less" scoped>
.login-button {
    padding: 0 15px;
    font-size: 16px;
    height: 40px;
}
</style>
