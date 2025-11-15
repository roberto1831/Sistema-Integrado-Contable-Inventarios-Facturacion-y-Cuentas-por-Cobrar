<template>
  <div>
    <div class="d-flex justify-content-between py-2" 
         :class="{'border-bottom': cuenta.Nivel === 0}"
         :style="{ 'padding-left': `${cuenta.Nivel * 20}px` }">
      <div>
        <span v-if="cuenta.Nivel === 0" class="fw-bold">{{ cuenta.Codigo }} - {{ cuenta.Nombre }}</span>
        <span v-else>{{ cuenta.Codigo }} {{ cuenta.Nombre }}</span>
      </div>
      <div>
        <span :class="saldoClass">${{ cuenta.Saldo.toFixed(2) }}</span>
      </div>
    </div>
    
    <CuentaBalance 
      v-for="subcuenta in cuenta.SubCuentas" 
      :key="subcuenta.Codigo" 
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
  return props.cuenta.Saldo > 0 ? 'text-success fw-bold' : 'text-danger fw-bold';
});
</script>