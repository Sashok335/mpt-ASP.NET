import React, { useEffect, useRef, useState } from 'react';
import { createRoot } from 'react-dom/client';
import './styles.css';

const API = import.meta.env.VITE_API_URL || 'http://localhost:5386';
const ALLOWED_ORIGIN = import.meta.env.VITE_ALLOWED_ORIGIN || 'http://localhost:5173';
const KEY = 'webshop.security.session';
const hints = { 200: 'Запрос выполнен', 201: 'Запись создана', 204: 'Изменения сохранены', 400: 'Проверьте данные', 401: 'Войдите в аккаунт или повторите вход', 403: 'Доступ запрещён', 404: 'Запись не найдена', 409: 'Конфликт данных', 429: 'Слишком много попыток входа' };
function savedSession() { try { const s = JSON.parse(sessionStorage.getItem(KEY)); return s && Date.parse(s.expiresAt) > Date.now() ? s : null; } catch { return null; } }

function RequestRow({ number, method, path, title, description, access, children, actions }) {
  return <article className="request-row">
    <div className="request-heading"><span className="request-number">{number}</span><div className="request-info">
      <div className="endpoint"><span className={`method method-${method.split(' ')[0].toLowerCase()}`}>{method}</span><code>{path}</code><span className="access-label">{access}</span></div>
      <h3>{title}</h3><p>{description}</p>
    </div></div>
    {children && <div className="request-fields">{children}</div>}
    <div className="request-actions">{actions}</div>
  </article>;
}

function App() {
  const [session, setSession] = useState(savedSession);
  const [mode, setMode] = useState('login');
  const [login, setLogin] = useState('');
  const [password, setPassword] = useState('');
  const [profileId, setProfileId] = useState('');
  const [newLogin, setNewLogin] = useState('');
  const [productId, setProductId] = useState('');
  const [quantity, setQuantity] = useState(1);
  const [reservationId, setReservationId] = useState('');
  const [products, setProducts] = useState([]);
  const [result, setResult] = useState(null);
  const [history, setHistory] = useState([]);
  const [busy, setBusy] = useState(false);
  const [showToken, setShowToken] = useState(false);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const resultRef = useRef(null);
  const deniedOrigin = location.origin !== ALLOWED_ORIGIN;
  useEffect(() => {
    if (session) { sessionStorage.setItem(KEY, JSON.stringify(session)); setNewLogin(session.user.login); }
    else sessionStorage.removeItem(KEY);
  }, [session]);
  useEffect(() => {
    if (!session) return;
    const timeout = setTimeout(() => setSession(null), Math.max(0, Date.parse(session.expiresAt) - Date.now()));
    return () => clearTimeout(timeout);
  }, [session]);

  useEffect(() => {
    if (!busy && result) resultRef.current?.scrollIntoView({ behavior: window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth', block: 'start' });
  }, [busy, result]);

  function record(entry) {
    const item = { ...entry, time: new Date().toLocaleTimeString('ru-RU'), key: crypto.randomUUID() };
    setResult(item); setHistory(previous => [item, ...previous].slice(0, 8));
  }
  async function request(path, { method = 'GET', body, token = session?.accessToken } = {}) {
    const headers = { 'Content-Type': 'application/json' };
    if (token) headers.Authorization = `Bearer ${token}`;
    try {
      const response = await fetch(`${API}${path}`, { method, headers, body: body === undefined ? undefined : JSON.stringify(body) });
      const text = await response.text();
      let data; try { data = text ? JSON.parse(text) : null; } catch { data = text; }
      const safeData = data?.accessToken ? { ...data, accessToken: 'Токен входа получен' } : data;
      const successTitle = path.startsWith('/api/auth/') ? (path.endsWith('/register') ? 'Аккаунт создан' : 'Вход выполнен')
        : method === 'POST' && path.endsWith('/reserve') ? `Резерв №${data?.id} создан`
        : method === 'POST' && path.endsWith('/cancel') ? 'Резерв отменён'
        : method === 'PATCH' && path.startsWith('/api/profiles/') ? 'Логин сохранён'
        : path.startsWith('/api/products?') ? 'Каталог загружен' : null;
      record({ method, path, status: response.status, title: (response.ok && successTitle) || hints[response.status] || response.statusText, data: safeData,
        retryAfter: response.headers.get('retry-after'), total: response.headers.get('x-total-count'), authenticated: Boolean(token) });
      return { ok: response.ok, status: response.status, data };
    } catch (error) {
      record({ method, path, status: 'CORS / сеть', title: deniedOrigin ? 'Этот адрес не имеет доступа к API' : 'Не удалось связаться с API', data: {
        message: 'Ответ недоступен. Причиной может быть настройка CORS, остановленный API или ошибка сети.',
        origin: location.origin, allowedOrigin: ALLOWED_ORIGIN, api: API,
        nextStep: deniedOrigin ? 'Откройте клиент на http://localhost:5173 и повторите запрос.' : 'Проверьте, запущен ли API на http://localhost:5386.',
        browserError: error.message }, authenticated: Boolean(token) });
      return { ok: false, status: 'network' };
    }
  }
  async function run(action) { if (busy) return; setBusy(true); setResult(null); try { await action(); } finally { setBusy(false); } }
  async function authenticate(event) {
    event.preventDefault();
    await run(async () => {
      const response = await request(`/api/auth/${mode}`, { method: 'POST', body: { login, password }, token: null });
      if (response.ok) { setSession(response.data); setPassword(''); }
    });
  }
  async function loadProducts() {
    const response = await request(`/api/products?page=${page}&pageSize=${pageSize}`, { token: null });
    if (response.ok) { setProducts(response.data); if (!productId && response.data[0]) setProductId(String(response.data[0].id)); }
  }
  async function reserve() {
    const response = await request('/api/reservations/reserve', { method: 'POST', body: { userId: session.user.id, productId: Number(productId), quantity: Number(quantity) } });
    if (response.ok) { setReservationId(String(response.data.id)); setProducts(previous => previous.map(product => product.id === Number(productId) ? { ...product, stockQuantity: product.stockQuantity - Number(quantity) } : product)); }
  }
  async function limitDemo() {
    const statuses = [];
    for (let i = 0; i < 6; i++) {
      const response = await request('/api/auth/login', { method: 'POST', body: { login: login || session?.user.login || 'unknown.demo', password: 'DefinitelyWrongPassword!' }, token: null });
      statuses.push(response.status);
      if (response.status === 'network') break;
    }
    setResult(previous => ({ ...previous, statuses }));
  }
  const button = (text, action, disabled = false, secondary = true, testId) => <button data-testid={testId} className={secondary ? 'secondary' : ''} disabled={busy || disabled} onClick={() => run(action)}>{text}</button>;

  async function saveProfile() {
    const response = await request(`/api/profiles/${profileId || session?.user.id}`, { method: 'PATCH', body: { login: newLogin } });
    if (response.ok && Number(profileId || session?.user.id) === session?.user.id) {
      setSession(previous => ({ ...previous, user: { ...previous.user, login: newLogin } }));
    }
  }
  const targetProfileId = profileId || session?.user.id;
  const roleName = session?.user.role?.roleName;
  const responseOk = typeof result?.status === 'number' && result.status < 300;
  const errorDetail = !responseOk && (result?.data?.detail || result?.data?.nextStep
    || (result?.data?.errors && Object.values(result.data.errors).flat().join(' ')));

  async function cancelReservation() {
    await request(`/api/reservations/${reservationId}/cancel`, { method: 'POST' });
  }
  const isId = value => Number.isInteger(Number(value)) && Number(value) > 0;

  return <div className="shell">
    <header className="site-header"><a className="brand" href="/">WebShop</a><nav aria-label="Разделы"><a href="#requests">Запросы</a><a href="#response">Итог</a></nav><a className="swagger-link" href={`${API}/swagger`} target="_blank" rel="noreferrer">Swagger ↗</a></header>
    <main>
      <div className="intro"><h1>Проверка API</h1><p>Войдите в аккаунт и выполните нужный запрос. Итог появится под списком.</p></div>
      {deniedOrigin && <div className="notice" role="alert"><strong>Этот адрес не разрешён настройкой CORS</strong><p>Запросы к API будут заблокированы браузером. Для обычной работы <a href={ALLOWED_ORIGIN}>откройте клиент на порту 5173</a>.</p></div>}
      <section id="access" className="panel account-panel" aria-label="Учётная запись">
        <h2>Учётная запись</h2>
        {session ? <><div className="session-line"><div><strong data-testid="session-login">{session.user.login}</strong><span>ID {session.user.id} · <b data-testid="session-role">{roleName}</b>{roleName === 'Admin' ? ' — администратор' : ' — пользователь'}</span></div><button className="secondary" onClick={() => { setSession(null); setShowToken(false); setProfileId(''); }}>Выйти</button></div>
          <details className="technical"><summary>Токен и срок входа</summary><p>Вход действует до {new Date(session.expiresAt).toLocaleString('ru-RU')}. Токен передаётся автоматически.</p><button className="secondary" onClick={() => setShowToken(!showToken)}>{showToken ? 'Скрыть токен' : 'Показать токен'}</button>{showToken && <textarea aria-label="Access token" readOnly value={session.accessToken} className="token"/>}</details>
        </> : <><div className="tabs"><button className={mode === 'login' ? 'active' : ''} onClick={() => setMode('login')}>Вход</button><button className={mode === 'register' ? 'active' : ''} onClick={() => setMode('register')}>Регистрация</button></div>
          <form onSubmit={authenticate}><label>Логин<input name="login" autoComplete="username" value={login} onChange={e => setLogin(e.target.value)} required maxLength={100} placeholder="Введите логин"/></label><label>Пароль<input name="password" type="password" autoComplete={mode === 'login' ? 'current-password' : 'new-password'} value={password} onChange={e => setPassword(e.target.value)} required minLength={mode === 'register' ? 8 : 1} maxLength={128} placeholder={mode === 'register' ? 'Не менее 8 символов' : 'Введите пароль'}/></label><button type="submit" disabled={busy} data-testid="sign-in">{busy ? 'Подождите…' : mode === 'login' ? 'Войти' : 'Зарегистрироваться'}</button></form>
          <p className="muted">Регистрация создаёт обычного пользователя. Запросы с пометкой Admin доступны администратору.</p>
        </>}
      </section>

      <section id="requests" className="panel request-list" aria-label="Список запросов"><div className="list-title"><h2>Список запросов</h2><span>Выберите действие и нажмите кнопку справа</span></div>
        <RequestRow number="01" method="GET" path="/api/products" title="Список товаров" description="Товары, цены и остатки. Вход не требуется." access="Всем" actions={button('Получить товары', loadProducts, !isId(page) || !isId(pageSize), false, 'catalog')}>
          <label>Страница<input type="number" min="1" value={page} onChange={e => setPage(e.target.value)} /></label><label>Записей на странице<input type="number" min="1" value={pageSize} onChange={e => setPageSize(e.target.value)} /></label>
        </RequestRow>
        <RequestRow number="02" method="GET" path="/api/profiles/me" title="Мой профиль" description="С токеном — свой профиль. Без входа — 401." access="После входа" actions={button('Получить мой профиль', () => request('/api/profiles/me'), false, false, 'my-profile')} />
        <RequestRow number="03" method="GET / PATCH" path="/api/profiles/{id}" title="Профиль по ID и изменение логина" description="Свой профиль доступен владельцу, чужой — только Admin. Пустой ID означает ваш профиль." access="Владелец / Admin" actions={<>{button('GET · Получить', () => request(`/api/profiles/${targetProfileId}`), !isId(targetProfileId), true, 'owner-profile')}{button('PATCH · Сохранить', saveProfile, !newLogin.trim() || !isId(targetProfileId), false, 'patch-profile')}</>}>
          <label>ID пользователя<input aria-label="ID профиля" type="number" min="1" value={profileId} onChange={e => setProfileId(e.target.value)} placeholder={session ? String(session.user.id) : 'Введите ID'} /></label><label>Новый логин для PATCH<input aria-label="Новый логин" value={newLogin} onChange={e => setNewLogin(e.target.value)} maxLength={100} placeholder="Введите новый логин" /></label>
        </RequestRow>
        <RequestRow number="04" method="GET" path="/api/users" title="Список пользователей" description="Admin получает список. Обычный пользователь получает 403." access="Admin" actions={button('Получить пользователей', () => request('/api/users'), false, false, 'admin-users')} />
        <RequestRow number="05" method="POST" path="/api/reservations/reserve" title="Создать резерв" description="Уменьшает остаток и создаёт резерв для вошедшего пользователя. ID товара можно взять из запроса 01." access="После входа" actions={button('Создать резерв', reserve, !session || !isId(productId) || !isId(quantity), false, 'reserve')}>
          <label>ID товара<input type="number" min="1" value={productId} onChange={e => setProductId(e.target.value)} aria-label="ID товара" list="product-options" placeholder="Из списка товаров" /><datalist id="product-options">{products.map(product => <option key={product.id} value={product.id}>{product.productName}</option>)}</datalist></label><label>Количество<input type="number" min="1" value={quantity} onChange={e => setQuantity(e.target.value)} aria-label="Количество" /></label>
          {!session && <p className="field-note">Сначала войдите в аккаунт.</p>}
        </RequestRow>
        <RequestRow number="06" method="GET / POST" path="/api/reservations/{id} · /{id}/cancel" title="Посмотреть или отменить резерв" description="Владелец и Admin могут получить резерв и отменить его. Отмена возвращает товар на склад." access="Владелец / Admin" actions={<>{button('GET · Получить', () => request(`/api/reservations/${reservationId}`), !isId(reservationId), true, 'read-reservation')}{button('POST · Отменить', cancelReservation, !isId(reservationId), false, 'cancel-reservation')}</>}>
          <label>ID резерва<input type="number" min="1" value={reservationId} onChange={e => setReservationId(e.target.value)} aria-label="ID резерва" placeholder="Подставится после создания" /></label>
        </RequestRow>
        <RequestRow number="07" method="GET" path="/api/profiles/me" title="Проверить отказ без токена" description="Этот запрос всегда отправляется без токена, даже если вы вошли. Ожидается 401." access="Проверка 401" actions={button('Отправить без токена', () => request('/api/profiles/me', { token: null }), false, true, 'without-token')} />
        <RequestRow number="08" method="POST × 6" path="/api/auth/login" title="Проверить ограничение входа" description="Шесть неверных попыток: после 5 запросов за минуту ожидается 429. Обычный вход тоже будет временно ограничен." access="Проверка 429" actions={button('Проверить лимит', limitDemo, false, true, 'rate-limit')} />
        <RequestRow number="09" method="GET" path="/api/products · клиент на :5174" title="Проверить блокировку CORS" description="Откройте второй клиент и выполните запрос 01. На порту 5174 браузер должен заблокировать ответ API." access="Проверка CORS" actions={<a className="button-link" href="http://localhost:5174" target="_blank" rel="noreferrer" data-testid="denied-origin-link">Открыть порт 5174 ↗</a>} />
      </section>

      <section id="response" ref={resultRef} className="response panel" aria-live="polite" aria-busy={busy}><div className="section-heading"><h2>Итог</h2>{!busy && result && <span className={`status ${responseOk ? 'ok' : 'error'}`} data-testid="response-status">{typeof result.status === 'number' ? 'HTTP ' : ''}{result.status}</span>}</div>
        {busy ? <p className="muted">Выполняется запрос…</p> : result ? <><div className="response-meta"><strong>{result.title}</strong>{errorDetail && <span className="error-detail">{errorDetail}</span>}<code>{result.method} {result.path}</code><span>{result.authenticated ? 'С токеном входа' : 'Без токена'} · {result.time}</span></div>
          {result.retryAfter && <p className="notice-inline">Повторить вход можно через {result.retryAfter} сек.</p>}{result.total && <p className="muted">Всего записей: {result.total} (X-Total-Count)</p>}{result.statuses && <p>Ответы запросов: <b>{result.statuses.join(' → ')}</b></p>}
          <h3 className="body-heading">Ответ API</h3><pre data-testid="response-body">{result.data === null ? 'Запрос выполнен. Тело ответа пустое.' : JSON.stringify(result.data, null, 2)}</pre>
        </> : <p className="muted">Выполните запрос из списка. Здесь появятся HTTP-статус, результат и ответ API.</p>}
        {history.length > 0 && <details className="history"><summary>Предыдущие запросы</summary>{history.map(item => <button key={item.key} disabled={busy} onClick={() => setResult(item)}><span>{item.time}</span><code>{item.method} {item.path}</code><b className={Number(item.status) < 300 ? 'green' : 'red'}>{item.status}</b></button>)}</details>}
      </section>
      <footer><span>WebShop · Практическая работа №11</span><span>Клиент: {location.origin} · API: {API}</span></footer>
    </main>
  </div>;
}

createRoot(document.getElementById('root')).render(<App/>);
