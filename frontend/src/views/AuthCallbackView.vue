<template>
  <div class="text-center mt-5">
    <h2>Autenticando...</h2>
    <p>Serás redirigido en un momento.</p>
  </div>
</template>

<script setup>
import { onMounted } from 'vue';
import { useRouter } from 'vue-router';

const router = useRouter();

onMounted(() => {
  // 1. Obtiene el token de la URL
  const params = new URLSearchParams(window.location.search);
  const token = params.get('token');

  if (token) {
    // 2. Guarda el token en el almacenamiento local
    localStorage.setItem('authToken', token);
    // 3. Redirige a la página principal de la aplicación
    router.push('/');
  } else {
    // Si no hay token, redirige a la página de login
    router.push('/login.html');
  }
});
</script>