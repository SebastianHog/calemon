<template>
  <section class="login-panel">
    <form @submit.prevent="login">
      <div>
        <h1 class="login-panel-title">Login to Calemon</h1>
        <p class="login-panel-sub-title">
          If you cannot log in, contact your administrator.
        </p>
      </div>
      <div class="login-inputs-wrapper">
        <input
          type="text"
          id="username"
          placeholder="name"
          v-model="username"
        />
        <input
          type="password"
          id="password"
          placeholder="password"
          v-model="password"
        />
      </div>
      <button class="login-button">Login</button>
    </form>
  </section>
</template>

<script setup lang="ts">
const auth = useAuth();

const username = ref("");
const password = ref("");
const login = async () => {
  try {
    await $fetch("http://localhost:5102/api/auth/login", {
      method: "POST",
      body: { name: username.value, password: password.value },
      credentials: "include",
    });

    await auth.refresh();

    await navigateTo("/");
  } catch (error) {
    console.error("Error logging in: ", error);
  }
};
</script>

<style lang="scss" src="./styles.scss"></style>
