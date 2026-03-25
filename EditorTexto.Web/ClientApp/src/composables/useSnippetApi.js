export function useSnippetApi() {

    async function listarPorModelo(modeloId) {
        const response = await fetch(`/api/snippets/por-modelo/${modeloId}`)
        if (!response.ok) return []
        return response.json()
    }

    async function instanciar(payload) {
        const response = await fetch('/api/snippets/instanciar', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        })
        return response.json()
    }

    return { listarPorModelo, instanciar }
}