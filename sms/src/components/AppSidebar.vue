<script setup>
    import { useRoute } from 'vue-router';

    const route = useRoute();

    const navItems = [
        {path:'/', icon:'Dashboard'},
        {path:'/products', icon: 'Products'},
        {path:'/categories', icon: 'Categories'}
    ]

    const isActive = (path) => {
        return path === '/' ? route.path === '/' : route.path.startsWith(path)
    }
</script>


<template>
    <aside class="w-64 min-h-screen bg-gray-900 text-white flex flex-col">

    <div class="px-6 py-5 border-b border-gray-700">
        <h1 class="text-xl font-bold tracking-wide">StockMS</h1>
    </div>

    <nav class="flex-1 px-4 py-6 space-y-1">
        <RouterLink
        v-for="item in navItems"
        :to="item.path"
        class="flex items-center gap-3 px-4 py-2.5 rounded-lg text-sm font-medium transition-colors"
        :class="isActive(item.path)
          ? 'bg-indigo-600 text-white'
          : 'text-gray-400 hover:bg-gray-800 hover:text-white'"
        >
        <span>{{ item.icon }}</span>
        </RouterLink>
    </nav>
    </aside>
</template>