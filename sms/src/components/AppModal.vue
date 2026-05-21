<template>
  <Teleport to="body">
    <div
      v-if="modelValue"
      class="fixed inset-0 z-50 flex items-center justify-center bg-black/50"
      @click.self="$emit('update:modelValue', false)"
    >
      <div class="bg-white rounded-xl shadow-xl w-full max-w-md mx-4">

        <!-- Header -->
        <div class="flex items-center justify-between px-6 py-4 border-b">
          <h3 class="text-lg font-semibold text-gray-800">{{ title }}</h3>
          <button
            @click="$emit('update:modelValue', false)"
            class="text-gray-400 hover:text-gray-600 text-xl leading-none"
          >✕</button>
        </div>
      
        <div class="px-6 py-4">
          <slot/>
        </div>

      </div>
    </div>
  </Teleport>
</template>

<script setup>
defineProps({
  modelValue: Boolean,  
  title: String,
})
defineEmits(['update:modelValue'])
</script>