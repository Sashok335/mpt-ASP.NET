const { chromium } = require('playwright');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const base=process.env.WEBSHOP_API_URL || 'http://localhost:5386';
const directory=path.join(__dirname,'browser-evidence');
fs.mkdirSync(directory,{recursive:true});
const accounts=JSON.parse(fs.readFileSync(path.join(process.env.WEBSHOP_LOCAL_ROOT || path.join(process.env.LOCALAPPDATA, 'WebShopSecurity'), 'development-accounts.json'),'utf8'));
let adminToken;
let browser;
const cleanup=[];
const checks=[];
const tag=Date.now().toString(36);
async function call(route,method='GET',body,token=adminToken) {
 const r=await fetch(base+'/api/'+route,{method,headers:{'Content-Type':'application/json',...(token?{Authorization:'Bearer '+token}:{})},body:body===undefined?undefined:JSON.stringify(body)});
 return {status:r.status,data:r.status===204?null:await r.json()};
}
async function clickAndWait(page,testId,route,expected,method='GET') {
 if (['without-token','admin-users'].includes(testId) && !(await page.getByTestId(testId).isVisible())) {
  await page.locator('#checks > summary').click();
 }
 const [response]=await Promise.all([page.waitForResponse(r=>new URL(r.url()).pathname===route && r.request().method()===method),page.getByTestId(testId).click()]);
 assert.equal(response.status(),expected,await response.text());
 await page.getByTestId('response-status').filter({hasText:'HTTP '+expected}).waitFor();
 checks.push({testId,route,method,status:response.status()});
 return response;
}
async function register(page,login) {
 await page.goto('http://localhost:5173');
 await page.getByRole('button',{name:'Регистрация',exact:true}).click();
 await page.locator('input[name=login]').fill(login);
 await page.locator('input[name=password]').fill('BrowserTest42!');
 const r=await clickAndWait(page,'sign-in','/api/auth/register',201,'POST');
 const body=await r.json(); cleanup.push(['users',body.user.id]);
 return body;
}
(async()=>{
 try {
  browser=await chromium.launch({channel:'msedge',headless:true});
  const context=await browser.newContext({viewport:{width:1440,height:1100},deviceScaleFactor:1});
  const page=await context.newPage();
  const preflights=[];
  page.on('response',r=>{if(r.request().method()==='OPTIONS')preflights.push({url:r.url(),status:r.status()});});
  const a=await register(page,'browser11.'+tag+'.a');
  await page.reload();
  await page.getByTestId('session-login').filter({hasText:a.user.login}).waitFor();
  const own=await clickAndWait(page,'my-profile','/api/profiles/me',200);
  const sentHeaders = await own.request().allHeaders();
  assert.equal(sentHeaders.origin,'http://localhost:5173');
  assert(sentHeaders.authorization.startsWith('Bearer '));
  assert.equal(own.headers()['access-control-allow-origin'],'http://localhost:5173');
  await clickAndWait(page,'without-token','/api/profiles/me',401);
  await clickAndWait(page,'admin-users','/api/users',403);
  await page.screenshot({path:path.join(directory,'01-user-role-403.png'),fullPage:true});
  const second=await browser.newContext({viewport:{width:1440,height:1100}});
  const otherPage=await second.newPage();
  const b=await register(otherPage,'browser11.'+tag+'.b');
  await page.getByLabel('ID профиля',{exact:true}).fill(String(b.user.id));
  await clickAndWait(page,'owner-profile','/api/profiles/'+b.user.id,403);
  await page.getByLabel('Новый логин',{exact:true}).fill('browser11.'+tag+'.forbidden');
  await clickAndWait(page,'patch-profile','/api/profiles/'+b.user.id,403,'PATCH');
  await page.getByLabel('ID профиля',{exact:true}).fill(String(a.user.id));
  await clickAndWait(page,'owner-profile','/api/profiles/'+a.user.id,200);
  await page.getByLabel('Новый логин',{exact:true}).fill(a.user.login+'.edit');
  await clickAndWait(page,'patch-profile','/api/profiles/'+a.user.id,204,'PATCH');
  await clickAndWait(page,'catalog','/api/products',200);
  await page.getByLabel('Количество',{exact:true}).fill('1');
  const created=await clickAndWait(page,'reserve','/api/reservations/reserve',201,'POST');
  const reservation=await created.json(); cleanup.push(['reservations',reservation.id]);
  await otherPage.getByLabel('ID резерва',{exact:true}).fill(String(reservation.id));
  await clickAndWait(otherPage,'cancel-reservation','/api/reservations/'+reservation.id+'/cancel',403,'POST');
  await page.getByLabel('ID резерва',{exact:true}).fill(String(reservation.id));
  await clickAndWait(page,'cancel-reservation','/api/reservations/'+reservation.id+'/cancel',204,'POST');
  await page.getByRole('button',{name:'Выйти',exact:true}).click();
  await page.getByRole('button',{name:'Вход',exact:true}).click();
  await page.locator('input[name=login]').fill(a.user.login+'.edit');
  await page.locator('input[name=password]').fill('BrowserTest42!');
  await clickAndWait(page,'sign-in','/api/auth/login',200,'POST');
  await page.getByRole('button',{name:'Выйти',exact:true}).click();
  const admin=accounts.find(a=>a.Role==='Admin');
  await page.locator('input[name=login]').fill(admin.Login);
  await page.locator('input[name=password]').fill(admin.Password);
  const signedIn=await clickAndWait(page,'sign-in','/api/auth/login',200,'POST');
  adminToken=(await signedIn.json()).accessToken;
  await clickAndWait(page,'admin-users','/api/users',200);
  await page.getByLabel('ID профиля',{exact:true}).fill(String(b.user.id));
  await clickAndWait(page,'owner-profile','/api/profiles/'+b.user.id,200);
  await page.getByLabel('Новый логин',{exact:true}).fill(b.user.login+'.admin-edit');
  await clickAndWait(page,'patch-profile','/api/profiles/'+b.user.id,204,'PATCH');
  await page.locator('#response').scrollIntoViewIfNeeded();
  await page.screenshot({path:path.join(directory,'02-admin-owner-override.png')});
  await page.getByTestId('rate-limit').click();
  await page.getByTestId('response-status').filter({hasText:'HTTP 429'}).waitFor();
  await page.getByText('Повторить вход можно через', {exact:false}).waitFor();
  await page.locator('#response').scrollIntoViewIfNeeded();
  await page.screenshot({path:path.join(directory,'03-login-rate-limit-429.png')});
  const denied=await browser.newContext({viewport:{width:1440,height:1100}});
  const deniedPage=await denied.newPage();
  const consoleErrors=[];
  deniedPage.on('console',message=>{if(message.type()==='error')consoleErrors.push(message.text());});
  await deniedPage.goto('http://localhost:5174');
  await deniedPage.getByTestId('catalog').click();
  await deniedPage.getByTestId('response-status').filter({hasText:'CORS / сеть'}).waitFor();
  await deniedPage.getByText('Этот адрес не разрешён настройкой CORS',{exact:true}).waitFor();
  assert(consoleErrors.some(s=>/CORS|Access-Control-Allow-Origin/i.test(s)),consoleErrors.join('\n'));
  await deniedPage.screenshot({path:path.join(directory,'04-cors-denied-5174.png'),fullPage:true});
  await deniedPage.locator('#response').scrollIntoViewIfNeeded();
  await deniedPage.screenshot({path:path.join(directory,'05-cors-error-details.png')});
  checks.push({testId:'cors-denied-browser',origin:'http://localhost:5174',result:'browser blocked response',consoleError:consoleErrors.find(s=>/CORS/i.test(s))});
  checks.push({testId:'session-reload',result:'token persisted and protected profile returned 200'});
  const phone=await browser.newContext({viewport:{width:390,height:844},isMobile:true});
  const mobile=await phone.newPage();await mobile.goto('http://localhost:5173');
  assert(await mobile.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),'Mobile horizontal overflow');
  fs.writeFileSync(path.join(__dirname,'browser-results.json'),JSON.stringify({success:true,checks,preflights,corsBlockedInBrowser:true,frontend:'React',allowedOrigin:'http://localhost:5173',deniedOrigin:'http://localhost:5174',apiOrigin:base},null,2));
  console.log('Real React browser checks passed: login, register, token persistence, Bearer header, owner/Admin, reserve/cancel, 401/403/429 and CORS refusal.');
 } finally {
  if(!adminToken) {
   const admin=accounts.find(a=>a.Role==='Admin');
   const auth=await call('auth/login','POST',{login:admin.Login,password:admin.Password},null);
   adminToken=auth.data.accessToken;
  }
  if(adminToken) for(const [route,id] of cleanup.reverse()) {
   const r=await call(route+'/'+id,'DELETE');if(r.status!==204)console.error('Cleanup failed',route,id,r.status);
  }
  if(browser)await browser.close();
 }
})().catch(error=>{console.error(error);process.exitCode=1;});
