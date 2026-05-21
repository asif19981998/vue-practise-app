<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import AppSidebar from './components/AppSidebar.vue'

const route = useRoute()

const pageTitle = computed(() => {
  const name = route.path.replace('/', '') || 'dashboard'
  return name.charAt(0).toUpperCase() + name.slice(1)
})
</script>

<template>
  <div class="flex min-h-screen bg-gray-100">

  
    <AppSidebar />

    <!-- Main content area -->
    <div class="flex-1 flex flex-col">

      <!-- Top bar -->
      <header class="bg-white shadow-sm px-8 py-4 flex items-center justify-between">
        <h2 class="text-lg font-semibold text-gray-700 capitalize">
          {{ pageTitle }}
        </h2>
        <span class="text-sm text-gray-400">Stock Management System</span>
      </header>
     
      <main class="flex-1 p-8">
        <RouterView />
      </main>

    </div>
  </div>
</template>

