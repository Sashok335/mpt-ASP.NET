const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const base = process.env.WEBSHOP_API_URL || 'http://localhost:5386';
const log = [];
const cleanup = [];
const tag = Date.now().toString(36);
let adminToken;
async function request(route, method = 'GET', body, expected = 200, token = adminToken, extraHeaders = {}) {
  const headers = { ...extraHeaders };
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  if (token) headers.Authorization = 'Bearer ' + token;
  const response = await fetch(base + route, { method, headers, body: body === undefined ? undefined : JSON.stringify(body) });
  const text = await response.text();
  assert.equal(response.status, expected, method + ' ' + route + ': ' + text);
  log.push({ method, route, status: response.status });
  return { data: text ? JSON.parse(text) : null, headers: response.headers };
}
const req = (route, ...args) => request('/api/' + route, ...args);
async function create(route, body) {
  const r = await req(route, 'POST', body, 201);
  assert(r.headers.get('location').endsWith('/' + r.data.id));
  cleanup.push([route, r.data.id]);
  return r.data;
}
async function crud(route, initial, update, patch, nested) {
  const page = await req(route + '?page=1&pageSize=1');
  assert(page.headers.has('x-total-count'));
  const created = await create(route, initial);
  const id = created.id;
  assert(!('passwordHash' in created));
  const read = await req(route + '/' + id);
  if (nested) assert(read.data[nested], route + ': nested data');
  await req(route + '/' + id, 'PUT', update, 204);
  const updated = (await req(route + '/' + id)).data;
  for (const [k,v] of Object.entries(update)) if (k !== 'password') assert.equal(updated[k], v);
  await req(route + '/' + id, 'PATCH', patch, 204);
  const patched = (await req(route + '/' + id)).data;
  for (const [k,v] of Object.entries(patch)) assert.equal(patched[k], v === null ? updated[k] : v);
  await req(route + '/' + id, 'DELETE', undefined, 204);
  cleanup.pop();
  for (const method of ['GET','PUT','PATCH','DELETE'])
    await req(route + '/' + id, method, method === 'PUT' ? update : method === 'PATCH' ? patch : undefined, 404);
}
function forge(payload, key) {
  const header = Buffer.from(JSON.stringify({ alg: 'HS256', typ: 'JWT' })).toString('base64url');
  const body = Buffer.from(JSON.stringify(payload)).toString('base64url');
  return header + '.' + body + '.' + crypto.createHmac('sha256', key).update(header + '.' + body).digest('base64url');
}
(async () => {
 try {
  const accounts = JSON.parse(fs.readFileSync(path.join(process.env.WEBSHOP_LOCAL_ROOT || path.join(process.env.LOCALAPPDATA, 'WebShopSecurity'), 'development-accounts.json'), 'utf8'));
  const admin = accounts.find(x => x.Role === 'Admin');
  const login = await req('auth/login', 'POST', { login: admin.Login, password: admin.Password }, 200, null);
  adminToken = login.data.accessToken;
  assert.equal(login.data.user.role.roleName, 'Admin');
  assert(login.data.user.isActive);
  const accountBody = i => ({ login: 'qa11.' + tag + '.' + i, password: 'TestSecurity42!' });
  const a = (await req('auth/register', 'POST', accountBody('a'), 201, null)).data;
  const b = (await req('auth/register', 'POST', accountBody('b'), 201, null)).data;
  cleanup.push(['users', a.user.id], ['users', b.user.id]);
  assert.equal(a.user.role.roleName, 'User');
  assert(!('passwordHash' in a.user));
  await req('auth/register', 'POST', { ...accountBody('inject'), roleId: login.data.user.roleId }, 400, null);
  await req('auth/register', 'POST', accountBody('a'), 409, null);
  const userToken = a.accessToken;
  const roleId = a.user.roleId;
  await req('profiles/me', 'GET', undefined, 401, null);
  const own = (await req('profiles/me', 'GET', undefined, 200, userToken)).data;
  assert.equal(own.id, a.user.id);
  await req('profiles/' + b.user.id, 'GET', undefined, 403, userToken);
  await req('profiles/' + b.user.id, 'PATCH', { login: 'forbidden' }, 403, userToken);
  await req('profiles/' + a.user.id, 'PATCH', { login: accountBody('a').login + '.edit' }, 204, userToken);
  await req('profiles/' + a.user.id, 'PATCH', { roleId: login.data.user.roleId }, 400, userToken);
  await req('profiles/' + b.user.id, 'GET');
  await req('profiles/' + b.user.id, 'PATCH', { login: accountBody('b').login + '.edit' }, 204);
  for (const route of ['roles','users','carts','cartitems','orders','orderitems','reservations']) {
    await req(route, 'GET', undefined, 401, null);
    await req(route, 'GET', undefined, 403, userToken);
  }
  await req('products', 'POST', { productName: 'Forbidden', price: 1, categoryId: 1, stockQuantity: 2 }, 403, userToken);
  await req('categories', 'POST', { categoryName: 'Forbidden' }, 403, userToken);
  await req('products', 'GET', undefined, 200, null);
  await req('categories', 'GET', undefined, 200, null);
  const payload = JSON.parse(Buffer.from(userToken.split('.')[1], 'base64url').toString());
  const key = fs.readFileSync(path.join(process.env.WEBSHOP_LOCAL_ROOT || path.join(process.env.LOCALAPPDATA, 'WebShopSecurity'), 'jwt-signing-key.txt'), 'utf8').trim();
  assert(payload.sub === String(a.user.id) && payload.role === 'User');
  for (const token of [forge({ ...payload, iss: 'WrongIssuer' },key),forge({ ...payload, aud: 'WrongAudience' },key),forge({ ...payload, exp: Math.floor(Date.now()/1000)-10, nbf: Math.floor(Date.now()/1000)-60 },key),forge({ ...payload },key+'wrong')])
    await req('profiles/me','GET',undefined,401,token);
  await req('users/' + a.user.id, 'PATCH', { isActive: false }, 204);
  await req('profiles/me','GET',undefined,401,userToken);
  await req('auth/login','POST',{ login: accountBody('a').login+'.edit',password:'TestSecurity42!' },401,null);
  await req('users/' + a.user.id, 'PATCH', { isActive: true }, 204);
  await req('profiles/me','GET',undefined,200,userToken);
  await req('users/' + a.user.id,'PATCH',{roleId:login.data.user.roleId},204);
  await req('profiles/me','GET',undefined,401,userToken);
  await req('users/' + a.user.id,'PATCH',{roleId},204);
  const categories=(await req('categories')).data;
  const categoryId=categories[0].id;
  const product=await create('products',{productName:'PR11 ownership fixture',price:5,categoryId,stockQuantity:10});
  const reserve=(await req('reservations/reserve','POST',{userId:a.user.id,productId:product.id,quantity:2},201,userToken)).data;
  cleanup.push(['reservations',reserve.id]);
  await req('reservations/'+reserve.id,'GET',undefined,403,b.accessToken);
  await req('reservations/'+reserve.id,'PATCH',{quantity:3},403,b.accessToken);
  await req('reservations/'+reserve.id+'/cancel','POST',undefined,403,b.accessToken);
  await req('reservations/'+reserve.id,'DELETE',undefined,403,b.accessToken);
  await req('reservations/'+reserve.id,'PATCH',{userId:b.user.id},403,userToken);
  await req('reservations/reserve','POST',{userId:b.user.id,productId:product.id,quantity:1},403,userToken);
  assert.equal((await req('products/'+product.id)).data.stockQuantity,8);
  await req('reservations/'+reserve.id,'GET',undefined,200,userToken);
  await req('reservations/'+reserve.id+'/cancel','POST',undefined,204,userToken);
  await req('reservations/'+reserve.id+'/cancel','POST',undefined,404,userToken);
  assert.equal((await req('products/'+product.id)).data.stockQuantity,10);
  await req('reservations/reserve','POST',{userId:a.user.id,productId:product.id,quantity:1000},409,userToken);
  const cors=await request('/api/profiles/me','OPTIONS',undefined,204,null,{Origin:'http://localhost:5173','Access-Control-Request-Method':'GET','Access-Control-Request-Headers':'authorization,content-type'});
  assert.equal(cors.headers.get('access-control-allow-origin'),'http://localhost:5173');
  const denied=await request('/api/profiles/me','OPTIONS',undefined,204,null,{Origin:'http://localhost:5174','Access-Control-Request-Method':'GET','Access-Control-Request-Headers':'authorization,content-type'});
  assert.equal(denied.headers.get('access-control-allow-origin'),null);
  const unauthorizedCors=await request('/api/profiles/me','GET',undefined,401,null,{Origin:'http://localhost:5173'});
  assert.equal(unauthorizedCors.headers.get('access-control-allow-origin'),'http://localhost:5173');
  const spec = (await request('/swagger/v1/swagger.json','GET',undefined,200,null)).data;
  for (const [route,methods] of Object.entries(spec.paths)) {
    for (const [method,operation] of Object.entries(methods)) {
      if (!['get','post','patch','put','delete'].includes(method)) continue;
      const publicOperation = route.startsWith('/api/auth/') || (method==='get' && /^\/api\/(products|categories)(\/\{id\})?$/.test(route));
      assert.equal(Boolean(operation.security?.length),!publicOperation,method+' '+route+' security');
    }
  }
  assert.equal(spec.components.securitySchemes.Bearer.scheme,'bearer');
  await crud('roles',{roleName:'QA11'},{roleName:'QA11B'},{roleName:'QA11C'},'users');
  await crud('users',{login:'crud11.'+tag,password:'TestSecurity42!',roleId,isActive:true},{login:'crud11.'+tag+'.put',password:'TestSecurity43!',roleId,isActive:false},{isActive:true,roleId:null},'role');
  await crud('categories',{categoryName:'QA11'},{categoryName:'QA11B'},{categoryName:'QA11C'},'products');
  await crud('products',{productName:'QA11',price:3,categoryId,stockQuantity:10},{productName:'QA11B',price:4,categoryId,stockQuantity:12},{price:0,stockQuantity:null},'category');
  const cartUser=await create('users',{login:'cart11.'+tag,password:'TestSecurity42!',roleId});
  await crud('carts',{userId:cartUser.id},{userId:cartUser.id},{userId:null},'user');
  const cart=await create('carts',{userId:cartUser.id});
  await crud('cartitems',{cartId:cart.id,productId:product.id,quantity:1},{cartId:cart.id,productId:product.id,quantity:2},{quantity:3,productId:null},'product');
  await crud('orders',{userId:a.user.id,status:'New',totalAmount:10},{userId:b.user.id,status:'Paid',totalAmount:15},{totalAmount:0,userId:null},'user');
  const order=await create('orders',{userId:a.user.id,status:'New',totalAmount:10});
  await crud('orderitems',{orderId:order.id,productId:product.id,quantity:1,unitPrice:3},{orderId:order.id,productId:product.id,quantity:2,unitPrice:4},{quantity:3,unitPrice:0},'product');
  await crud('reservations',{userId:a.user.id,productId:product.id,quantity:1},{userId:b.user.id,productId:product.id,quantity:2},{quantity:3,userId:null},'product');
  const statuses=[];
  let retryAfter;
  for(let i=0;i<6;i++) {
    const r=await fetch(base+'/api/auth/login',{method:'POST',headers:{'Content-Type':'application/json',Origin:'http://localhost:5173'},body:JSON.stringify({login:'not-a-user',password:'WrongPassword!'})});
    assert([401,429].includes(r.status));statuses.push(r.status);
    assert.equal(r.headers.get('access-control-allow-origin'),'http://localhost:5173');
    if(r.status===429) { assert(Number(r.headers.get('retry-after'))>0); retryAfter=r.headers.get('retry-after'); assert((await r.json()).detail); }
  }
  assert(statuses.includes(429));
  fs.writeFileSync(path.join(__dirname,'api-results.json'),JSON.stringify({success:true,checks:log,rateLimitStatuses:statuses,retryAfter,crudEntities:9,swaggerSelectiveSecurity:true,jwtValidation:['signature','issuer','audience','expiry','activeUser','currentRole'],corsPreflight:true},null,2));
  console.log('API security checks passed: '+log.length+' requests; CRUD for 9 entities; JWT, ownership, policies, CORS preflight and 429.');
 } finally {
  for(const [route,id] of cleanup.reverse()) {
    try { await req(route+'/'+id,'DELETE',undefined,204); } catch(error) { console.error('Cleanup failed:',route,id,error.message); }
  }
 }
})().catch(error=>{console.error(error);process.exitCode=1;});
