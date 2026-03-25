export function useDocumentoApi() {

    async function salvar(payload) {
        const url = payload.id ? `/api/documentos/${payload.id}` : '/api/documentos'
        const method = payload.id ? 'PUT' : 'POST'

        const response = await fetch(url, {
            method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        })

        if (!response.ok) {
            const erro = await response.json()
            throw new Error(erro.erro || 'Erro ao salvar documento.')
        }

        return response.json()
    }

    async function listar(params = {}) {
        const qs = new URLSearchParams(params).toString()
        const response = await fetch(`/api/documentos?${qs}`)
        if (!response.ok) throw new Error('Erro ao listar documentos.')
        return response.json()
    }

    async function buscar(termo) {
        const response = await fetch(`/api/documentos/buscar?termo=${encodeURIComponent(termo)}`)
        if (!response.ok) throw new Error('Erro ao buscar documentos.')
        return response.json()
    }

    return { salvar, listar, buscar }
}