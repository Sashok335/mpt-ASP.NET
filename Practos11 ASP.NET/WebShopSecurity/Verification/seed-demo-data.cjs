// Run locally on Windows while the Development API is running: node seed-demo-data.cjs
// Existing records are preserved. Re-running reuses the demo records by their natural keys.
const fs = require('node:fs');
const path = require('node:path');
const { randomBytes } = require('node:crypto');
const assert = require('node:assert/strict');
const base = process.env.WEBSHOP_API_URL || 'http://localhost:5386';
const root = process.env.WEBSHOP_LOCAL_ROOT || path.join(process.env.LOCALAPPDATA, 'WebShopSecurity');
const accounts = JSON.parse(fs.readFileSync(path.join(root, 'development-accounts.json'), 'utf8'));
const extraPath = path.join(root, 'development-extra-accounts.json');
const extraAccounts = fs.existsSync(extraPath) ? JSON.parse(fs.readFileSync(extraPath, 'utf8')) : [];
let token;
const routes = ['roles', 'users', 'categories', 'products', 'carts', 'cartitems', 'orders', 'orderitems', 'reservations'];
const data = {};
const created = Object.fromEntries(routes.map(route => [route, 0]));
async function call(route, { method = 'GET', body, accessToken = token } = {}) {
  const response = await fetch(`${base}${route}`, {
    method, signal: AbortSignal.timeout(20000),
    headers: { 'Content-Type': 'application/json', ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}) },
    body: body === undefined ? undefined : JSON.stringify(body)
  });
  const text = await response.text();
  let value; try { value = text ? JSON.parse(text) : null; } catch { value = text; }
  return { status: response.status, data: value, headers: response.headers };
}
async function expect(route, options, status) {
  const response = await call(route, options);
  if (response.status !== status) throw new Error(`${options?.method || 'GET'} ${route}: expected ${status}, received ${response.status}: ${JSON.stringify(response.data)}`);
  return response.data;
}
async function all(route) {
  return expect(`/api/${route}?page=1&pageSize=10000`, {}, 200);
}
async function add(route, body, operation = route) {
  const record = await expect(`/api/${operation}`, { method: 'POST', body }, 201);
  data[route].push(record); created[route]++;
  return record;
}
const catalog = [
  ['Компьютерная техника', [
    ['Ноутбук 15,6 дюйма', 69990, 8], ['Монитор 24 дюйма', 18990, 15],
    ['Клавиатура механическая', 2490, 40], ['Мышь беспроводная', 1290, 60]]],
  ['Смартфоны и аксессуары', [
    ['Смартфон 128 ГБ', 29990, 12], ['Зарядное устройство USB-C', 1490, 35],
    ['Кабель USB-C, 1 метр', 490, 80], ['Чехол для смартфона', 790, 50]]],
  ['Канцелярия', [
    ['Тетрадь A5, 96 листов', 129, 120], ['Ручка гелевая синяя', 59, 200],
    ['Набор текстовыделителей', 349, 70], ['Ежедневник в твёрдой обложке', 690, 30]]],
  ['Книги', [
    ['C# для начинающих', 1490, 18], ['ASP.NET Core на практике', 2190, 14],
    ['Основы баз данных', 1790, 22], ['React для начинающих', 1690, 0]]],
  ['Дом и офис', [
    ['Лампа настольная', 2490, 25], ['Органайзер для рабочего стола', 590, 40],
    ['Кружка керамическая', 790, 45], ['Подставка для ноутбука', 1790, 16]]],
  ['Аудио', [
    ['Наушники беспроводные', 3990, 18], ['Колонка портативная', 4990, 12],
    ['Микрофон настольный', 2990, 15], ['Аудиокабель 3,5 мм', 390, 55]]]
];
(async () => {
  const admin = accounts.find(account => account.Role === 'Admin');
  assert(admin, 'Development admin account is missing.');
  const auth = await expect('/api/auth/login', { method: 'POST', body: { login: admin.Login, password: admin.Password }, accessToken: null }, 200);
  token = auth.accessToken;
  assert.equal(auth.user.role.roleName, 'Admin');
  for (const route of routes) data[route] = await all(route);
  const before = Object.fromEntries(routes.map(route => [route, data[route].length]));
  const userRole = data.roles.find(role => role.roleName === 'User');
  assert(userRole, 'User role is missing.');
  const products = [];
  for (const [categoryName, entries] of catalog) {
    const category = data.categories.find(row => row.categoryName === categoryName)
      || await add('categories', { categoryName });
    for (const [productName, price, stockQuantity] of entries) {
      products.push(data.products.find(row => row.productName === productName && row.categoryId === category.id)
        || await add('products', { productName, price, stockQuantity, categoryId: category.id }));
    }
  }
  const logins = ['demo.anna.pr11', 'demo.ivan.pr11', 'demo.maria.pr11', 'demo.pavel.pr11', 'demo.olga.pr11', 'demo.denis.pr11'];
  const statuses = ['New', 'Paid', 'Completed', 'New', 'Paid', 'Completed'];
  const demoUsers = [];
  for (const [index, login] of logins.entries()) {
    let user = data.users.find(row => row.login === login);
    if (!user) {
      const password = `Demo!${randomBytes(12).toString('hex')}`;
      user = await add('users', { login, password, roleId: userRole.id, isActive: true });
      extraAccounts.push({ Login: login, Password: password, Role: 'User' });
      fs.writeFileSync(extraPath, JSON.stringify(extraAccounts, null, 2));
    }
    demoUsers.push(user);
    const cart = data.carts.find(row => row.userId === user.id) || await add('carts', { userId: user.id });
    const chosen = [products[index * 4], products[index * 4 + 1]];
    for (const [itemIndex, product] of chosen.entries()) {
      if (!data.cartitems.some(row => row.cartId === cart.id && row.productId === product.id))
        await add('cartitems', { cartId: cart.id, productId: product.id, quantity: itemIndex + 1 });
    }
    const totalAmount = chosen[0].price + chosen[1].price * 2;
    const order = data.orders.find(row => row.userId === user.id && row.status === statuses[index] && row.totalAmount === totalAmount)
      || await add('orders', { userId: user.id, status: statuses[index], totalAmount });
    for (const [itemIndex, product] of chosen.entries()) {
      if (!data.orderitems.some(row => row.orderId === order.id && row.productId === product.id))
        await add('orderitems', { orderId: order.id, productId: product.id, quantity: itemIndex + 1, unitPrice: product.price });
    }
    const product = chosen[0];
    let reservation = data.reservations.find(row => row.userId === user.id && row.productId === product.id);
    if (!reservation) reservation = await add('reservations', { userId: user.id, productId: product.id, quantity: index % 2 + 1 }, 'reservations/reserve');
    if (index >= 4 && !reservation.cancelledAt) {
      await expect(`/api/reservations/${reservation.id}/cancel`, { method: 'POST' }, 204);
    }
  }
  for (const route of routes) data[route] = await all(route);
  const after = Object.fromEntries(routes.map(route => [route, data[route].length]));
  const demoIds = new Set(demoUsers.map(user => user.id));
  const demoReservations = data.reservations.filter(row => demoIds.has(row.userId));
  // Verify the access distinction using existing local demo credentials, without exposing tokens.
  const userAccount = accounts.find(account => account.Role === 'User');
  const userAuth = await expect('/api/auth/login', { method: 'POST', accessToken: null, body: { login: userAccount.Login, password: userAccount.Password } }, 200);
  const checks = [];
  for (const [route, accessToken, expected] of [
    ['/api/users', null, 401], ['/api/users', userAuth.accessToken, 403],
    ['/api/profiles/me', userAuth.accessToken, 200], ['/api/users', token, 200]
  ]) {
    const result = await call(route, { accessToken });
    assert.equal(result.status, expected);
    checks.push({ route, role: accessToken === null ? 'anonymous' : accessToken === token ? 'Admin' : 'User', status: result.status });
  }
  const swagger = await expect('/swagger/v1/swagger.json', { accessToken: null }, 200);
  const scheme = swagger.components.securitySchemes.Bearer;
  assert.equal(scheme.type, 'http'); assert.equal(scheme.scheme, 'bearer');
  assert(!swagger.paths['/api/auth/login'].post.security?.length);
  assert(!swagger.paths['/api/products'].get.security?.length);
  assert(swagger.paths['/api/users'].get.security?.length);
  const sampleOrders = data.orders.filter(row => demoIds.has(row.userId));
  for (const order of sampleOrders) {
    const items = data.orderitems.filter(row => row.orderId === order.id);
    const sum = items.reduce((total, item) => total + Math.round(item.unitPrice * 100) * item.quantity, 0);
    assert.equal(Math.round(order.totalAmount * 100), sum, `Order ${order.id} total`);
  }
  assert(data.products.some(row => row.productName === 'React для начинающих' && row.stockQuantity === 0));
  const result = {
    success: true, before, created, after, checks,
    demoUsers: demoUsers.map(user => ({ id: user.id, login: user.login })),
    reservations: demoReservations.map(row => ({ id: row.id, userId: row.userId, productId: row.productId, quantity: row.quantity, active: !row.cancelledAt })),
    activeDemoReservations: demoReservations.filter(row => !row.cancelledAt).length,
    cancelledDemoReservations: demoReservations.filter(row => row.cancelledAt).length,
    swagger: { scheme: 'http bearer', anonymousLogin: true, anonymousCatalog: true, protectedUsers: true },
    createdAt: new Date().toISOString()
  };
  fs.writeFileSync(path.join(__dirname, 'seed-results.json'), JSON.stringify(result, null, 2));
  console.log(JSON.stringify(result, null, 2));
})().catch(error => { console.error(error.message); process.exitCode = 1; });
