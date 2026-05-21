<script setup lang="ts">
import { ref } from 'vue';

  const name = ref("RAKIB");
  const status = ref('active');
  const tasks = ref(['Task one','Task two','Task three']);
  const link = 'https://claude.ai/chat/bc8a04eb-1fd1-4bf3-91e6-54200dd3400d';
  const newTask = ref('');

  const toogleStatus  = () =>{
    if (status.value === 'active'){
      status.value = 'pending';
    } else if ( status.value === 'pending'){
      status.value = 'active';
    } else{
      status.value = 'active';
    }

  } 

  const addTask = () => {
    
  }

</script>

<template>
  <h1>{{ name }} welcome in Vue !</h1>
  <p v-if="status === 'active'">Rakib is Active</p>
  <p v-else-if="status === 'pending'">Rakib is Pending</p>
  <p v-else>Rakib is Inactive</p>

  <form @submit.prevent="addTask"></form>

  <h3>Task:</h3>
  <ul>
    <li v-for="task in tasks" >{{task }}</li>
  </ul>
  <a :href="link">Click for Google</a>

  <button @click="toogleStatus">Change Status</button>
</template>

<style scoped>

</style>
