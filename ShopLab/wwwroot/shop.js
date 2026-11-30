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

    // Корзина
    const cartBtn = document.getElementById('cart-btn');
    const cartModal = document.getElementById('cart-modal');
    const closeCart = document.getElementById('close-cart');
    const cartItemsContainer = document.getElementById('cart-items-container');
    const cartSummary = document.getElementById('cart-summary');
    const cartTotalPrice = document.getElementById('cart-total-price');
    const btnCheckout = document.getElementById('btn-checkout');
    const cartCountEl = document.getElementById('cart-count');

    // Админка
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
    let cart = JSON.parse(localStorage.getItem('cart') || '[]');

    updateCartUI();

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
            const isOutOfStock = p.stock <= 0;

            card.innerHTML = `
                <div class="card-category">${p.category}</div>
                <div class="card-title">${p.name}</div>
                <div class="card-price">${p.price.toLocaleString('ru-RU')} ₽</div>
                <div class="card-stock ${isOutOfStock ? 'badge-out-of-stock' : ''}">
                    ${!isOutOfStock ? `В наличии: ${p.stock} шт.` : 'Нет в наличии'}
                </div>
                <button class="btn-buy" ${isOutOfStock ? 'disabled' : ''} data-id="${p.id}">
                    ${isOutOfStock ? 'Нет в наличии' : 'В корзину'}
                </button>
            `;

            card.addEventListener('click', (e) => {
                if (e.target.tagName !== 'BUTTON') openProductModal(p);
            });

            const buyBtn = card.querySelector('.btn-buy');
            if (!isOutOfStock) {
                buyBtn.addEventListener('click', (e) => {
                    e.stopPropagation();
                    addToCart(p.id);
                });
            }
            grid.appendChild(card);
        });
    }

    // --- Корзина ---
    function addToCart(productId) {
        const existingItem = cart.find(item => item.id === productId);
        if (existingItem) {
            existingItem.quantity += 1;
        } else {
            cart.push({ id: productId, quantity: 1 });
        }
        saveCart();
    }

    function removeFromCart(productId) {
        cart = cart.filter(item => item.id !== productId);
        saveCart();
        renderCartModal();
    }

    function saveCart() {
        localStorage.setItem('cart', JSON.stringify(cart));
        updateCartUI();
        if (cartModal.classList.contains('active')) renderCartModal();
    }

    function updateCartUI() {
        const totalCount = cart.reduce((sum, item) => sum + item.quantity, 0);
        cartCountEl.textContent = totalCount;
    }

    function renderCartModal() {
        cartItemsContainer.innerHTML = '';
        if (cart.length === 0) {
            cartItemsContainer.innerHTML = '<p style="text-align: center; color: #64748b; padding: 2rem 0;">Корзина пуста</p>';
            cartSummary.style.display = 'none';
            return;
        }

        let totalPrice = 0;
        let validItemsCount = 0;

        cart.forEach(cartItem => {
            const product = allProducts.find(p => p.id === cartItem.id);
            if (!product) return;

            totalPrice += product.price * cartItem.quantity;
            validItemsCount += cartItem.quantity;

            const itemEl = document.createElement('div');
            itemEl.className = 'cart-item';
            itemEl.innerHTML = `
                <div>
                    <strong>${product.name}</strong>
                    <div style="font-size: 0.9rem; color: #64748b;">${cartItem.quantity} шт. × ${product.price.toLocaleString('ru-RU')} ₽</div>
                </div>
                <button class="btn-remove-cart" data-id="${product.id}">Удалить</button>
            `;
            itemEl.querySelector('.btn-remove-cart').addEventListener('click', () => removeFromCart(product.id));
            cartItemsContainer.appendChild(itemEl);
        });

        if (validItemsCount > 0) {
            cartTotalPrice.textContent = totalPrice.toLocaleString('ru-RU') + ' ₽';
            cartSummary.style.display = 'block';
        } else {
            cartSummary.style.display = 'none';
        }
    }

    cartBtn.addEventListener('click', () => {
        renderCartModal();
        cartModal.classList.add('active');
    });
    closeCart.addEventListener('click', () => cartModal.classList.remove('active'));

    btnCheckout.addEventListener('click', async () => {
        if (cart.length === 0) return;

        btnCheckout.textContent = 'Оформление...';
        btnCheckout.disabled = true;

        try {
            for (const item of cart) {
                const product = allProducts.find(p => p.id === item.id);
                if (!product) continue;

                if (product.stock < item.quantity) {
                    alert(`Товара "${product.name}" не хватает на складе! Доступно: ${product.stock} шт.`);
                    throw new Error('Недостаточно товара');
                }

                const newStock = product.stock - item.quantity;
                const payload = {
                    name: product.name,
                    category: product.category,
                    price: product.price,
                    stock: newStock,
                    details: product.details,
                    tags: product.tags
                };

                const response = await fetch('/api/products/' + product.id, {
                    method: 'PUT',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                });

                if (!response.ok) throw new Error('Ошибка сервера при оформлении');
                product.stock = newStock;
            }

            cart = [];
            saveCart();
            cartModal.classList.remove('active');
            applyFilters();
            alert('Заказ успешно оформлен!');

        } catch (error) {
            console.error(error);
        } finally {
            btnCheckout.textContent = 'Оформить заказ';
            btnCheckout.disabled = false;
        }
    });

    function openProductModal(product) {
        currentProductId = product.id;
        const isOutOfStock = product.stock <= 0;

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
            <button class="btn-buy" ${isOutOfStock ? 'disabled' : ''} id="modal-buy-btn">
                ${isOutOfStock ? 'Нет в наличии' : 'Добавить в корзину'}
            </button>
        `;

        const modalBuyBtn = document.getElementById('modal-buy-btn');
        if (!isOutOfStock) {
            modalBuyBtn.addEventListener('click', () => {
                addToCart(product.id);
                productModal.classList.remove('active');
            });
        }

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
