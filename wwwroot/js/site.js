(function () {
    const SAVED_KEY = 'bs2k9_saved_books';
    const COMPARE_KEY = 'bs2k9_compare_books';
    let serverSavedItems = null;

    function isStudentLoggedIn() {
        return !!(window.BS2K9_STUDENT && window.BS2K9_STUDENT.isAuthenticated);
    }

    function loadJsonArray(key) {
        try {
            const raw = localStorage.getItem(key);
            const parsed = raw ? JSON.parse(raw) : [];
            return Array.isArray(parsed) ? parsed : [];
        } catch {
            return [];
        }
    }

    function saveJsonArray(key, items) {
        localStorage.setItem(key, JSON.stringify(items));
    }

    function escapeHtml(str) {
        return String(str ?? '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    function showToastMessage(htmlMessage, variant = 'warning') {
        let toastBox = document.getElementById('bs2k9ToastBox');
        if (!toastBox) {
            toastBox = document.createElement('div');
            toastBox.id = 'bs2k9ToastBox';
            toastBox.style.cssText = 'position:fixed;top:76px;right:20px;z-index:1090;max-width:360px;';
            document.body.appendChild(toastBox);
        }
        const alert = document.createElement('div');
        alert.className = 'alert alert-' + variant + ' shadow border py-2 px-3 small fw-semibold mb-2';
        alert.innerHTML = htmlMessage;
        toastBox.appendChild(alert);
        setTimeout(() => alert.remove(), 4000);
    }

    function getActiveSavedItems() {
        if (isStudentLoggedIn() && Array.isArray(serverSavedItems)) {
            return serverSavedItems;
        }
        return loadJsonArray(SAVED_KEY);
    }

    function getSavedIdSet() {
        if (isStudentLoggedIn()) {
            if (Array.isArray(serverSavedItems)) {
                return new Set(serverSavedItems.map(b => String(b.id)));
            }
            const serverIds = Array.isArray(window.BS2K9_STUDENT.savedIds) ? window.BS2K9_STUDENT.savedIds : [];
            return new Set(serverIds.map(id => String(id)));
        }
        return new Set(loadJsonArray(SAVED_KEY).map(b => String(b.id)));
    }

    function renderSavedUI() {
        const items = getActiveSavedItems();
        const savedIds = getSavedIdSet();

        const badge = document.getElementById('savedBooksCountBadge');
        if (badge) {
            badge.textContent = String(savedIds.size);
        }

        document.querySelectorAll('.js-save-book-btn').forEach(btn => {
            const id = String(btn.dataset.bookId || '');
            const isSaved = savedIds.has(id);
            const isFull = btn.dataset.labelMode === 'full';
            const icon = btn.querySelector('i');
            const labelSpan = btn.querySelector('span');

            if (isSaved) {
                btn.classList.remove('btn-outline-danger');
                btn.classList.add('btn-danger', 'text-white');
                if (icon) icon.className = isFull ? 'bi bi-bookmark-heart-fill me-2' : 'bi bi-bookmark-heart-fill';
                if (labelSpan) labelSpan.textContent = 'Đã lưu quan tâm';
                btn.title = 'Bỏ khỏi sách quan tâm';
            } else {
                btn.classList.remove('btn-danger', 'text-white');
                btn.classList.add('btn-outline-danger');
                if (icon) icon.className = isFull ? 'bi bi-bookmark-heart me-2' : 'bi bi-bookmark-heart';
                if (labelSpan) labelSpan.textContent = 'Lưu sách quan tâm';
                btn.title = 'Lưu sách quan tâm';
            }
        });

        const listEl = document.getElementById('savedBooksList');
        const clearBtn = document.getElementById('clearSavedBooksBtn');
        if (listEl) {
            if (items.length === 0) {
                listEl.innerHTML =
                    '<div class="text-center text-muted py-5">' +
                    '<i class="bi bi-bookmark-heart fs-1 d-block mb-2 opacity-50"></i>' +
                    '<div class="fw-semibold mb-1">Chưa có sách nào được lưu</div>' +
                    '<small>Bấm nút <strong>Lưu sách quan tâm</strong> để lưu lại các đầu sách bạn đang cân nhắc nhé.</small>' +
                    '</div>';
                if (clearBtn) clearBtn.style.display = 'none';
            } else {
                if (clearBtn) clearBtn.style.display = isStudentLoggedIn() ? 'none' : 'inline-block';
                listEl.innerHTML = items.map(b => {
                    const safeUrl = escapeHtml(b.url || ('/Books/Details/' + b.id));
                    const safeAff = escapeHtml(b.affiliateUrl || '#');
                    const safeImg = escapeHtml(b.imageUrl || '/images/placeholder-book.svg');
                    return (
                        '<div class="d-flex gap-3 p-2 border rounded-3 bg-light align-items-center">' +
                        '<img src="' + safeImg + '" alt="" class="rounded-2 border" style="width: 52px; height: 68px; object-fit: cover;" onerror="this.onerror=null;this.src=\'/images/placeholder-book.svg\';" />' +
                        '<div class="flex-grow-1 overflow-hidden">' +
                        '<a href="' + safeUrl + '" class="fw-bold small text-dark text-decoration-none d-block text-truncate">' + escapeHtml(b.title) + '</a>' +
                        '<div class="text-muted" style="font-size: 0.75rem;">' + escapeHtml(b.author) + '</div>' +
                        '<div class="fw-bold text-danger small">' + escapeHtml(b.salePrice) + '</div>' +
                        '<div class="d-flex gap-2 mt-1">' +
                        '<a href="' + safeUrl + '" class="btn btn-outline-primary btn-sm py-0 px-2" style="font-size: 0.72rem;">Chi tiết</a>' +
                        '<a href="' + safeAff + '" target="_blank" rel="noopener" class="btn btn-accent btn-sm py-0 px-2" style="font-size: 0.72rem;">Mua ngay</a>' +
                        '</div>' +
                        '</div>' +
                        '<button type="button" class="btn btn-sm text-danger border-0 js-remove-saved-book" data-book-id="' + escapeHtml(b.id) + '" title="Xóa">' +
                        '<i class="bi bi-x-lg"></i>' +
                        '</button>' +
                        '</div>'
                    );
                }).join('');
            }
        }
    }

    async function syncSavedWithServer() {
        if (!isStudentLoggedIn()) return;
        const localItems = loadJsonArray(SAVED_KEY);
        const bookIds = localItems.map(b => parseInt(b.id, 10)).filter(n => !isNaN(n) && n > 0);
        try {
            const resp = await fetch('/Account/SyncLocalSavedBooks', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ bookIds })
            });
            if (!resp.ok) return;
            const data = await resp.json();
            if (data.authenticated) {
                serverSavedItems = data.items || [];
                window.BS2K9_STUDENT.savedIds = serverSavedItems.map(i => parseInt(i.id, 10));
                if (bookIds.length > 0) {
                    saveJsonArray(SAVED_KEY, []);
                }
                renderSavedUI();
            }
        } catch {
            // Keep UI functional even if sync fails
        }
    }

    async function toggleServerSavedBook(bookId) {
        try {
            const resp = await fetch('/Account/ToggleSavedBook', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ bookId: parseInt(bookId, 10) })
            });
            if (!resp.ok) return;
            const data = await resp.json();
            if (data.authenticated) {
                serverSavedItems = data.items || [];
                window.BS2K9_STUDENT.savedIds = serverSavedItems.map(i => parseInt(i.id, 10));
                renderSavedUI();
                showToastMessage(
                    data.isSaved
                        ? '<i class="bi bi-bookmark-check-fill me-2"></i>Đã lưu vào Tủ sách của tài khoản!'
                        : '<i class="bi bi-bookmark-dash me-2"></i>Đã bỏ khỏi Tủ sách tài khoản.',
                    data.isSaved ? 'success' : 'secondary'
                );
            }
        } catch {
            // Ignore transient network errors
        }
    }

    function renderCompareColumn(book) {
        if (!book) {
            return (
                '<div class="col-md-6">' +
                '<div class="h-100 p-4 rounded-4 border border-dashed bg-light text-center d-flex flex-column justify-content-center align-items-center">' +
                '<i class="bi bi-plus-circle fs-1 text-muted mb-2"></i>' +
                '<div class="fw-semibold text-muted">Chưa chọn cuốn thứ 2</div>' +
                '<small class="text-muted">Bấm nút <strong>+ So sánh</strong> trên một cuốn sách khác để đặt cạnh nhau.</small>' +
                '</div>' +
                '</div>'
            );
        }

        const safeUrl = escapeHtml(book.url || ('/Books/Details/' + book.id));
        const safeAff = escapeHtml(book.affiliateUrl || '#');
        const safeImg = escapeHtml(book.imageUrl || '/images/placeholder-book.svg');
        const origHtml = book.originalPrice
            ? '<span class="text-muted text-decoration-line-through small ms-2">' + escapeHtml(book.originalPrice) + '</span>'
            : '';

        return (
            '<div class="col-md-6">' +
            '<div class="h-100 p-3 p-lg-4 rounded-4 border bg-white d-flex flex-column shadow-sm">' +
            '<div class="d-flex gap-3 align-items-start mb-3">' +
            '<img src="' + safeImg + '" alt="" class="rounded-3 border flex-shrink-0" style="width: 96px; height: 128px; object-fit: cover;" onerror="this.onerror=null;this.src=\'/images/placeholder-book.svg\';" />' +
            '<div class="flex-grow-1">' +
            '<div class="d-flex flex-wrap gap-1 mb-2">' +
            '<span class="badge bg-primary-subtle text-primary">' + escapeHtml(book.category) + '</span>' +
            '<span class="badge bg-light text-dark border"><i class="bi bi-star-fill text-warning me-1"></i>' + escapeHtml(book.rating || '4.8') + '</span>' +
            '</div>' +
            '<h6 class="fw-bold mb-1"><a href="' + safeUrl + '" class="text-decoration-none text-dark">' + escapeHtml(book.title) + '</a></h6>' +
            '<div class="small text-muted mb-2"><i class="bi bi-person-check me-1"></i>' + escapeHtml(book.author) + '</div>' +
            '<div><span class="fs-5 fw-bold text-danger">' + escapeHtml(book.price) + '</span>' + origHtml + '</div>' +
            '</div>' +
            '</div>' +
            '<div class="mb-2 small"><span class="text-muted fw-semibold">Mục tiêu điểm:</span> <span class="badge bg-warning-subtle text-dark border">' + escapeHtml(book.target) + '</span></div>' +
            '<div class="p-3 rounded-3 bg-light border small text-secondary flex-grow-1 mb-3">' +
            '<div class="fw-bold text-dark mb-1"><i class="bi bi-stars text-warning me-1"></i>Điểm nổi bật:</div>' +
            escapeHtml(book.highlights) +
            '</div>' +
            '<div class="d-flex gap-2 mt-auto">' +
            '<a href="' + safeUrl + '" class="btn btn-outline-primary btn-sm rounded-pill px-3">Chi tiết</a>' +
            '<a href="' + safeAff + '" target="_blank" rel="noopener" class="btn btn-accent btn-sm rounded-pill flex-fill fw-semibold">' +
            '<i class="bi bi-bag-check-fill me-1"></i>Mua trên Shopee' +
            '</a>' +
            '</div>' +
            '</div>' +
            '</div>'
        );
    }

    function renderCompareUI() {
        const items = loadJsonArray(COMPARE_KEY);
        const compareIds = new Set(items.map(b => String(b.id)));

        document.querySelectorAll('.js-compare-book-btn').forEach(btn => {
            const id = String(btn.dataset.bookId || '');
            const isSelected = compareIds.has(id);
            if (isSelected) {
                btn.classList.remove('btn-outline-secondary');
                btn.classList.add('btn-primary', 'text-white');
                btn.innerHTML = '<i class="bi bi-check-lg me-1"></i>Đang so sánh';
                btn.title = 'Bỏ khỏi so sánh';
            } else {
                btn.classList.remove('btn-primary', 'text-white');
                btn.classList.add('btn-outline-secondary');
                btn.textContent = '+ So sánh';
                btn.title = 'Thêm vào so sánh';
            }
        });

        const bar = document.getElementById('compareFloatingBar');
        const previewEl = document.getElementById('compareSelectedPreview');
        const countText = document.getElementById('compareCountText');
        const openBtn = document.getElementById('openCompareModalBtn');

        if (bar && previewEl) {
            if (items.length === 0) {
                bar.classList.add('d-none');
                document.body.classList.remove('has-compare-bar');
            } else {
                bar.classList.remove('d-none');
                document.body.classList.add('has-compare-bar');
                if (countText) countText.textContent = String(items.length);
                if (openBtn) openBtn.disabled = items.length < 1;

                previewEl.innerHTML = items.map(b => (
                    '<div class="compare-chip">' +
                    '<img src="' + escapeHtml(b.imageUrl || '/images/placeholder-book.svg') + '" alt="" class="rounded" style="width: 28px; height: 36px; object-fit: cover;" onerror="this.onerror=null;this.src=\'/images/placeholder-book.svg\';" />' +
                    '<div class="overflow-hidden">' +
                    '<div class="small fw-bold text-truncate" style="max-width: 170px;">' + escapeHtml(b.title) + '</div>' +
                    '<div class="text-danger fw-semibold" style="font-size: 0.72rem;">' + escapeHtml(b.price) + '</div>' +
                    '</div>' +
                    '<button type="button" class="btn btn-sm p-0 text-muted border-0 js-remove-compare-book" data-book-id="' + escapeHtml(b.id) + '" title="Bỏ chọn">' +
                    '<i class="bi bi-x-circle-fill"></i>' +
                    '</button>' +
                    '</div>'
                )).join('') + (items.length === 1
                    ? '<span class="small text-muted fst-italic">Chọn thêm 1 cuốn nữa để so sánh song song...</span>'
                    : '');
            }
        }

        const modalBody = document.getElementById('compareModalBody');
        if (modalBody) {
            if (items.length === 0) {
                modalBody.innerHTML = '<div class="text-center text-muted py-4">Vui lòng chọn tối đa 2 cuốn sách để so sánh song song.</div>';
            } else {
                modalBody.innerHTML = '<div class="row g-4">' +
                    renderCompareColumn(items[0]) +
                    renderCompareColumn(items[1]) +
                    '</div>';
            }
        }
    }

    document.addEventListener('click', function (e) {
        const saveBtn = e.target.closest('.js-save-book-btn');
        if (saveBtn) {
            e.preventDefault();
            const id = String(saveBtn.dataset.bookId || '');
            if (!id) return;

            if (isStudentLoggedIn()) {
                toggleServerSavedBook(id);
                return;
            }

            const items = loadJsonArray(SAVED_KEY);
            const existingIndex = items.findIndex(b => String(b.id) === id);
            if (existingIndex >= 0) {
                items.splice(existingIndex, 1);
            } else {
                items.unshift({
                    id: id,
                    title: saveBtn.dataset.bookTitle || '',
                    author: saveBtn.dataset.bookAuthor || '',
                    salePrice: saveBtn.dataset.bookPrice || '',
                    imageUrl: saveBtn.dataset.bookImage || '/images/placeholder-book.svg',
                    url: saveBtn.dataset.bookUrl || ('/Books/Details/' + id),
                    affiliateUrl: saveBtn.dataset.bookAffiliate || '#'
                });
                const returnUrl = encodeURIComponent(window.location.pathname + window.location.search);
                showToastMessage(
                    '<i class="bi bi-bookmark-heart-fill text-danger me-1"></i>Đã lưu tạm! <a href="/Account/Login?returnUrl=' + returnUrl + '" class="fw-bold text-primary">Đăng nhập nhanh</a> để lưu vào tài khoản.',
                    'info'
                );
            }
            saveJsonArray(SAVED_KEY, items);
            renderSavedUI();
            return;
        }

        const affBtn = e.target.closest('.js-affiliate-buy-btn');
        if (affBtn && !isStudentLoggedIn()) {
            const returnUrl = encodeURIComponent(window.location.pathname + window.location.search);
            showToastMessage(
                '<i class="bi bi-person-heart text-primary me-1"></i>Mẹo 2k9: <a href="/Account/Login?returnUrl=' + returnUrl + '" class="fw-bold text-primary">Đăng nhập tài khoản</a> để lưu sách &amp; theo dõi lộ trình ôn thi nhé!',
                'info'
            );
            return;
        }

        const removeSavedBtn = e.target.closest('.js-remove-saved-book');
        if (removeSavedBtn) {
            const id = String(removeSavedBtn.dataset.bookId || '');
            if (isStudentLoggedIn()) {
                toggleServerSavedBook(id);
                return;
            }
            saveJsonArray(SAVED_KEY, loadJsonArray(SAVED_KEY).filter(b => String(b.id) !== id));
            renderSavedUI();
            return;
        }

        const compareBtn = e.target.closest('.js-compare-book-btn');
        if (compareBtn) {
            e.preventDefault();
            const id = String(compareBtn.dataset.bookId || '');
            if (!id) return;

            const items = loadJsonArray(COMPARE_KEY);
            const idx = items.findIndex(b => String(b.id) === id);
            if (idx >= 0) {
                items.splice(idx, 1);
            } else {
                if (items.length >= 2) {
                    showToastMessage('<i class="bi bi-info-circle-fill me-2"></i>Chỉ so sánh tối đa 2 cuốn cùng lúc. Hãy bỏ bớt 1 cuốn hoặc bấm So sánh ngay!');
                    return;
                }
                items.push({
                    id: id,
                    title: compareBtn.dataset.bookTitle || '',
                    category: compareBtn.dataset.bookCategory || '',
                    author: compareBtn.dataset.bookAuthor || '',
                    target: compareBtn.dataset.bookTarget || '',
                    rating: compareBtn.dataset.bookRating || '4.8',
                    price: compareBtn.dataset.bookPrice || '',
                    originalPrice: compareBtn.dataset.bookOriginalPrice || '',
                    highlights: compareBtn.dataset.bookHighlights || '',
                    imageUrl: compareBtn.dataset.bookImage || '/images/placeholder-book.svg',
                    url: compareBtn.dataset.bookUrl || ('/Books/Details/' + id),
                    affiliateUrl: compareBtn.dataset.bookAffiliate || '#'
                });
            }
            saveJsonArray(COMPARE_KEY, items);
            renderCompareUI();
            return;
        }

        const removeCompareBtn = e.target.closest('.js-remove-compare-book');
        if (removeCompareBtn) {
            const id = String(removeCompareBtn.dataset.bookId || '');
            saveJsonArray(COMPARE_KEY, loadJsonArray(COMPARE_KEY).filter(b => String(b.id) !== id));
            renderCompareUI();
        }
    });

    document.addEventListener('DOMContentLoaded', function () {
        const clearSavedBtn = document.getElementById('clearSavedBooksBtn');
        if (clearSavedBtn) {
            clearSavedBtn.addEventListener('click', function () {
                saveJsonArray(SAVED_KEY, []);
                renderSavedUI();
            });
        }

        const clearCompareBtn = document.getElementById('clearCompareBtn');
        if (clearCompareBtn) {
            clearCompareBtn.addEventListener('click', function () {
                saveJsonArray(COMPARE_KEY, []);
                renderCompareUI();
            });
        }

        renderSavedUI();
        renderCompareUI();
        syncSavedWithServer();
    });
})();
