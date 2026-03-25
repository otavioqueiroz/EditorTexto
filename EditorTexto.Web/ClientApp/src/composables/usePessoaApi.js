export function usePessoaApi() {

    async function buscar(termo) {
        if (!termo || termo.length < 2) return []
        const response = await fetch(
            `/api/pessoas/buscar?termo=${encodeURIComponent(termo)}`)
        if (!response.ok) return []
        return response.json()
    }

    async function obter(id) {
        const response = await fetch(`/api/pessoas/${id}`)
        if (!response.ok) return null
        return response.json()
    }

    return { buscar, obter }
}