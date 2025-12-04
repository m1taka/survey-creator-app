<template>
  <div class="not-found">
    <h1>404</h1>
    <p>Page not found</p>
    <button @click="goHome" class="btn-primary">Go to Home</button>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'

const router = useRouter()

const goHome = () => {
  router.push('/')
}
</script>

<style scoped>
.not-found {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-height: 60vh;
  text-align: center;
}

h1 {
  font-size: 6rem;
  color: #3b82f6;
  margin: 0;
}

p {
  font-size: 1.5rem;
  color: #666;
  margin: 1rem 0 2rem;
}

.btn-primary {
  padding: 0.75rem 1.5rem;
  border: none;
  border-radius: 6px;
  background: #3b82f6;
  color: white;
  cursor: pointer;
  font-weight: 500;
  transition: background 0.2s;
}

.btn-primary:hover {
  background: #2563eb;
}
</style>
