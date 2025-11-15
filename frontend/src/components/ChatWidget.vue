<template>
  <div class="chat-widget-container">
    <button class="chat-toggle-button" @click="toggleChat">
      <svg v-if="!isChatOpen" xmlns="http://www.w3.org/2000/svg" width="24" height="24" fill="currentColor" class="bi bi-question-circle-fill" viewBox="0 0 16 16"><path d="M16 8A8 8 0 1 1 0 8a8 8 0 0 1 16 0M5.496 6.033h.825c.138 0 .248-.113.266-.25.09-.656.54-1.134 1.342-1.134.686 0 1.314.343 1.314 1.168 0 .635-.374.927-.965 1.371-.673.489-1.206 1.06-1.168 1.987l.003.217a.25.25 0 0 0 .25.246h.811a.25.25 0 0 0 .25-.25v-.105c0-.718.273-.927 1.01-1.486.609-.463 1.244-1.057 1.244-2.056 0-1.511-1.276-2.241-2.673-2.241-1.267 0-2.655.59-2.75 2.286a.237.237 0 0 0 .241.247Z" /><path d="M8 15A7 7 0 1 0 8 1a7 7 0 0 0 0 14m0 1A8 8 0 1 1 8 0a8 8 0 0 1 0 16" /><path d="m8.93 6.588-2.29.287-.082.38.45.083c.294.07.352.176.288.469l-.738 3.468c-.064.293.006.399.287.47l.45.083.082.38-2.29.287-.082-.38.45-.083a.498.498 0 0 0 .415-.39c.07-.324.04-1.07.114-1.521.13-.82.695-1.575 1.553-1.575.825 0 1.328.613 1.328 1.355 0 .52-.31.843-.643 1.111l-.738.575c-.25.195-.335.328-.316.484l.082.38h.905l-.082-.38c.038-.259.114-.494.335-.688l.738-.575c.315-.246.394-.495.394-.693 0-.613-.56-1.168-1.2-1.168-.561 0-1.057.4-1.2.982l-.082.38Zm.052 3.286a.548.548 0 0 0 .548.548h.905a.548.548 0 0 0 .548-.548l-.082-.38h-.905l-.082.38Z"/></svg>
      <svg v-else xmlns="http://www.w3.org/2000/svg" width="24" height="24" fill="currentColor" class="bi bi-x-lg" viewBox="0 0 16 16"><path d="M2.146 2.854a.5.5 0 1 1 .708-.708L8 7.293l5.146-5.147a.5.5 0 0 1 .708.708L8.707 8l5.147 5.146a.5.5 0 0 1-.708.708L8 8.707l-5.146 5.147a.5.5 0 0 1-.708-.708L7.293 8z"/></svg>
    </button>

    <div v-if="isChatOpen" class="chat-window">
      <div class="chat-header">
        Soporte en Línea
        <span :class="['connection-status', isConnected ? 'connected' : '']"></span>
      </div>
      <div class="chat-body">
        <div v-for="(msg, index) in messages" :key="index" class="message" :class="msg.isMe ? 'my-message' : 'other-message'">
          <strong>{{ msg.user }}:</strong> {{ msg.text }}
        </div>
      </div>
      <div class="chat-footer">
        <form @submit.prevent="sendMessage" class="d-flex">
          <input type="text" v-model="newMessage" placeholder="Escribe un mensaje..." class="form-control me-2" :disabled="!isConnected">
          <button type="submit" class="btn btn-primary" :disabled="!isConnected">Enviar</button>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue';
import { HubConnectionBuilder } from '@microsoft/signalr';

const isChatOpen = ref(false);
const isConnected = ref(false);
const messages = ref([]);
const newMessage = ref('');
const userName = ref('Usuario' + Math.floor(Math.random() * 100)); // Nombre de usuario aleatorio

let connection = null;

const toggleChat = () => {
  isChatOpen.value = !isChatOpen.value;
};

const sendMessage = async () => {
  if (newMessage.value.trim() === '' || !connection) return;
  try {
    await connection.invoke('EnviarMensaje', userName.value, newMessage.value);
    messages.value.push({ user: userName.value, text: newMessage.value, isMe: true });
    newMessage.value = '';
  } catch (err) {
    console.error('Error al enviar mensaje:', err);
  }
};

onMounted(() => {
  // Construir la conexión a nuestro Hub de SignalR
  connection = new HubConnectionBuilder()
      .withUrl("http://localhost:5074/chatHub") // URL del Hub en el backend
      .withAutomaticReconnect()
      .build();

  // Escuchar mensajes entrantes del servidor
  connection.on("RecibirMensaje", (user, message) => {
    // Evitar añadir nuestros propios mensajes dos veces
    if (user !== userName.value) {
      messages.value.push({ user: user, text: message, isMe: false });
    }
  });

  // Iniciar la conexión
  connection.start()
      .then(() => {
        isConnected.value = true;
        console.log("Conectado al chat de soporte.");
      })
      .catch(err => console.error("Error de conexión con SignalR: ", err));
});

onUnmounted(() => {
  // Detener la conexión cuando el componente se destruye
  if (connection) {
    connection.stop();
  }
});
</script>

<style scoped>
.chat-widget-container {
  position: fixed;
  bottom: 20px;
  right: 20px;
  z-index: 1000;
}
.chat-toggle-button {
  width: 60px;
  height: 60px;
  border-radius: 50%;
  background-color: #0d6efd;
  color: white;
  border: none;
  box-shadow: 0 4px 8px rgba(0,0,0,0.2);
  display: flex;
  justify-content: center;
  align-items: center;
  cursor: pointer;
}
.chat-window {
  position: absolute;
  bottom: 80px;
  right: 0;
  width: 350px;
  height: 450px;
  background-color: white;
  border-radius: 10px;
  box-shadow: 0 4px 12px rgba(0,0,0,0.2);
  display: flex;
  flex-direction: column;
}
.chat-header {
  padding: 1rem;
  background-color: #f8f9fa;
  border-bottom: 1px solid #dee2e6;
  border-top-left-radius: 10px;
  border-top-right-radius: 10px;
  font-weight: bold;
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.connection-status {
  width: 10px;
  height: 10px;
  background-color: #dc3545; /* Rojo por defecto */
  border-radius: 50%;
  transition: background-color 0.3s;
}
.connection-status.connected {
  background-color: #198754; /* Verde cuando está conectado */
}
.chat-body {
  flex-grow: 1;
  padding: 1rem;
  overflow-y: auto;
}
.message {
  margin-bottom: 0.5rem;
  padding: 0.5rem 1rem;
  border-radius: 1rem;
  max-width: 80%;
}
.my-message {
  background-color: #0d6efd;
  color: white;
  margin-left: auto;
  text-align: right;
}
.other-message {
  background-color: #e9ecef;
  color: #212529;
  margin-right: auto;
}
.chat-footer {
  padding: 1rem;
  border-top: 1px solid #dee2e6;
}
</style>