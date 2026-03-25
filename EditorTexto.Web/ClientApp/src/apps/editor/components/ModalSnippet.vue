<template>
    <div class="modal-overlay" @click.self="$emit('fechar')">
        <div class="modal">
            <p class="modal-titulo">{{ snippet.nome }}</p>

            <p class="texto-suave mb-2" v-if="snippet.descricao">
                {{ snippet.descricao }}
            </p>

            <form @submit.prevent="confirmar">
                <div v-for="campo in schema"
                     :key="campo.campo"
                     class="form-grupo">
                    <label>
                        {{ campo.label }}
                        <span v-if="campo.obrigatorio" style="color: var(--cor-erro);">*</span>
                    </label>

                    <select v-if="campo.tipo === 'select'"
                            class="form-controle"
                            v-model="valores[campo.campo]"
                            :required="campo.obrigatorio">
                        <option value="">Selecione...</option>
                        <option v-for="op in campo.opcoes"
                                :key="op"
                                :value="op">
                            {{ op }}
                        </option>
                    </select>

                    <input v-else
                           class="form-controle"
                           :type="campo.tipo === 'number' ? 'number' : campo.tipo === 'date' ? 'date' : 'text'"
                           v-model="valores[campo.campo]"
                           :required="campo.obrigatorio"
                           :placeholder="campo.label" />

                    <span class="texto-erro" v-if="erros[campo.campo]">
                        {{ erros[campo.campo] }}
                    </span>
                </div>

                <div class="modal-acoes">
                    <button type="button" class="btn btn-secundario" @click="$emit('fechar')">
                        Cancelar
                    </button>
                    <button type="submit" class="btn btn-primario" :disabled="processando">
                        {{ processando ? 'Inserindo...' : 'Inserir no Texto' }}
                    </button>
                </div>
            </form>
        </div>
    </div>
</template>

<script setup>
import { ref, computed, reactive } from 'vue'

const props = defineProps({
  snippet:     { type: Object, required: true },
  processando: { type: Boolean, default: false }
})

const emit = defineEmits(['confirmar', 'fechar'])

const schema = computed(() => {
  if (!props.snippet.schemaFormulario) return []
  try {
    return JSON.parse(props.snippet.schemaFormulario)
  } catch {
    return []
  }
})

const valores = reactive({})
const erros   = reactive({})

function confirmar() {
  // Validação local antes de emitir
  let valido = true
  schema.value.forEach(campo => {
    if (campo.obrigatorio && !valores[campo.campo]) {
      erros[campo.campo] = `${campo.label} é obrigatório.`
      valido = false
    } else {
      delete erros[campo.campo]
    }
  })

  if (!valido) return

  emit('confirmar', props.snippet, { ...valores })
}
</script>