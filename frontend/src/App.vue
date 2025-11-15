<script setup>
import Navbar from './components/Navbar.vue';
import ChatWidget from './components/ChatWidget.vue';
</script>

<style>
/* Estilos globales para la aplicación */
body {
  background-color: #e9ecef;
}
</style>


<template>
<div id="app-layout">
<Navbar />
<main class="container mt-4">
  <router-view></router-view>
</main>
  <ChatWidget />
</div>
</template>
