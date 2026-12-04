(function () {
    const STORAGE_KEY = 'bs_chatbot_session_v2';
    const DEFAULT_QUICK_PROMPTS = [
        'Tư vấn sách Toán 9+',
        'Tìm tài liệu Tiếng Anh',
        'Cách đặt giữ sách cũ',
        'Tư vấn sách Khối A00',
        'Sách lấy gốc cho người mới',
        'Tải tài liệu PDF miễn phí'
    ];

    const fabWrap = document.getElementById('chatbotFabWrap');
    const toggleBtn = document.getElementById('chatbotToggleBtn');
    const chatWindow = document.getElementById('chatbotWindow');
    const closeBtn = document.getElementById('chatbotCloseBtn');
    const resetBtn = document.getElementById('chatbotResetBtn');
    const messagesEl = document.getElementById('chatbotMessages');
    const quickBarEl = document.getElementById('chatbotQuickBar');
    const formEl = document.getElementById('chatbotForm');
    const inputEl = document.getElementById('chatbotInput');
    const sendBtn = document.getElementById('chatbotSendBtn');

    if (!fabWrap || !toggleBtn || !chatWindow || !messagesEl || !formEl || !inputEl) {
        return;
    }

    let isSending = false;
    let state = loadState();

    function createWelcomeState() {
        return {
            isOpen: false,
            quickPrompts: DEFAULT_QUICK_PROMPTS.slice(),
            messages: [
                {
                    role: 'bot',
                    text: 'Xin chào! Mình là **Trợ lý Bookstore**. Bạn đang cần tìm sách luyện thi theo khối, tài liệu PDF miễn phí hay cách đặt giữ sách cũ? Hãy bấm gợi ý nhanh bên dưới hoặc nhắn câu hỏi nhé!',
                    items: []
                }
            ]
        };
    }

    function loadState() {
        try {
            const raw = sessionStorage.getItem(STORAGE_KEY);
            if (!raw) return createWelcomeState();
            const parsed = JSON.parse(raw);
            if (!parsed || !Array.isArray(parsed.messages) || parsed.messages.length === 0) {
                return createWelcomeState();
            }
            return {
                isOpen: !!parsed.isOpen,
                quickPrompts: Array.isArray(parsed.quickPrompts) && parsed.quickPrompts.length
                    ? parsed.quickPrompts
                    : DEFAULT_QUICK_PROMPTS.slice(),
                messages: parsed.messages
            };
        } catch {
            return createWelcomeState();
        }
    }

    function saveState() {
        try {
            sessionStorage.setItem(STORAGE_KEY, JSON.stringify({
                isOpen: state.isOpen,
                quickPrompts: state.quickPrompts,
                messages: state.messages.slice(-24)
            }));
        } catch {
            // Ignore sessionStorage quota issues
        }
    }

    function escapeHtml(str) {
        return String(str ?? '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    function formatReplyText(raw) {
        let safe = escapeHtml(raw);
        safe = safe.replace(/\*\*([^*]+)\*\*/g, '<strong>$1</strong>');
        safe = safe.replace(/\*([^*]+)\*/g, '<em>$1</em>');
        safe = safe.replace(/\r?\n/g, '<br>');
        return safe;
    }

    function scrollToBottom(smooth) {
        messagesEl.scrollTo({
            top: messagesEl.scrollHeight,
            behavior: smooth ? 'smooth' : 'auto'
        });
    }

    function focusInputSmooth() {
        requestAnimationFrame(() => {
            if (state.isOpen && inputEl) {
                inputEl.focus();
            }
        });
    }

    function renderMiniCards(items) {
        if (!Array.isArray(items) || items.length === 0) return '';
        return '<div class="chatbot-cards-list">' + items.map(item => {
            const isExternal = /^https?:\/\//i.test(item.url || '');
            const targetAttr = isExternal ? ' target="_blank" rel="noopener"' : '';
            const badgeHtml = item.badge
                ? '<span class="badge bg-warning-subtle text-dark border border-warning-subtle mb-1" style="font-size:0.65rem;">' + escapeHtml(item.badge) + '</span>'
                : '';
            const origPriceHtml = item.originalPriceText
                ? '<span class="text-muted text-decoration-line-through ms-1" style="font-size:0.7rem;">' + escapeHtml(item.originalPriceText) + '</span>'
                : '';

            return (
                '<div class="chatbot-mini-card">' +
                    '<img src="' + escapeHtml(item.imageUrl || '/images/placeholder-book.svg') + '" ' +
                         'alt="' + escapeHtml(item.title) + '" ' +
                         'class="chatbot-mini-thumb" ' +
                         'onerror="this.src=\'/images/placeholder-book.svg\'" />' +
                    '<div class="flex-grow-1 min-w-0">' +
                        badgeHtml +
                        '<div class="chatbot-mini-title" title="' + escapeHtml(item.title) + '">' + escapeHtml(item.title) + '</div>' +
                        '<div class="text-muted text-truncate" style="font-size:0.71rem;">' + escapeHtml(item.subtitle) + '</div>' +
                        '<div class="d-flex align-items-center justify-content-between gap-2 mt-1">' +
                            '<div class="fw-bold text-primary" style="font-size:0.78rem;">' +
                                escapeHtml(item.priceText) + origPriceHtml +
                            '</div>' +
                            '<a href="' + escapeHtml(item.url || '/') + '"' + targetAttr + ' class="btn btn-primary btn-sm rounded-pill py-0 px-2 fw-semibold" style="font-size:0.7rem; line-height:1.7;">' +
                                escapeHtml(item.actionLabel || 'Xem / Mua ngay') +
                            '</a>' +
                        '</div>' +
                    '</div>' +
                '</div>'
            );
        }).join('') + '</div>';
    }

    function renderQuickBar() {
        if (!quickBarEl) return;
        const merged = [];
        const seen = new Set();
        (state.quickPrompts || []).concat(DEFAULT_QUICK_PROMPTS).forEach(p => {
            if (p && !seen.has(p)) {
                seen.add(p);
                merged.push(p);
            }
        });
        quickBarEl.innerHTML = merged.slice(0, 6).map(label =>
            '<button type="button" class="chatbot-quick-chip" data-prompt="' + escapeHtml(label) + '">' +
                escapeHtml(label) +
            '</button>'
        ).join('');
    }

    function renderMessages(smoothScroll) {
        messagesEl.innerHTML = state.messages.map(msg => {
            const cls = msg.role === 'user' ? 'chatbot-msg chatbot-msg-user' : 'chatbot-msg chatbot-msg-bot';
            const bodyHtml = msg.role === 'user' ? escapeHtml(msg.text) : formatReplyText(msg.text);
            const cardsHtml = msg.role === 'bot' ? renderMiniCards(msg.items) : '';
            return (
                '<div class="' + cls + '">' +
                    '<div class="chatbot-bubble">' + bodyHtml + '</div>' +
                    cardsHtml +
                '</div>'
            );
        }).join('');

        renderQuickBar();
        scrollToBottom(!!smoothScroll);
    }

    function syncOpenState() {
        chatWindow.classList.toggle('is-open', state.isOpen);
        chatWindow.setAttribute('aria-hidden', state.isOpen ? 'false' : 'true');
        fabWrap.classList.toggle('is-hidden', state.isOpen);
        toggleBtn.setAttribute('aria-expanded', state.isOpen ? 'true' : 'false');
        if (state.isOpen) {
            scrollToBottom(false);
            focusInputSmooth();
        }
    }

    function appendTypingIndicator() {
        removeTypingIndicator();
        const el = document.createElement('div');
        el.id = 'chatbotTypingNode';
        el.className = 'chatbot-msg chatbot-msg-bot';
        el.innerHTML = '<div class="chatbot-bubble"><span class="chatbot-typing-dots" aria-label="Đang trả lời"><span></span><span></span><span></span></span></div>';
        messagesEl.appendChild(el);
        scrollToBottom(true);
    }

    function removeTypingIndicator() {
        const node = document.getElementById('chatbotTypingNode');
        if (node) node.remove();
    }

    async function sendPrompt(text) {
        const trimmed = (text || '').trim();
        if (!trimmed || isSending) return;

        isSending = true;
        inputEl.value = '';
        sendBtn.disabled = true;

        state.messages.push({ role: 'user', text: trimmed });
        saveState();
        renderMessages(true);
        appendTypingIndicator();

        try {
            const resp = await fetch('/Chatbot/Ask', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ message: trimmed })
            });

            if (!resp.ok) {
                throw new Error('HTTP ' + resp.status);
            }

            const data = await resp.json();
            removeTypingIndicator();
            state.messages.push({
                role: 'bot',
                text: data.reply || 'Mình đã nhận câu hỏi nhưng chưa tìm thấy dữ liệu phù hợp.',
                items: Array.isArray(data.items) ? data.items : []
            });
            if (Array.isArray(data.suggestedPrompts) && data.suggestedPrompts.length > 0) {
                state.quickPrompts = data.suggestedPrompts;
            }
        } catch {
            removeTypingIndicator();
            state.messages.push({
                role: 'bot',
                text: 'Kết nối tạm thời bị gián đoạn, bạn thử gửi lại câu hỏi hoặc bấm vào **Liên hệ Zalo** ở chân trang nhé!',
                items: []
            });
        } finally {
            isSending = false;
            sendBtn.disabled = false;
            saveState();
            renderMessages(true);
            focusInputSmooth();
        }
    }

    toggleBtn.addEventListener('click', function () {
        state.isOpen = true;
        saveState();
        syncOpenState();
    });

    if (closeBtn) {
        closeBtn.addEventListener('click', function () {
            state.isOpen = false;
            saveState();
            syncOpenState();
        });
    }

    if (resetBtn) {
        resetBtn.addEventListener('click', function () {
            state = createWelcomeState();
            state.isOpen = true;
            saveState();
            renderMessages(false);
            syncOpenState();
        });
    }

    formEl.addEventListener('submit', function (e) {
        e.preventDefault();
        sendPrompt(inputEl.value);
    });

    inputEl.addEventListener('keydown', function (e) {
        if (e.key === 'Enter' && !e.shiftKey && !e.isComposing) {
            e.preventDefault();
            sendPrompt(inputEl.value);
        }
    });

    if (quickBarEl) {
        quickBarEl.addEventListener('click', function (e) {
            const chip = e.target.closest('.chatbot-quick-chip');
            if (!chip) return;
            const prompt = chip.dataset.prompt;
            if (prompt) sendPrompt(prompt);
        });
    }

    renderMessages(false);
    syncOpenState();
})();
