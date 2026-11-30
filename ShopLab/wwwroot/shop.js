document.addEventListener('DOMContentLoaded', () => {
    const grid = document.getElementById('products-grid');
    const loading = document.getElementById('loading');
    const errorMsg = document.getElementById('error-msg');

    // Фильтры
    const searchInput = document.getElementById('search-input');
    const filterCategory = document.getElementById('filter-category');
    const filterMaxPrice = document.getElementById('filter-max-price');
    const filterTag = document.getElementById('filter-tag');
    const filterInStock = document.getElementById('filter-instock');
    const btnReset = document.getElementById('btn-reset');

    // Модалки
    const productModal = document.getElementById('product-modal');
    const modalBody = document.getElementById('modal-body');
    const closeModal = document.getElementById('close-modal');

    const loginModal = document.getElementById('login-modal');
    const btnLogin = document.getElementById('btn-login');
    const closeLogin = document.getElementById('close-login');
    const btnSubmitLogin = document.getElementById('btn-submit-login');
    const adminPassword = document.getElementById('admin-password');

    const formModal = document.getElementById('form-modal');
    const formTitle = document.getElementById('form-title');
    const btnAddProduct = document.getElementById('btn-add-product');
    const closeForm = document.getElementById('close-form');
    const btnSaveProduct = document.getElementById('btn-save-product');
    const btnLogout = document.getElementById('btn-logout');

    const adminControls = document.getElementById('admin-controls');
    const adminActions = document.getElementById('admin-actions');
    const btnEditModal = document.getElementById('btn-edit-modal');
    const btnDeleteModal = document.getElementById('btn-delete-modal');

    let allProducts = [];
    let isAdmin = false;
    let currentProductId = null;

    if (localStorage.getItem('isAdmin') === 'true') {
        setAdminMode(true);
    }

    async function loadProducts() {
        loading.style.display = 'block';
        errorMsg.style.display = 'none';
        grid.innerHTML = '';

        try {
            const response = await fetch('/api/products');
            if (!response.ok) throw new Error('Ошибка сервера');

            allProducts = await response.json();
            loading.style.display = 'none';

            populateCategories();
            applyFilters();
        } catch (error) {
            loading.style.display = 'none';
            errorMsg.style.display = 'block';
            errorMsg.textContent = 'Не удалось загрузить товары.';
        }
    }

    function populateCategories() {
        const categories = [...new Set(allProducts.map(p => p.category))].filter(Boolean);
        filterCategory.innerHTML = '<option value="">Все категории</option>';
        categories.forEach(cat => {
            const option = document.createElement('option');
            option.value = cat;
            option.textContent = cat;
            filterCategory.appendChild(option);
        });
    }

    function applyFilters() {
        const searchText = searchInput.value.toLowerCase().trim();
        const category = filterCategory.value;
        const maxPrice = parseFloat(filterMaxPrice.value);
        const tag = filterTag.value.toLowerCase().trim();
        const inStockOnly = filterInStock.checked;

        const filtered = allProducts.filter(p => {
            if (searchText && !p.name.toLowerCase().includes(searchText)) return false;
            if (category && p.category !== category) return false;
            if (!isNaN(maxPrice) && p.price > maxPrice) return false;
            if (tag && !p.tags.some(t => t.toLowerCase().includes(tag))) return false;
            if (inStockOnly && p.stock <= 0) return false;
            return true;
        });

        renderGrid(filtered);
    }

    function renderGrid(products) {
        grid.innerHTML = '';
        if (products.length === 0) {
            grid.innerHTML = '<p style="grid-column: 1/-1; text-align:center; color:#64748b;">Товары не найдены</p>';
            return;
        }
        products.forEach(p => {
            const card = document.createElement('div');
            card.className = 'card';
            card.innerHTML = `
                <div class="card-category">${p.category}</div>
                <div class="card-title">${p.name}</div>
                <div class="card-price">${p.price.toLocaleString('ru-RU')} ₽</div>
                <div class="card-stock ${p.stock === 0 ? 'badge-out-of-stock' : ''}">
                    ${p.stock > 0 ? `В наличии: ${p.stock} шт.` : 'Нет в наличии'}
                </div>
            `;
            card.addEventListener('click', () => openProductModal(p));
            grid.appendChild(card);
        });
    }

    function openProductModal(product) {
        currentProductId = product.id;
        modalBody.innerHTML = `
            <h2 style="margin-bottom: 1rem; color: #2563eb;">${product.name}</h2>
            <div class="detail-row"><span>Категория</span><b>${product.category}</b></div>
            <div class="detail-row"><span>Цена</span><b>${product.price.toLocaleString('ru-RU')} ₽</b></div>
            <div class="detail-row"><span>Остаток</span><b>${product.stock} шт.</b></div>
            <div class="detail-row"><span>Цвет</span><b>${product.details?.color || '—'}</b></div>
            <div class="detail-row"><span>Материал</span><b>${product.details?.material || '—'}</b></div>
            <div style="margin-top: 1rem;">
                <span style="color: #64748b; font-size: 0.9rem;">Теги:</span>
                <div class="tag-list">
                    ${product.tags.length > 0
            ? product.tags.map(t => `<span class="tag-item">${t}</span>`).join('')
            : '<span style="font-size:0.9rem; color:#64748b;">Нет тегов</span>'}
                </div>
            </div>
        `;
        adminActions.style.display = isAdmin ? 'block' : 'none';
        productModal.classList.add('active');
    }

    // --- Админка ---
    btnLogin.addEventListener('click', () => loginModal.classList.add('active'));
    closeLogin.addEventListener('click', () => loginModal.classList.remove('active'));

    btnSubmitLogin.addEventListener('click', () => {
        if (adminPassword.value === '123') {
            setAdminMode(true);
            localStorage.setItem('isAdmin', 'true');
            loginModal.classList.remove('active');
            adminPassword.value = '';
        } else {
            alert('Неверный пароль!');
        }
    });

    btnLogout.addEventListener('click', () => {
        setAdminMode(false);
        localStorage.removeItem('isAdmin');
    });

    function setAdminMode(status) {
        isAdmin = status;
        if (isAdmin) {
            btnLogin.style.display = 'none';
            adminControls.style.display = 'flex';
        } else {
            btnLogin.style.display = 'block';
            adminControls.style.display = 'none';
            if (formModal.classList.contains('active')) formModal.classList.remove('active');
            if (productModal.classList.contains('active')) productModal.classList.remove('active');
        }
    }

    // --- Форма ---
    function openForm(product = null) {
        if (product) {
            formTitle.textContent = 'Редактирование товара';
            document.getElementById('form-name').value = product.name;
            document.getElementById('form-category').value = product.category;
            document.getElementById('form-price').value = product.price;
            document.getElementById('form-stock').value = product.stock;
            document.getElementById('form-color').value = product.details?.color || '';
            document.getElementById('form-material').value = product.details?.material || '';
            document.getElementById('form-tags').value = product.tags.join(', ');
            currentProductId = product.id;
        } else {
            formTitle.textContent = 'Добавление товара';
            document.getElementById('form-name').value = '';
            document.getElementById('form-category').value = '';
            document.getElementById('form-price').value = '';
            document.getElementById('form-stock').value = '';
            document.getElementById('form-color').value = '';
            document.getElementById('form-material').value = '';
            document.getElementById('form-tags').value = '';
            currentProductId = null;
        }
        productModal.classList.remove('active');
        formModal.classList.add('active');
    }

    btnAddProduct.addEventListener('click', () => openForm());
    btnEditModal.addEventListener('click', () => {
        const product = allProducts.find(p => p.id === currentProductId);
        if (product) openForm(product);
    });

    closeForm.addEventListener('click', () => formModal.classList.remove('active'));

    btnSaveProduct.addEventListener('click', async () => {
        const payload = {
            name: document.getElementById('form-name').value.trim(),
            category: document.getElementById('form-category').value.trim(),
            price: parseFloat(document.getElementById('form-price').value) || 0,
            stock: parseInt(document.getElementById('form-stock').value) || 0,
            details: {
                color: document.getElementById('form-color').value.trim(),
                material: document.getElementById('form-material').value.trim()
            },
            tags: document.getElementById('form-tags').value.split(',').map(t => t.trim()).filter(Boolean)
        };

        if (!payload.name || !payload.category) {
            alert('Название и категория обязательны!');
            return;
        }

        try {
            let url = '/api/products';
            let method = 'POST';

            if (currentProductId) {
                url += '/' + currentProductId;
                method = 'PUT';
            }

            const response = await fetch(url, {
                method: method,
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });

            if (!response.ok) throw new Error('Ошибка сохранения');

            formModal.classList.remove('active');
            loadProducts();
        } catch (error) {
            alert('Не удалось сохранить товар');
        }
    });

    btnDeleteModal.addEventListener('click', async () => {
        if (!confirm('Вы уверены, что хотите удалить этот товар?')) return;
        try {
            const response = await fetch('/api/products/' + currentProductId, { method: 'DELETE' });
            if (!response.ok) throw new Error('Ошибка удаления');
            productModal.classList.remove('active');
            loadProducts();
        } catch (error) {
            alert('Не удалось удалить товар');
        }
    });

    // Фильтры
    searchInput.addEventListener('input', applyFilters);
    filterCategory.addEventListener('change', applyFilters);
    filterMaxPrice.addEventListener('input', applyFilters);
    filterTag.addEventListener('input', applyFilters);
    filterInStock.addEventListener('change', applyFilters);

    btnReset.addEventListener('click', () => {
        searchInput.value = '';
        filterCategory.value = '';
        filterMaxPrice.value = '';
        filterTag.value = '';
        filterInStock.checked = false;
        applyFilters();
    });

    document.querySelectorAll('.modal').forEach(modal => {
        modal.addEventListener('click', (e) => {
            if (e.target === modal) modal.classList.remove('active');
        });
    });
    closeModal.addEventListener('click', () => productModal.classList.remove('active'));

    loadProducts();
});