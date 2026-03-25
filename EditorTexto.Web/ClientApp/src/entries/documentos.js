// =========================================================
// ENTRY POINT DA LISTAGEM DE DOCUMENTOS
// Montado na view Views/Documento/Index.cshtml.
// Gerencia a tabela de documentos com busca, filtros e
// ações inline (excluir, mudar status) sem recarregar a página.
// =========================================================

import '../styles/main.css'
import { createApp, ref, reactive, onMounted } from 'vue'

const ListagemDocumentos = {
    setup() {
        const documentos = ref([])
        const carregando = ref(true)
        const erro = ref(null)
        const termoBusca = ref('')
        const filtroBusca = ref('')

        // -----------------------------------------------------------
        // Busca a lista inicial de documentos
        // -----------------------------------------------------------
        async function carregar(params = {}) {
            carregando.value = true
            erro.value = null

            try {
                const qs = new URLSearchParams(params).toString()
                const response = await fetch(`/api/documentos?${qs}`)

                if (!response.ok) throw new Error('Falha ao carregar documentos.')

                documentos.value = await response.json()
            } catch (e) {
                erro.value = e.message
            } finally {
                carregando.value = false
            }
        }

        // -----------------------------------------------------------
        // Busca por termo com debounce
        // -----------------------------------------------------------
        let debounceTimer = null

        async function buscar() {
            clearTimeout(debounceTimer)
            debounceTimer = setTimeout(async () => {
                if (!termoBusca.value || termoBusca.value.length < 2) {
                    await carregar()
                    return
                }

                carregando.value = true
                try {
                    const response = await fetch(
                        `/api/documentos/buscar?termo=${encodeURIComponent(termoBusca.value)}`
                    )
                    documentos.value = await response.json()
                } finally {
                    carregando.value = false
                }
            }, 350)
        }

        // -----------------------------------------------------------
        // Excluir documento
        // -----------------------------------------------------------
        async function excluir(id, titulo) {
            const confirma = window.confirm(
                `Deseja excluir o documento "${titulo}"?\nEsta ação não pode ser desfeita.`
            )
            if (!confirma) return

            try {
                const response = await fetch(`/api/documentos/${id}`, { method: 'DELETE' })

                if (!response.ok) {
                    const err = await response.json()
                    throw new Error(err.erro || 'Não foi possível excluir o documento.')
                }

                documentos.value = documentos.value.filter(d => d.id !== id)
                window.EditorTexto?.toast('Documento excluído com sucesso.', 'sucesso')
            } catch (e) {
                window.EditorTexto?.toast(e.message, 'erro')
            }
        }

        // -----------------------------------------------------------
        // Formatar data
        // -----------------------------------------------------------
        function formatarData(iso) {
            return window.EditorTexto?.formatarData(iso) ?? iso
        }

        // -----------------------------------------------------------
        // Badge CSS por status
        // -----------------------------------------------------------
        function badgeStatus(status) {
            const mapa = {
                0: 'badge-rascunho',
                1: 'badge-em-revisao',
                2: 'badge-aprovado',
                3: 'badge-assinado',
                4: 'badge-cancelado'
            }
            return `badge ${mapa[status] ?? 'badge-rascunho'}`
        }

        onMounted(() => carregar())

        return {
            documentos,
            carregando,
            erro,
            termoBusca,
            buscar,
            excluir,
            formatarData,
            badgeStatus
        }
    },

    template: `
    <div>
      <!-- Barra de busca -->
      <div class="flex gap-2 mb-2" style="align-items: center;">
        <input
          class="form-controle"
          type="text"
          placeholder="Buscar por título, participante ou número..."
          v-model="termoBusca"
          @input="buscar"
          style="max-width: 400px;"
        />
      </div>

      <!-- Estado de carregamento -->
      <div v-if="carregando" class="texto-suave texto-centro mt-3">
        Carregando documentos...
      </div>

      <!-- Erro -->
      <div v-else-if="erro" class="texto-erro mt-2">{{ erro }}</div>

      <!-- Tabela -->
      <div v-else-if="documentos.length > 0" style="overflow-x: auto;">
        <table class="tabela">
          <thead>
            <tr>
              <th>Título</th>
              <th>Tipo de Ato</th>
              <th>Status</th>
              <th>Livro / Folha</th>
              <th>Criado em</th>
              <th>Ações</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="doc in documentos" :key="doc.id">
              <td>{{ doc.titulo }}</td>
              <td>{{ doc.tipoAtoDescricao }}</td>
              <td>
                <span :class="badgeStatus(doc.status)">
                  {{ doc.statusDescricao }}
                </span>
              </td>
              <td>
                <span v-if="doc.numeroLivro">
                  Livro {{ doc.numeroLivro }}, fl. {{ doc.folha }}
                </span>
                <span v-else class="texto-suave">—</span>
              </td>
              <td>{{ formatarData(doc.criadoEm) }}</td>
              <td>
                <div class="flex gap-1">
                  <a
                    :href="'/Documento/Editor/' + doc.id"
                    class="btn btn-primario btn-sm"
                  >Editar</a>
                  <a
                    :href="'/Documento/Visualizar/' + doc.id"
                    class="btn btn-secundario btn-sm"
                  >Ver</a>
                  <button
                    class="btn btn-perigo btn-sm"
                    @click="excluir(doc.id, doc.titulo)"
                  >Excluir</button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Lista vazia -->
      <div v-else class="texto-suave texto-centro mt-3">
        Nenhum documento encontrado.
        <br/>
        <a href="/Documento/Novo" class="btn btn-primario mt-2">
          Criar primeiro documento
        </a>
      </div>
    </div>
  `
}

// -----------------------------------------------------------
// Montagem
// -----------------------------------------------------------
const mountEl = document.getElementById('app-documentos')

if (mountEl) {
    createApp(ListagemDocumentos).mount(mountEl)
}