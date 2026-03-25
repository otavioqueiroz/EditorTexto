<template>
    <div class="modal-overlay" @click.self="$emit('fechar')">
        <div class="modal">
            <p class="modal-titulo">
                Buscar Pessoa —
                <span style="font-weight: 400; font-size: 0.9rem;">{{ labelPapel }}</span>
            </p>

            <div class="form-grupo">
                <input ref="inputBusca"
                       class="form-controle"
                       type="text"
                       placeholder="Nome ou CPF (mínimo 2 caracteres)"
                       v-model="termo"
                       @input="buscarDebounce" />
            </div>

            <div v-if="carregando" class="busca-vazia">Buscando...</div>

            <div v-else-if="resultados.length === 0 && termoBuscado" class="busca-vazia">
                Nenhuma pessoa encontrada para "{{ termoBuscado }}".
            </div>

            <div v-else-if="resultados.length > 0" style="border: 1px solid var(--cor-borda); border-radius: var(--radius); overflow: hidden;">
                <div v-for="pessoa in resultados"
                     :key="pessoa.id"
                     class="busca-resultado-item"
                     @click="selecionar(pessoa)">
                    <div class="busca-resultado-nome">{{ pessoa.nomeCompleto }}</div>
                    <div class="busca-resultado-cpf">CPF: {{ pessoa.cpf ?? 'Não informado' }}</div>
                    <div class="busca-resultado-detalhe">
                        {{ pessoa.profissao }}
                        <span v-if="pessoa.cidade"> — {{ pessoa.cidade }}/{{ pessoa.uf }}</span>
                    </div>
                </div>
            </div>

            <div class="modal-acoes">
                <button class="btn btn-secundario" @click="$emit('fechar')">Cancelar</button>
            </div>
        </div>
    </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { usePessoaApi } from '../../../composables/usePessoaApi.js'

const props = defineProps({
  tipoParticipante: { type: Number, required: true }
})

const emit = defineEmits(['selecionar', 'fechar'])

const { buscar } = usePessoaApi()

const termo        = ref('')
const termoBuscado = ref('')
const resultados   = ref([])
const carregando   = ref(false)
const inputBusca   = ref(null)

let debounceTimer = null

const papeis = {
  1: 'Outorgante', 2: 'Outorgado',  3: 'Vendedor',
  4: 'Comprador',  5: 'Testemunha', 6: 'Interveniente', 7: 'Outro'
}

const labelPapel = papeis[props.tipoParticipante] ?? 'Participante'

function buscarDebounce() {
  clearTimeout(debounceTimer)
  debounceTimer = setTimeout(executarBusca, 350)
}

async function executarBusca() {
  if (termo.value.length < 2) {
    resultados.value   = []
    termoBuscado.value = ''
    return
  }

  carregando.value   = true
  termoBuscado.value = termo.value

  try {
    resultados.value = await buscar(termo.value)
  } finally {
    carregando.value = false
  }
}

function selecionar(pessoa) {
  emit('selecionar', pessoa)
}

onMounted(() => {
  inputBusca.value?.focus()
})
</script>