// =========================================================
// ENTRY POINT DO EDITOR
// Montado exclusivamente na view Views/Documento/Editor.cshtml.
// Recebe os dados do documento via elemento #editor-data
// embutido na view pelo Razor, para não precisar de uma
// chamada extra de API só para inicializar a tela.
// =========================================================

import '../styles/main.css'
import '../styles/editor.css'
import { createApp } from 'vue'
import EditorApp from '../apps/editor/EditorApp.vue'

// -----------------------------------------------------------
// Lê os dados iniciais embutidos pelo Razor na view.
// A view renderiza um elemento assim:
//
//   <script id="editor-data" type="application/json">
//     @Html.Raw(Json.Serialize(Model))
//   </script>
//
// Isso evita uma chamada de API redundante na inicialização
// e garante que o editor abre instantaneamente com os dados
// já disponíveis no HTML entregue pelo servidor.
// -----------------------------------------------------------
function lerDadosIniciais() {
    const el = document.getElementById('editor-data')
    if (!el) {
        console.error('[EditorTexto] Elemento #editor-data não encontrado na view.')
        return null
    }

    try {
        return JSON.parse(el.textContent)
    } catch (e) {
        console.error('[EditorTexto] Falha ao parsear dados iniciais do editor:', e)
        return null
    }
}

// -----------------------------------------------------------
// Ponto de montagem
// A view deve ter um elemento <div id="app-editor"></div>
// -----------------------------------------------------------
const mountEl = document.getElementById('app-editor')

if (mountEl) {
    const dadosIniciais = lerDadosIniciais()

    if (dadosIniciais) {
        const app = createApp(EditorApp, { documento: dadosIniciais })

        // Handler global de erros não capturados no Vue
        app.config.errorHandler = (err, instance, info) => {
            console.error('[EditorTexto] Erro Vue não capturado:', err, info)
            window.EditorTexto?.toast(
                'Ocorreu um erro inesperado. Seus dados foram salvos automaticamente.',
                'erro'
            )
        }

        app.mount(mountEl)
    }
} else {
    console.error('[EditorTexto] Elemento #app-editor não encontrado na view.')
}