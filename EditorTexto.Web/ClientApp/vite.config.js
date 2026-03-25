import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import { resolve } from 'path'

// =========================================================
// VITE CONFIG — EditorTexto
//
// Estratégia de múltiplos entry points:
// Cada view MVC que usa Vue tem seu próprio bundle isolado.
// O _Layout.cshtml carrega main.js em todas as páginas.
// Cada view carrega apenas seu entry point específico.
//
// Em desenvolvimento: npm run dev
//   O Vite sobe um servidor HMR na porta 5173.
//   O .NET faz proxy das requisições de assets para o Vite.
//   O launchSettings.json do .NET aponta ASPNETCORE_ENVIRONMENT=Development.
//
// Em produção: npm run build
//   Os bundles são emitidos em wwwroot/dist/.
//   O .NET serve os arquivos estáticos normalmente.
//   Nenhum processo Node é necessário em produção.
// =========================================================
export default defineConfig({
    plugins: [vue()],

    // -----------------------------------------------------------
    // Resolve de aliases para imports mais limpos nos componentes
    // -----------------------------------------------------------
    resolve: {
        alias: {
            '@': resolve(__dirname, 'src')
        }
    },

    // -----------------------------------------------------------
    // Múltiplos entry points
    // Cada chave vira um arquivo separado em wwwroot/dist/.
    // -----------------------------------------------------------
    build: {
        outDir: '../wwwroot/dist',
        emptyOutDir: true,
        sourcemap: false,

        rollupOptions: {
            input: {
                main: resolve(__dirname, 'src/entries/main.js'),
                editor: resolve(__dirname, 'src/entries/editor.js'),
                documentos: resolve(__dirname, 'src/entries/documentos.js')
            },
            output: {
                // Mantém os nomes previsíveis para referenciar nas views Razor
                entryFileNames: '[name].js',
                chunkFileNames: 'chunks/[name]-[hash].js',
                assetFileNames: 'assets/[name]-[hash][extname]'
            }
        }
    },

    // -----------------------------------------------------------
    // Servidor de desenvolvimento
    // Proxy repassa ao .NET apenas as rotas que NÃO são assets.
    // Assets (JS, CSS, Vue) são servidos pelo próprio Vite com HMR.
    // -----------------------------------------------------------
    server: {
        port: 5173,
        strictPort: true,
        proxy: {
            // Rotas de API e MVC vão para o .NET
            '/api': { target: 'https://localhost:7001', secure: false, changeOrigin: true },
            '/Documento': { target: 'https://localhost:7001', secure: false, changeOrigin: true },
            '/Home': { target: 'https://localhost:7001', secure: false, changeOrigin: true }
        }
    }
})