<template>
    <div class="painel-snippets">
        <p class="painel-secao-titulo">Cláusulas e Blocos</p>

        <div v-if="snippets.length === 0" class="texto-suave texto-centro mt-2">
            Nenhum snippet disponível para este modelo.
        </div>

        <div v-for="snippet in snippets"
             :key="snippet.id"
             class="snippet-item"
             @click="$emit('inserir', snippet)"
             :title="snippet.descricao">
            <span class="snippet-tipo-badge">{{ snippet.tipoDescricao }}</span>
            <div class="snippet-nome">{{ snippet.nome }}</div>
            <div class="snippet-desc" v-if="snippet.descricao">{{ snippet.descricao }}</div>
        </div>
    </div>
</template>

<script setup>
defineProps({
  snippets: { type: Array, default: () => [] }
})

defineEmits(['inserir'])
</script>