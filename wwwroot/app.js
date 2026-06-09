const authInfo = document.getElementById('auth-info');
const tokenInfo = document.getElementById('token-info');
const responseLog = document.getElementById('responseLog');

let token = null;
let lastResponse = '';

const showMessage = (message) => {
  responseLog.textContent = message;
};

const authHeaders = () => {
  const headers = { 'Content-Type': 'application/json' };
  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }
  return headers;
};

const handleRequest = async (url, options) => {
  try {
    const response = await fetch(url, options);
    const text = await response.text();
    let body;
    try {
      body = JSON.parse(text);
    } catch {
      body = text;
    }
    showMessage(`${response.status} ${response.statusText}\n${JSON.stringify(body, null, 2)}`);
    return { ok: response.ok, body };
  } catch (err) {
    showMessage(`Request failed: ${err.message}`);
    return { ok: false, body: null };
  }
};

const register = async () => {
  const email = document.getElementById('email').value.trim();
  const password = document.getElementById('password').value.trim();

  if (!email || !password) {
    authInfo.textContent = 'Email and password are required for registration.';
    return;
  }

  const result = await handleRequest('/api/auth/register', {
    method: 'POST',
    headers: authHeaders(),
    body: JSON.stringify({ email, password })
  });

  authInfo.textContent = result.ok ? 'Registration succeeded.' : 'Registration failed.';
};

const login = async () => {
  const email = document.getElementById('email').value.trim();
  const password = document.getElementById('password').value.trim();

  if (!email || !password) {
    authInfo.textContent = 'Email and password are required for login.';
    return;
  }

  const result = await handleRequest('/api/auth/login', {
    method: 'POST',
    headers: authHeaders(),
    body: JSON.stringify({ email, password })
  });

  if (result.ok && result.body?.token) {
    token = result.body.token;
    tokenInfo.textContent = `Authenticated as ${email}`;
    authInfo.textContent = 'Login succeeded.';
    localStorage.setItem('logitrackToken', token);
    await refreshAll();
  } else {
    authInfo.textContent = 'Login failed.';
  }
};

const loadToken = () => {
  const saved = localStorage.getItem('logitrackToken');
  if (saved) {
    token = saved;
    tokenInfo.textContent = 'Restored existing session.';
  }
};

const refreshInventory = async () => {
  const result = await handleRequest('/api/inventory', { method: 'GET', headers: authHeaders() });
  if (result.ok && Array.isArray(result.body)) {
    const inventoryBody = document.getElementById('inventoryList');
    inventoryBody.innerHTML = result.body.map(item => `
      <tr>
        <td>${item.name}</td>
        <td>${item.quantity}</td>
        <td>${item.location}</td>
        <td>Id ${item.itemId}</td>
      </tr>
    `).join('');
  }
};

const refreshOrders = async () => {
  const result = await handleRequest('/api/order', { method: 'GET', headers: authHeaders() });
  if (result.ok && Array.isArray(result.body)) {
    const ordersBody = document.getElementById('ordersList');
    ordersBody.innerHTML = result.body.map(order => `
      <tr>
        <td>${order.orderId}</td>
        <td>${order.customerName}</td>
        <td>${new Date(order.datePlaced).toLocaleString()}</td>
        <td>${order.items?.map(i => `${i.name} (${i.quantity})`).join(', ') || 'None'}</td>
        <td>Delete ID ${order.orderId}</td>
      </tr>
    `).join('');
  }
};

const addItem = async () => {
  const name = document.getElementById('newItemName').value;
  const quantity = Number(document.getElementById('newItemQuantity').value);
  const location = document.getElementById('newItemLocation').value;

  await handleRequest('/api/inventory', {
    method: 'POST',
    headers: authHeaders(),
    body: JSON.stringify({ name, quantity, location })
  });
  await refreshInventory();
};

const addOrder = async () => {
  const customerName = document.getElementById('newOrderCustomer').value;
  await handleRequest('/api/order', {
    method: 'POST',
    headers: authHeaders(),
    body: JSON.stringify({ customerName, items: [] })
  });
  await refreshOrders();
};

const addOrderItem = async () => {
  const orderId = Number(document.getElementById('orderItemOrderId').value);
  const itemId = Number(document.getElementById('orderItemItemId').value);
  await handleRequest(`/api/order/${orderId}/items/${itemId}`, {
    method: 'POST',
    headers: authHeaders()
  });
  await refreshOrders();
};

const refreshAll = async () => {
  await refreshInventory();
  await refreshOrders();
};

window.addEventListener('DOMContentLoaded', () => {
  document.getElementById('registerBtn').addEventListener('click', register);
  document.getElementById('loginBtn').addEventListener('click', login);
  document.getElementById('refreshInventoryBtn').addEventListener('click', refreshInventory);
  document.getElementById('refreshOrdersBtn').addEventListener('click', refreshOrders);
  document.getElementById('addItemBtn').addEventListener('click', addItem);
  document.getElementById('addOrderBtn').addEventListener('click', addOrder);
  document.getElementById('addOrderItemBtn').addEventListener('click', addOrderItem);
  loadToken();
  if (token) {
    refreshAll();
  }
});
