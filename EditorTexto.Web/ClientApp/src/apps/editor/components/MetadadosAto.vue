<template>
    <div class="metadados-ato">
        <p class="painel-secao-titulo">Dados do Ato</p>

        <div class="metadados-campo">
            <label>Tipo de Ato</label>
            <select :value="modelValue.tipoAto" @change="emitir('tipoAto', +$event.target.value)">
                <option v-for="tipo in tiposAto" :key="tipo.valor" :value="tipo.valor">
                    {{ tipo.label }}
                </option>
            </select>
        </div>

        <div class="metadados-campo">
            <label>Livro nº</label>
            <input type="text"
                   placeholder="Ex.: 300-A"
                   :value="modelValue.numeroLivro"
                   @input="emitir('numeroLivro', $event.target.value)" />
        </div>

        <div class="metadados-campo">
            <label>Folha</label>
            <input type="text"
                   placeholder="Ex.: 125"
                   :value="modelValue.folha"
                   @input="emitir('folha', $event.target.value)" />
        </div>

        <div class="metadados-campo">
            <label>Termo</label>
            <input type="text"
                   placeholder="Ex.: 1.847"
                   :value="modelValue.termo"
                   @input="emitir('termo', $event.target.value)" />
        </div>

        <div class="metadados-campo">
            <label>Status</label>
            <select :value="modelValue.status" @change="emitir('status', +$event.target.value)">
                <option v-for="s in statusDisponiveis" :key="s.valor" :value="s.valor">
                    {{ s.label }}
                </option>
            </select>
        </div>

        <div class="metadados-campo" v-if="modelValue.modeloNome">
            <label>Modelo Base</label>
            <span class="texto-suave">{{ modelValue.modeloNome }}</span>
        </div>

        <div class="metadados-campo">
            <label>Criado em</label>
            <span class="texto-suave">{{ formatarData(modelValue.criadoEm) }}</span>
        </div>

        <div class="metadados-campo" v-if="modelValue.alteradoEm">
            <label>Última alteração</label>
            <span class="texto-suave">{{ formatarData(modelValue.alteradoEm) }}</span>
        </div>
    </div>
</template>

<script setup>
const props = defineProps({
  modelValue: { type: Object, required: true }
})

const emit = defineEmits(['update:modelValue'])

const tiposAto = [
  { valor: 1, label: 'Procuração' },
  { valor: 2, label: 'Escritura Pública' },
  { valor: 3, label: 'Testamento' },
  { valor: 4, label: 'Ata Notarial' },
  { valor: 5, label: 'Reconhecimento de Firma' },
  { valor: 6, label: 'Autenticação' },
  { valor: 7, label: 'Outro' }
]

const statusDisponiveis = [
  { valor: 1, label: 'Rascunho' },
  { valor: 2, label: 'Em Revisão' },
  { valor: 3, label: 'Aprovado' },
  { valor: 4, label: 'Assinado' },
  { valor: 5, label: 'Cancelado' }
]

function emitir(campo, valor) {
  emit('update:modelValue', { ...props.modelValue, [campo]: valor })
}

function formatarData(valor) {
  if (!valor) return '—'
  return new Date(valor).toLocaleString('pt-BR', {
    day:    '2-digit',
    month:  '2-digit',
    year:   'numeric',
    hour:   '2-digit',
    minute: '2-digit'
  })
}
</script>