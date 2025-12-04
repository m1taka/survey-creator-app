<template>
  <div id="app">
    <header class="app-header">
      <div class="container">
        <h1 class="logo" @click="goHome">Survey Creator</h1>
        <nav>
          <router-link to="/surveys" class="nav-link">Surveys</router-link>
          <router-link to="/surveys/create" class="nav-link">Create Survey</router-link>
        </nav>
      </div>
    </header>
    <main class="app-main">
      <router-view />
    </main>
    <footer class="app-footer">
      <div class="container">
        <p>&copy; 2025 Survey Creator. Built with Domain-Driven Architecture.</p>
      </div>
    </footer>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'

const router = useRouter()

const goHome = () => {
  router.push('/')
}
</script>

<style>
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

body {
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, 
               Cantarell, 'Open Sans', 'Helvetica Neue', sans-serif;
  background: #f5f5f5;
  color: #333;
  line-height: 1.6;
}

#app {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
}

.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 2rem;
}

.app-header {
  background: white;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  position: sticky;
  top: 0;
  z-index: 100;
}

.app-header .container {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem 2rem;
}

.logo {
  font-size: 1.5rem;
  font-weight: 700;
  color: #3b82f6;
  cursor: pointer;
  margin: 0;
}

nav {
  display: flex;
  gap: 2rem;
}

.nav-link {
  text-decoration: none;
  color: #666;
  font-weight: 500;
  transition: color 0.2s;
  padding: 0.5rem 1rem;
  border-radius: 6px;
}

.nav-link:hover {
  color: #3b82f6;
  background: #f0f9ff;
}

.nav-link.router-link-active {
  color: #3b82f6;
  background: #dbeafe;
}

.app-main {
  flex: 1;
  padding: 2rem 0;
}

.app-footer {
  background: white;
  border-top: 1px solid #e0e0e0;
  padding: 2rem 0;
  margin-top: auto;
}

.app-footer .container {
  text-align: center;
}

.app-footer p {
  color: #666;
  font-size: 0.875rem;
}
</style>
