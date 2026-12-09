<template>
  <NuxtRouteAnnouncer />
  <NuxtLayout :name="showLogin">
    <NuxtPage />
  </NuxtLayout>
</template>

<script lang="ts" setup>
const auth = useAuth();

const showLogin = computed(() => {
  return auth.isLogged.value ? "default" : "login";
});
</script>
