<template>
  <div @click="goto" class="cal-cell" :class="`cell-type-${type}`">
    <slot />

    <div v-if="type === 'month'" class="days-dot-container">
      <span v-for="i in 31"></span>
    </div>
  </div>
</template>

<script setup lang="ts">
const props = defineProps<{
  month?: string;
  type: "year" | "month" | "day";
}>();

const goto = () => {
  console.log(`Go to: ${props.month} `);
};
</script>

<style lang="scss" src="./styles.scss"></style>
