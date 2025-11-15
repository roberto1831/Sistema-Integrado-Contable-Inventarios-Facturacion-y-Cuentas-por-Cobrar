<template>
  <div>
    <div class="d-flex justify-content-between py-2 border-bottom" 
         :style="{ 'padding-left': `${cuenta.Nivel * 20}px` }">
      <div>
        <span class="fw-bold" v-if="cuenta.Nivel === 0">{{ cuenta.codigo }} - {{ cuenta.nombre }}</span>
        <span v-else>{{ cuenta.codigo }} {{ cuenta.nombre }}</span>
      </div>
      <div>
        <span class="fw-bold" :class="saldoClass">${{ cuenta.saldo }}</span>
      </div>
    </div>
    
    <CuentaBalance 
      v-for="subcuenta in cuenta.subCuentas" 
      :key="subcuenta.codigo" 
      :cuenta="subcuenta"
    />
  </div>
</template>

<script setup>
import { computed } from 'vue';

const props = defineProps({
  cuenta: {
    type: Object,
    required: true
  }
});

const saldoClass = computed(() => {
  if (props.cuenta.Saldo === 0) return 'text-muted';
  return props.cuenta.Saldo > 0 ? 'text-success' : 'text-danger';
});
</script>