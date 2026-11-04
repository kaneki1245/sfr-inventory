async function fetchData(url) {
    const res = await fetch(url);
    return await res.json();
}

async function postData(url, data) {
    const res = await fetch(url, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
    return await res.json();
}

function showSection(id) {
    document.querySelectorAll('.content-section').forEach(s => s.classList.remove('active'));
    document.getElementById(id).classList.add('active');
    
    document.querySelectorAll('.nav-links li').forEach(l => l.classList.remove('active'));
    event.currentTarget.classList.add('active');
    
    const titles = { 'dashboard-sec': 'Dashboard', 'products-sec': 'Məhsullar', 'categories-sec': 'Kateqoriyalar' };
    document.getElementById('page-title').innerText = titles[id];
    
    if (id === 'dashboard-sec') loadDashboard();
    if (id === 'products-sec') loadProducts();
    if (id === 'categories-sec') loadCategories();
}

async function loadDashboard() {
    const products = await fetchData('/api/inventory/products');
    const categories = await fetchData('/api/inventory/categories');
    
    document.getElementById('total-products').innerText = products.length;
    document.getElementById('total-categories').innerText = categories.length;
    
    const totalStock = products.reduce((sum, p) => sum + p.stockQuantity, 0);
    document.getElementById('total-stock').innerText = totalStock;
}

async function loadProducts() {
    const products = await fetchData('/api/inventory/products');
    const tbody = document.getElementById('products-table-body');
    tbody.innerHTML = products.map(p => `
        <tr>
            <td><code>${p.sku}</code></td>
            <td>${p.name}</td>
            <td><span class="badge">${p.categoryName}</span></td>
            <td>${p.price} AZN</td>
            <td><b>${p.stockQuantity}</b></td>
            <td>
                <button class="btn-sm" onclick="adjustStock(${p.id}, 1)"><i class="fa-solid fa-plus"></i></button>
                <button class="btn-sm" onclick="adjustStock(${p.id}, -1)"><i class="fa-solid fa-minus"></i></button>
            </td>
        </tr>
    `).join('');
    
    // Load categories for modal
    const categories = await fetchData('/api/inventory/categories');
    document.getElementById('p-category').innerHTML = categories.map(c => `<option value="${c.id}">${c.name}</option>`).join('');
}

async function loadCategories() {
    const categories = await fetchData('/api/inventory/categories');
    const tbody = document.getElementById('categories-table-body');
    tbody.innerHTML = categories.map(c => `
        <tr>
            <td>${c.id}</td>
            <td>${c.name}</td>
            <td>${c.description || '-'}</td>
        </tr>
    `).join('');
}

function showModal(id) { document.getElementById(id).classList.add('active'); }
function closeModal(id) { document.getElementById(id).classList.remove('active'); }

async function saveProduct() {
    const data = {
        name: document.getElementById('p-name').value,
        sku: document.getElementById('p-sku').value,
        categoryId: parseInt(document.getElementById('p-category').value),
        price: parseFloat(document.getElementById('p-price').value),
        stockQuantity: parseInt(document.getElementById('p-stock').value)
    };
    
    await postData('/api/inventory/products', data);
    closeModal('product-modal');
    loadProducts();
}

async function adjustStock(id, delta) {
    await fetch(`/api/inventory/products/${id}/stock`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: delta
    });
    loadProducts();
}

// Initial load
loadDashboard();
