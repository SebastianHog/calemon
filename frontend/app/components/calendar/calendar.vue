<template>
  <section class="calendar-container-wrapper">
    <div v-if="currentDisplay === 'year'" class="year-display">
      <div v-for="month in months">
        <calendar-cell type="month">
          <h4>{{ month.slice(0, 3) }}</h4>
        </calendar-cell>
      </div>
    </div>
    <div v-else-if="currentDisplay === 'month'" class="month-screen">month</div>
    <div v-else-if="currentDisplay === 'day'" class="day-screen">day</div>
    <div v-else>Something went wrong...</div>
  </section>
</template>

<script setup lang="ts">
import type { PropType } from "vue";

defineProps({
  displayYear: {
    required: true,
    type: Number,
  },
  displayMonth: {
    required: true,
    type: Number,
  },
  displayDay: {
    required: true,
    type: Number,
  },
  currentDisplay: {
    required: true,
    type: String as PropType<"year" | "month" | "day">,
  },
});

const months = [
  "January",
  "February",
  "March",
  "April",
  "May",
  "June",
  "July",
  "August",
  "September",
  "October",
  "November",
  "December",
];

const monthDays = computed(() => {
  const currentyear = new Date().getFullYear();
  const isLeap =
    (currentyear % 4 == 0 && currentyear % 100 != 0) || currentyear % 400 == 0;

  const days = [31, isLeap ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

  return days;
});
</script>

<style lang="scss" src="./styles.scss" />
