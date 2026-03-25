// =========================================================
// ENTRY POINT PRINCIPAL
// Importado em todas as views via _Layout.cshtml.
// Contém apenas estilos globais e utilitários compartilhados
// que precisam estar presentes em qualquer página do módulo.
// NÃO monta nenhuma aplicação Vue aqui — cada view tem seu
// próprio entry point específico em entries/.
// =========================================================

import '../styles/main.css'

// Utilitário global de notificações (toast simples sem dependência externa)
window.EditorTexto = window.EditorTexto || {}

window.EditorTexto.toast = function (mensagem, tipo = 'info', duracao = 3500) {
    const cores = {
        info: '#1a3a5c',
        sucesso: '#27ae60',
        erro: '#c0392b',
        aviso: '#e67e22'
    }

    const el = document.createElement('div')

    Object.assign(el.style, {
        position: 'fixed',
        bottom: '1.5rem',
        right: '1.5rem',
        background: cores[tipo] ?? cores.info,
        color: '#fff',
        padding: '0.75rem 1.25rem',
        borderRadius: '6px',
        fontSize: '0.875rem',
        fontFamily: 'Segoe UI, system-ui, sans-serif',
        boxShadow: '0 4px 12px rgba(0,0,0,0.2)',
        zIndex: '9999',
        maxWidth: '360px',
        lineHeight: '1.4',
        opacity: '0',
        transition: 'opacity 200ms ease'
    })

    el.textContent = mensagem
    document.body.appendChild(el)

    // Fade in
    requestAnimationFrame(() => {
        requestAnimationFrame(() => { el.style.opacity = '1' })
    })

    // Fade out e remoção
    setTimeout(() => {
        el.style.opacity = '0'
        el.addEventListener('transitionend', () => el.remove())
    }, duracao)
}

// Utilitário de formatação de datas no padrão brasileiro
window.EditorTexto.formatarData = function (isoString) {
    if (!isoString) return '—'
    const d = new Date(isoString)
    return d.toLocaleDateString('pt-BR', {
        day: '2-digit',
        month: '2-digit',
        year: 'numeric'
    })
}

// Utilitário de formatação de CPF
window.EditorTexto.formatarCpf = function (cpf) {
    if (!cpf) return ''
    const limpo = cpf.replace(/\D/g, '')
    return limpo.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4')
}