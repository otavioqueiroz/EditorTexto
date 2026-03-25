<template>
    <div class="painel-participantes">
        <p class="painel-secao-titulo">Participantes</p>

        <div v-if="participantes.length === 0" class="texto-suave texto-centro mt-2">
            Nenhum participante vinculado.
        </div>

        <div v-for="(p, idx) in participantes"
             :key="idx"
             class="participante-item">
            <div class="participante-info">
                <div class="participante-papel">{{ labelPapel(p.tipoParticipante) }}</div>
                <div class="participante-nome">{{ p.nomeCompleto }}</div>
                <div class="participante-cpf" v-if="p.cpf">{{ p.cpf }}</div>
            </div>
            <div class="participante-acoes">
                <button class="participante-inserir-btn"
                        title="Inserir qualificação no texto"
                        @click="$emit('inserir-qualificacao', p)">
                    ↵
                </button>
                <button class="participante-remover-btn"
                        title="Remover participante"
                        @click="$emit('remover', idx)">
                    ×
                </button>
            </div>
        </div>

        <div class="mt-2">
            <p class="painel-secao-titulo mt-1">Adicionar</p>
            <div style="display: flex; flex-wrap: wrap; gap: 0.35rem;">
                <button v-for="papel in papeis"
                        :key="papel.valor"
                        class="btn btn-secundario btn-sm"
                        @click="$emit('adicionar', papel.valor)">
                    + {{ papel.label }}
                </button>
            </div>
        </div>
    </div>
</template>

<script setup>
defineProps({
  participantes: { type: Array, default: () => [] }
})

defineEmits(['adicionar', 'remover', 'inserir-qualificacao'])

const papeis = [
  { valor: 1,  label: 'Outorgante' },
  { valor: 2,  label: 'Outorgado' },
  { valor: 3,  label: 'Vendedor' },
  { valor: 4,  label: 'Comprador' },
  { valor: 5,  label: 'Testemunha' },
  { valor: 6,  label: 'Interveniente' },
  { valor: 7,  label: 'Outro' }
]

function labelPapel(valor) {
  return papeis.find(p => p.valor === valor)?.label ?? 'Participante'
}
</script>