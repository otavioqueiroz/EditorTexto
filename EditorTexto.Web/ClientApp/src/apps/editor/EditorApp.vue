<template>
    <div class="editor-shell">

        <!-- Barra superior: metadados e ações -->
        <div class="editor-topbar">
            <div class="topbar-left">
                <input v-model="estado.titulo"
                       class="titulo-input"
                       placeholder="Título do documento"
                       @blur="salvarRascunho" />
                <span class="status-badge" :class="statusClass">
                    {{ estado.statusDescricao }}
                </span>
            </div>

            <div class="topbar-right">
                <button @click="salvarRascunho" :disabled="salvando" class="btn btn-secondary">
                    {{ salvando ? 'Salvando...' : 'Salvar' }}
                </button>
                <button @click="gerarPdf" :disabled="gerandoPdf" class="btn btn-primary">
                    {{ gerandoPdf ? 'Gerando PDF...' : 'Gerar PDF' }}
                </button>
            </div>
        </div>

        <!-- Corpo: painel lateral + área de edição -->
        <div class="editor-body">

            <!-- Painel lateral: participantes, imóveis, veículos, snippets -->
            <aside class="editor-sidebar">
                <PainelParticipantes :participantes="estado.participantes"
                                     @adicionar="adicionarParticipante"
                                     @remover="removerParticipante" />
                <PainelSnippets :snippets="snippetsDisponiveis"
                                @inserir="inserirSnippet" />
            </aside>

            <!-- Área central: editor TipTap simulando página A4 -->
            <div class="editor-area">
                <div class="editor-a4-wrapper">
                    <div class="editor-a4-page">
                        <editor-content :editor="editor" />
                    </div>
                </div>
            </div>

            <!-- Painel direito: metadados do ato -->
            <aside class="editor-meta">
                <MetadadosAto :tipo-ato="estado.tipoAto"
                              :numero-livro="estado.numeroLivro"
                              :folha="estado.folha"
                              :termo="estado.termo"
                              @update="atualizarMetadados" />
            </aside>

        </div>

        <!-- Modal de instanciação de snippet -->
        <ModalSnippet v-if="snippetAtivo"
                      :snippet="snippetAtivo"
                      @confirmar="confirmarSnippet"
                      @cancelar="snippetAtivo = null" />

        <!-- Modal de busca de pessoas -->
        <ModalBuscaPessoa v-if="buscandoPessoa"
                          :tipo-participante="tipoParticipanteAtivo"
                          @selecionar="selecionarPessoa"
                          @cancelar="buscandoPessoa = false" />

    </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted, onBeforeUnmount } from 'vue'
import { useEditor, EditorContent } from '@tiptap/vue-3'
import StarterKit from '@tiptap/starter-kit'
import Underline from '@tiptap/extension-underline'
import TextAlign from '@tiptap/extension-text-align'
import Placeholder from '@tiptap/extension-placeholder'

import PainelParticipantes from './components/PainelParticipantes.vue'
import PainelSnippets from './components/PainelSnippets.vue'
import MetadadosAto from './components/MetadadosAto.vue'
import ModalSnippet from './components/ModalSnippet.vue'
import ModalBuscaPessoa from './components/ModalBuscaPessoa.vue'

import { useDocumentoApi } from '@/composables/useDocumentoApi'
import { useSnippetApi } from '@/composables/useSnippetApi'

// -------------------------------------------------------------------------
// Props: dados hidratados pelo Razor na abertura da página
// -------------------------------------------------------------------------
const props = defineProps({
  documento: { type: Object, required: true },
  config:    { type: Object, default: () => ({}) }
})

// -------------------------------------------------------------------------
// Estado reativo
// -------------------------------------------------------------------------
const estado = reactive({
  id:              props.documento.id,
  titulo:          props.documento.titulo || '',
  tipoAto:         props.documento.tipoAto,
  statusDescricao: props.documento.statusDescricao || 'Rascunho',
  numeroLivro:     props.documento.numeroLivro || '',
  folha:           props.documento.folha || '',
  termo:           props.documento.termo || '',
  participantes:   props.documento.participantes || [],
  imoveisIds:      (props.documento.imoveis || []).map(i => i.imovelId),
  veiculosIds:     (props.documento.veiculos || []).map(v => v.veiculoId),
})

const salvando       = ref(false)
const gerandoPdf     = ref(false)
const snippetAtivo   = ref(null)
const buscandoPessoa = ref(false)
const tipoParticipanteAtivo = ref(null)
const snippetsDisponiveis   = ref([])

const { salvar, gerarPdf: apiGerarPdf } = useDocumentoApi()
const { listarPorModelo, instanciar }   = useSnippetApi()

// -------------------------------------------------------------------------
// TipTap
// -------------------------------------------------------------------------
const editor = useEditor({
  content: props.documento.documentoJson
    ? JSON.parse(props.documento.documentoJson)
    : '',
  extensions: [
    StarterKit,
    Underline,
    TextAlign.configure({ types: ['heading', 'paragraph'] }),
    Placeholder.configure({ placeholder: 'Comece a redigir o ato notarial...' })
  ],
  // Autosalvamento a cada 30 segundos se houver alterações
  onUpdate: ({ editor }) => {
    agendarAutosave()
  }
})

// -------------------------------------------------------------------------
// Autosave com debounce de 30 segundos
// -------------------------------------------------------------------------
let autosaveTimer = null

function agendarAutosave() {
  clearTimeout(autosaveTimer)
  autosaveTimer = setTimeout(salvarRascunho, 30_000)
}

onBeforeUnmount(() => clearTimeout(autosaveTimer))

// -------------------------------------------------------------------------
// Ações
// -------------------------------------------------------------------------
async function salvarRascunho() {
  if (salvando.value) return
  salvando.value = true

  try {
    const payload = {
      id:          estado.id,
      titulo:      estado.titulo,
      tipoAto:     estado.tipoAto,
      numeroLivro: estado.numeroLivro,
      folha:       estado.folha,
      termo:       estado.termo,
      documentoJson: JSON.stringify(editor.value.getJSON()),
      documentoHtml: editor.value.getHTML(),
      participantes: estado.participantes.map((p, idx) => ({
        tipoParticipante: p.tipoParticipante,
        ordem:            idx,
        pessoaExternaId:  p.pessoaExternaId
      })),
      imoveisIds:  estado.imoveisIds,
      veiculosIds: estado.veiculosIds
    }

    const resultado = await salvar(payload)
    estado.id = resultado.id
  } finally {
    salvando.value = false
  }
}

async function gerarPdf() {
  // Salva antes de gerar para garantir que o PDF reflita o estado atual
  await salvarRascunho()
  if (!estado.id) return

  gerandoPdf.value = true
  try {
    const response = await fetch(`/api/documentos/${estado.id}/pdf`)
    const blob = await response.blob()
    const url = URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = `documento_${estado.id}.pdf`
    a.click()
    URL.revokeObjectURL(url)
  } finally {
    gerandoPdf.value = false
  }
}

function atualizarMetadados(dados) {
  Object.assign(estado, dados)
}

// -------------------------------------------------------------------------
// Participantes
// -------------------------------------------------------------------------
function adicionarParticipante(tipoParticipante) {
  tipoParticipanteAtivo.value = tipoParticipante
  buscandoPessoa.value = true
}

function selecionarPessoa(pessoa) {
  estado.participantes.push({
    tipoParticipante:   tipoParticipanteAtivo.value,
    pessoaExternaId:    pessoa.id,
    nomeCompleto:       pessoa.nomeCompleto,
    cpf:                pessoa.cpf,
    qualificacaoNotarial: pessoa.qualificacaoNotarial
  })
  buscandoPessoa.value = false
  tipoParticipanteAtivo.value = null
}

function removerParticipante(index) {
  estado.participantes.splice(index, 1)
}

// -------------------------------------------------------------------------
// Snippets
// -------------------------------------------------------------------------
async function inserirSnippet(snippet) {
  if (snippet.schemaFormulario) {
    // Snippet com formulário: abre o modal para preenchimento
    snippetAtivo.value = snippet
  } else {
    // Snippet sem formulário: insere diretamente
    await confirmarSnippet(snippet, {})
  }
}

async function confirmarSnippet(snippet, valores) {
  try {
    const resultado = await instanciar({
      snippetId: snippet.id,
      valores
    })

    if (resultado.sucesso) {
      editor.value
        .chain()
        .focus()
        .insertContent(resultado.textoGerado)
        .run()
    }
  } finally {
    snippetAtivo.value = null
  }
}

// -------------------------------------------------------------------------
// Inicialização
// -------------------------------------------------------------------------
onMounted(async () => {
  if (props.documento.modeloId) {
    snippetsDisponiveis.value =
      await listarPorModelo(props.documento.modeloId)
  }
})

const statusClass = computed(() => ({
  'status-rascunho':   estado.statusDescricao === 'Rascunho',
  'status-em-revisao': estado.statusDescricao === 'EmRevisao',
  'status-aprovado':   estado.statusDescricao === 'Aprovado',
  'status-assinado':   estado.statusDescricao === 'Assinado',
  'status-cancelado':  estado.statusDescricao === 'Cancelado',
}))
</script>