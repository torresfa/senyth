import { createPageNavigator } from './navigation.js';

const resources = { Cliente: [], Servico: [], Os: [] };
const labels = { Cliente: 'cliente', Servico: 'serviço', Os: 'ordem de serviço' };
let osTab = 'cadastro';
let accessToken = '';
let dataLoaded = false;
const { goTo } = createPageNavigator({ canAccess: page => page !== 'usuarios' || document.body.classList.contains('user-admin') });
const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
let authAnimation = null;
let authSequence = 0;

function transitionAuth(update) {
  if (document.body.classList.contains('loading-auth')) { update(); return; }
  const ticket = ++authSequence;
  authAnimation?.cancel?.();
  authAnimation?.skipTransition?.();
  if (document.startViewTransition) {
    authAnimation = document.startViewTransition(update);
    void authAnimation.finished.finally(() => { if (ticket === authSequence) authAnimation = null; });
    return;
  }
  const outgoing = document.body.classList.contains('authenticated') ? document.querySelector('#app-shell') : document.querySelector('.login-screen');
  authAnimation = outgoing.animate(
    reducedMotion.matches ? [{ opacity: 1 }, { opacity: 0 }] : [{ opacity: 1, transform: 'scale(1)' }, { opacity: 0, transform: 'scale(.992)' }],
    { duration: reducedMotion.matches ? 50 : 100, easing: 'cubic-bezier(.4,0,1,1)' }
  );
  void authAnimation.finished.then(() => {
    if (ticket !== authSequence) return;
    update();
    const incoming = document.body.classList.contains('authenticated') ? document.querySelector('#app-shell') : document.querySelector('.login-screen');
    authAnimation = incoming.animate(
      reducedMotion.matches ? [{ opacity: 0 }, { opacity: 1 }] : [{ opacity: 0, transform: 'translateY(12px)' }, { opacity: 1, transform: 'translateY(0)' }],
      { duration: reducedMotion.matches ? 80 : 220, easing: 'cubic-bezier(.16,1,.3,1)' }
    );
    void authAnimation.finished.finally(() => { if (ticket === authSequence) authAnimation = null; });
  }).catch(() => {});
}

let cardAnimation = null;
let cardSequence = 0;
function showAuthCard(cardId) {
  const target = document.querySelector(cardId);
  const current = document.querySelector('.login-card:not([hidden])');
  if (current === target) return;
  const ticket = ++cardSequence;
  cardAnimation?.cancel();
  const reveal = () => {
    if (ticket !== cardSequence) return;
    current.hidden = true;
    target.hidden = false;
    const heading = target.querySelector('h1');
    if (heading) { heading.tabIndex = -1; heading.focus({ preventScroll: true }); }
    cardAnimation = target.animate(
      reducedMotion.matches ? [{ opacity: 0 }, { opacity: 1 }] : [{ opacity: 0, transform: 'translateY(10px)' }, { opacity: 1, transform: 'translateY(0)' }],
      { duration: reducedMotion.matches ? 80 : 210, easing: 'cubic-bezier(.16,1,.3,1)' }
    );
  };
  cardAnimation = current.animate(
    reducedMotion.matches ? [{ opacity: 1 }, { opacity: 0 }] : [{ opacity: 1, transform: 'scale(1)' }, { opacity: 0, transform: 'scale(.992)' }],
    { duration: reducedMotion.matches ? 50 : 90, easing: 'cubic-bezier(.4,0,1,1)' }
  );
  void cardAnimation.finished.then(reveal).catch(() => {});
}

function setTheme(theme) {
  document.documentElement.dataset.theme = theme;
  const button = document.querySelector('#theme-toggle');
  if (button) {
    const dark = theme === 'dark';
    button.setAttribute('aria-label', dark ? 'Ativar modo claro' : 'Ativar modo escuro');
    button.setAttribute('title', dark ? 'Ativar modo claro' : 'Ativar modo escuro');
    button.querySelector('span').textContent = dark ? 'Claro' : 'Escuro';
  }
}

async function errorMessage(response) {
  const text = await response.text();
  try {
    const body = JSON.parse(text);
    if (body.errors) return Object.values(body.errors).flat().join(' ');
    return body.message || body.detail || body.title || text;
  } catch { return text || 'Não foi possível concluir a operação.'; }
}

const api = async (path, options = {}) => {
  const headers = { 'Content-Type': 'application/json', ...(options.headers || {}) };
  if (accessToken) headers.Authorization = `Bearer ${accessToken}`;
  const response = await fetch(`/api/${path}`, { ...options, headers });
  if (response.status === 401) {
    showLogin();
    throw new Error('Sua sessão expirou. Entre novamente para continuar.');
  }
  if (!response.ok) throw new Error(await errorMessage(response));
  return response.status === 204 ? null : response.json();
};

function showLogin(message = '') {
  accessToken = '';
  sessionStorage.removeItem('senyth-access-token');
  dataLoaded = false;
  clearOrderImages();
  Object.keys(resources).forEach(type => resources[type] = []);
  const update = () => {
    document.body.classList.remove('loading-auth', 'authenticated');
    const error = document.querySelector('#login-error');
    error.textContent = message; error.hidden = !message;
  };
  if (document.body.classList.contains('authenticated')) transitionAuth(update);
  else update();
}

function showPanel(user) {
  transitionAuth(() => {
    document.body.classList.remove('loading-auth');
    document.body.classList.add('authenticated');
    const isAdmin = user.role === 'Admin' || user.nivel === 2;
    document.body.classList.toggle('user-admin', isAdmin);
    document.body.classList.toggle('user-readonly', !isAdmin);
    document.querySelector('#current-user').textContent = user.email;
    document.querySelector('#login-form').reset();
    document.querySelector('#login-error').hidden = true;
    dataLoaded = false;
    goTo(location.hash.replace('#', '') || 'inicio', { immediate: true });
    void load();
  });
}

function toast(message, error = false) {
  const element = document.querySelector('#toast'); element.textContent = message; element.className = `show${error ? ' error' : ''}`;
  window.clearTimeout(window.toastTimer); window.toastTimer = window.setTimeout(() => element.className = '', 3500);
}

function render() {
  const { Cliente: clientes, Servico: servicos, Os: ordens } = resources;
  document.querySelector('#client-count').textContent = clientes.length;
  document.querySelector('#service-count').textContent = servicos.length;
  document.querySelector('#order-count').textContent = ordens.length;
  document.querySelector('#cliente-total').textContent = `${clientes.length} total`;
  document.querySelector('#servico-total').textContent = `${servicos.length} total`;
  const ordensAtivas = ordens.filter(ordem => ['Aberto', 'Pendente'].includes(ordem.status || 'Aberto'));
  document.querySelector('#os-total').textContent = `${ordensAtivas.length} ativa${ordensAtivas.length === 1 ? '' : 's'}`;
  renderStatusChart(ordens);
  document.querySelector('#cliente-list').innerHTML = clientes.length ? clientes.map(c => `<article class="record"><div class="record-header"><strong>${escapeHtml(c.nome)}</strong><button class="edit" data-edit="Cliente" data-id="${c.id}">Editar</button></div><p>${escapeHtml(c.email)} · ${escapeHtml(c.celular)}</p><p>CPF: ${escapeHtml(c.cpf)}</p></article>`).join('') : empty('Nenhum cliente cadastrado.');
  document.querySelector('#servico-list').innerHTML = servicos.length ? servicos.map(s => `<article class="record"><div class="record-header"><strong>${escapeHtml(s.nome)}</strong><button class="edit" data-edit="Servico" data-id="${s.id}">Editar</button></div><p>${escapeHtml(s.descricao)}</p><p>Valor: ${formatMoney(s.valor)}</p></article>`).join('') : empty('Nenhum serviço cadastrado.');
  const ordersHtml = ordensAtivas.length ? ordensAtivas.map(orderTemplate).join('') : empty('Nenhuma OS aberta ou pendente no momento.');
  document.querySelector('#os-list').innerHTML = ordersHtml;
  document.querySelector('#recent-orders').innerHTML = ordens.length ? `<div class="record-list">${ordens.slice(-5).reverse().map(orderTemplate).join('')}</div>` : empty('Ainda não há ordens de serviço.');
  loadOrderImages();
  setOptions('#os-cliente', clientes, 'nome'); setOptions('#os-edit-cliente', clientes, 'nome'); setServiceOptions(servicos); renderSelectedServices(); setServiceOptions(servicos, 'edit'); renderSelectedServices('edit');
}
function setOsTab(tab) {
  osTab = tab;
  document.querySelectorAll('[data-os-tab]').forEach(button => {
    const active = button.dataset.osTab === tab;
    if (button.getAttribute('role') === 'tab') {
      button.classList.toggle('active', active);
      button.setAttribute('aria-selected', String(active));
    }
  });
  document.querySelector('#os-cadastro-panel').hidden = tab !== 'cadastro';
  document.querySelector('#os-gerenciamento-panel').hidden = tab !== 'gerenciamento';
  document.querySelector('#os-edicao-panel').hidden = tab !== 'edicao';
  const editTab = document.querySelector('[data-os-tab="edicao"]');
  if (editTab) editTab.hidden = tab !== 'edicao';
}
function renderStatusChart(ordens) {
  const status = [
    { key: 'Aberto', css: 'aberto' },
    { key: 'Pendente', css: 'pendente' },
    { key: 'Concluído', css: 'concluido' }
  ].map(item => ({ ...item, quantidade: ordens.filter(ordem => (ordem.status || 'Aberto') === item.key).length }));
  const maiorQuantidade = Math.max(...status.map(item => item.quantidade), 1);
  document.querySelector('#status-chart-total').textContent = `${ordens.length} total`;
  document.querySelector('#status-chart').innerHTML = status.map(item => `<div class="status-bar"><span class="status-bar-label">${item.key}</span><div class="status-bar-track"><div class="status-bar-value ${item.css}" style="transform:scaleX(${item.quantidade / maiorQuantidade})"></div></div><span class="status-bar-count">${item.quantidade}</span></div>`).join('');
}
function orderTemplate(o) {
  const cliente = resources.Cliente.find(c => c.id === o.idCliente);
  const idsServicos = o.idsServicos?.length ? o.idsServicos : (o.idServico ? [o.idServico] : []);
  const servicos = idsServicos.map(id => resources.Servico.find(s => s.id === id)).filter(Boolean);
  const servicoLabel = servicos.length ? servicos.map(servico => servico.nome).join(', ') : `Serviço #${o.idServico}`;
  const imagens = (o.imagens || []).map(imagem => `<a data-os-image="${escapeHtml(`Os/${o.id}/imagens/${imagem.id}`)}" target="_blank" rel="noreferrer"><img alt="Condição do notebook" /></a>`).join('');
  const status = o.status || 'Aberto';
  const concluida = status === 'Concluído';
  const finalizacao = o.dataFinalizacao ? `<small>Concluída por ${escapeHtml(o.usuarioFinalizacao || 'usuário')} em ${formatDateTime(o.dataFinalizacao)}</small>` : '';
  const email = o.emailFinalizacaoEnviadoEm
    ? `<small class="email-success">Relatório enviado em ${formatDateTime(o.emailFinalizacaoEnviadoEm)}</small>`
    : concluida && o.emailFinalizacaoErro
      ? `<small class="email-error">${escapeHtml(o.emailFinalizacaoErro)}</small>`
      : '';
  const acoesConclusao = concluida ? `<button class="record-action" data-download-report="${o.id}" type="button">Baixar relatório</button>${o.emailFinalizacaoEnviadoEm ? '' : `<button class="edit" data-send-email="${o.id}" type="button">Reenviar e-mail</button>`}` : '';
  return `<article class="record order-row"><div><strong>${escapeHtml(cliente?.nome || `Cliente #${o.idCliente}`)}</strong><small>${escapeHtml(servicoLabel)}</small></div><div><p>${escapeHtml(o.relato)}</p>${imagens ? `<div class="stored-images">${imagens}</div>` : ''}</div><div><span class="status-pill status-${status.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase()}">${escapeHtml(status)}</span><small>${o.prazo} dia${o.prazo === 1 ? '' : 's'} de prazo</small>${finalizacao}${email}<div class="record-actions"><button class="edit" data-edit="Os" data-id="${o.id}" type="button">Editar</button>${acoesConclusao}</div></div></article>`;
}
// O JWT fica em sessionStorage, então <img src> não consegue autenticar: busca com fetch e usa blob URL.
const orderImages = new Map();
function fetchOrderImage(path) {
  if (!orderImages.has(path)) {
    const pending = fetch(`/api/${path}`, { headers: { Authorization: `Bearer ${accessToken}` } }).then(async response => {
      if (!response.ok) throw new Error('Não foi possível carregar a imagem.');
      return URL.createObjectURL(await response.blob());
    });
    pending.catch(() => { if (orderImages.get(path) === pending) orderImages.delete(path); });
    orderImages.set(path, pending);
  }
  return orderImages.get(path);
}
function loadOrderImages() {
  document.querySelectorAll('[data-os-image]').forEach(async link => {
    const image = link.querySelector('img');
    try { const url = await fetchOrderImage(link.dataset.osImage); link.href = url; image.src = url; }
    catch { image.alt = 'Imagem indisponível'; }
  });
}
function clearOrderImages() {
  orderImages.forEach(pending => pending.then(url => URL.revokeObjectURL(url)).catch(() => {}));
  orderImages.clear();
}
function empty(message) { return `<div class="empty">${message}</div>`; }
function escapeHtml(value) { const div = document.createElement('div'); div.textContent = value ?? ''; return div.innerHTML.replace(/"/g, '&quot;').replace(/'/g, '&#39;'); }
function formatMoney(value) { return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value); }
function formatDateTime(value) { return new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Sao_Paulo' }).format(new Date(value)); }
function setOptions(selector, records, field) { const select = document.querySelector(selector), selected = select.value; select.innerHTML = `<option value="">Selecione uma opção</option>${records.map(r => `<option value="${r.id}">${escapeHtml(r[field])}</option>`).join('')}`; select.value = selected; }
function setServiceOptions(records, mode = '') {
  const prefix = mode ? `-${mode}` : '';
  const container = document.querySelector(`#os${prefix}-servico-options`);
  if (!container) return;
  const selected = new Set(Array.from(container.querySelectorAll('input:checked')).map(input => input.value));
  container.innerHTML = !records.length
    ? '<span class="field-hint">Cadastre um serviço antes de abrir uma OS.</span>'
    : records.map(servico => `<label class="service-option"><input type="checkbox" name="idsServicos" value="${servico.id}" ${selected.has(String(servico.id)) ? 'checked' : ''}><span class="service-option-text"><strong>${escapeHtml(servico.nome)}</strong><small>${formatMoney(servico.valor)}</small></span></label>`).join('');
  updateServiceSummary(mode);
}
function updateServiceSummary(mode = '') {
  const prefix = mode ? `-${mode}` : '';
  const count = document.querySelectorAll(`#os${prefix}-servico-options input:checked`).length;
  const summary = document.querySelector(`#os${prefix}-servico-summary`);
  if (summary) summary.textContent = count ? `${count} serviço${count === 1 ? '' : 's'} selecionado${count === 1 ? '' : 's'}.` : 'Nenhum serviço selecionado.';
}
function renderSelectedServices(mode = '') {
  const prefix = mode ? `-${mode}` : '';
  const selected = Array.from(document.querySelectorAll(`#os${prefix}-servico-options input:checked`)).map(input => Number(input.value));
  const items = selected.map(id => resources.Servico.find(servico => servico.id === id)).filter(Boolean);
  const container = document.querySelector(`#os${prefix}-servico-selected`);
  const total = items.reduce((sum, servico) => sum + Number(servico.valor || 0), 0);
  if (container) container.innerHTML = items.length ? items.map(servico => `<div class="selected-service" role="listitem"><span><strong>${escapeHtml(servico.nome)}</strong><small>${formatMoney(servico.valor)}</small></span><button class="remove-service" type="button" data-remove-service="${servico.id}" aria-label="Remover ${escapeHtml(servico.nome)}">×</button></div>`).join('') : '<span class="field-hint">Os serviços selecionados aparecerão aqui.</span>';
  const totalElement = document.querySelector(`#os${prefix}-servico-total strong`);
  if (totalElement) totalElement.textContent = formatMoney(total);
}

function showSkeletons() {
  if (dataLoaded) return;
  document.querySelector('#app-shell').classList.add('is-loading');
  for (const selector of ['#cliente-list', '#servico-list', '#os-list', '#recent-orders', '#usuario-list']) {
    const list = document.querySelector(selector);
    list.setAttribute('aria-busy', 'true');
    list.innerHTML = '<div class="skeleton-row" aria-hidden="true"></div>'.repeat(selector === '#recent-orders' ? 2 : 3);
  }
  document.querySelector('#status-chart').setAttribute('aria-busy', 'true');
  document.querySelector('#status-chart').innerHTML = '<div class="skeleton-bar" aria-hidden="true"></div>'.repeat(3);
}
function finishLoading() {
  dataLoaded = true;
  const shell = document.querySelector('#app-shell');
  shell.classList.remove('is-loading');
  shell.classList.add('data-revealing');
  document.querySelectorAll('[aria-busy="true"]').forEach(element => element.removeAttribute('aria-busy'));
  window.setTimeout(() => shell.classList.remove('data-revealing'), 360);
}
async function load() {
  const hadData = dataLoaded;
  showSkeletons();
  try {
    const results = await Promise.all(Object.keys(resources).map(type => api(type)));
    Object.keys(resources).forEach((type, i) => resources[type] = results[i]);
    render();
    if (document.body.classList.contains('user-admin')) await loadUsuarios();
    finishLoading();
  } catch (error) {
    if (!hadData && document.body.classList.contains('authenticated')) {
      for (const selector of ['#cliente-list', '#servico-list', '#os-list', '#recent-orders', '#usuario-list']) {
        document.querySelector(selector).innerHTML = '<div class="empty">Não foi possível carregar os dados. <button class="text-button" type="button" data-retry-load>Tentar novamente</button></div>';
      }
      document.querySelector('#status-chart').innerHTML = '<div class="empty">Dados indisponíveis no momento.</div>';
    }
    finishLoading();
    toast(`Erro ao carregar dados: ${error.message}`, true);
  }
}
async function loadUsuarios() { const usuarios = await api('Usuarios'); document.querySelector('#usuario-total').textContent = `${usuarios.length} total`; document.querySelector('#usuario-list').innerHTML = usuarios.map(usuario => `<article class="record user-row"><div><strong>${escapeHtml(usuario.email)}</strong><p>Nível atual: ${usuario.nivel}</p></div><label class="role-control">Permissão<select data-user-level="${usuario.id}"><option value="1" ${usuario.nivel === 1 ? 'selected' : ''}>1 · Usuário</option><option value="2" ${usuario.nivel === 2 ? 'selected' : ''}>2 · Admin</option></select></label></article>`).join(''); }
function resetForm(form) { form.reset(); form.id.value = ''; if (form.dataset.resource === 'Os') { const mode = form.dataset.osMode === 'edicao' ? 'edit' : ''; const preview = document.querySelector(`#os${mode ? `-${mode}` : ''}-image-preview`); if (preview) preview.innerHTML = ''; document.querySelectorAll(`#os${mode ? `-${mode}` : ''}-servico-options input`).forEach(input => { input.checked = false; }); setServiceOptions(resources.Servico, mode); renderSelectedServices(mode); setOsTab(mode ? 'gerenciamento' : 'cadastro'); } const type = form.dataset.resource; const title = form.querySelector('h2'); if (title && type === 'Os' && form.dataset.osMode === 'edicao') title.textContent = 'Editar ordem'; else document.querySelector(`#${type.toLowerCase()}-form-title`)?.replaceChildren(document.createTextNode(type === 'Os' ? 'Nova ordem' : `Novo ${labels[type]}`)); form.querySelector('.cancel-edit').hidden = form.dataset.osMode !== 'edicao'; }
async function edit(type, id, trigger) { const item = resources[type].find(x => x.id === Number(id)); const form = type === 'Os' ? document.querySelector('#os-edit-form') : document.querySelector(`form[data-resource="${type}"]`); Object.entries(item).forEach(([key, value]) => { if (form.elements[key] && !Array.isArray(value)) form.elements[key].value = value; }); if (type === 'Os') { setOsTab('edicao'); setServiceOptions(resources.Servico, 'edit'); const ids = item.idsServicos?.length ? item.idsServicos : [item.idServico]; document.querySelectorAll('#os-edit-servico-options input').forEach(input => { input.checked = ids.includes(Number(input.value)); }); updateServiceSummary('edit'); renderSelectedServices('edit'); } document.querySelector('#os-edit-form-title').textContent = `Editar ${labels[type]}`; form.querySelector('.cancel-edit').hidden = false; await goTo('ordens', { trigger }); form.scrollIntoView({ behavior: reducedMotion.matches ? 'instant' : 'smooth', block:'start' }); }

const temaSalvo = localStorage.getItem('senyth-theme');
setTheme(temaSalvo || (window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light'));
document.querySelector('#theme-toggle').addEventListener('click', () => {
  const novoTema = document.documentElement.dataset.theme === 'dark' ? 'light' : 'dark';
  localStorage.setItem('senyth-theme', novoTema);
  setTheme(novoTema);
});
document.querySelectorAll('.nav-link').forEach(link => link.addEventListener('click', event => { event.preventDefault(); void goTo(link.dataset.page); }));
document.querySelectorAll('[data-go]').forEach(button => button.addEventListener('click', () => { void goTo(button.dataset.go, { trigger: button }); }));
document.querySelectorAll('[data-os-tab]').forEach(button => button.addEventListener('click', () => setOsTab(button.dataset.osTab)));
document.querySelector('.topbar .brand').addEventListener('click', event => { event.preventDefault(); void goTo('inicio'); });
document.addEventListener('click', event => { const button = event.target.closest('[data-edit]'); if (button) void edit(button.dataset.edit, button.dataset.id, button); });
document.addEventListener('click', async event => {
  const button = event.target.closest('[data-send-email]');
  if (!button) return;
  button.disabled = true;
  try {
    const ordem = await api(`Os/${button.dataset.sendEmail}/email-finalizacao`, { method: 'POST' });
    toast(ordem.emailFinalizacaoEnviadoEm ? 'Relatório enviado ao cliente.' : ordem.emailFinalizacaoErro, !ordem.emailFinalizacaoEnviadoEm);
    await load();
  } catch (error) { toast(error.message, true); }
  finally { button.disabled = false; }
});
document.addEventListener('click', async event => {
  const button = event.target.closest('[data-download-report]');
  if (!button) return;
  try {
    const response = await fetch(`/api/Os/${button.dataset.downloadReport}/relatorio`, { headers: { Authorization: `Bearer ${accessToken}` } });
    if (!response.ok) throw new Error((await response.text()) || 'Não foi possível exportar o relatório.');
    const url = URL.createObjectURL(await response.blob());
    const link = document.createElement('a');
    link.href = url; link.download = `OS-${String(button.dataset.downloadReport).padStart(6, '0')}.html`; link.click();
    window.setTimeout(() => URL.revokeObjectURL(url), 1000);
  } catch (error) { toast(error.message, true); }
});
document.addEventListener('click', event => { if (event.target.closest('[data-retry-load]')) void load(); });
document.addEventListener('change', async event => { const select = event.target.closest('[data-user-level]'); if (!select) return; try { await api(`Usuarios/${select.dataset.userLevel}/nivel`, { method: 'PUT', body: JSON.stringify({ nivel: Number(select.value) }) }); toast('Permissão atualizada.'); await loadUsuarios(); } catch (error) { toast(error.message, true); } });
document.querySelectorAll('form[data-resource]').forEach(form => form.addEventListener('submit', async event => {
  event.preventDefault();
  const type = form.dataset.resource;
  const data = Object.fromEntries(new FormData(form));
  const id = data.id;
  const mode = form.dataset.osMode === 'edicao' ? 'edit' : '';
  const imagens = type === 'Os' ? Array.from(form.imagens.files) : [];
  delete data.id; delete data.imagens;
  if (type === 'Os') { data.idsServicos = Array.from(form.querySelectorAll(`#os${mode ? `-${mode}` : ''}-servico-options input:checked`)).map(input => Number(input.value)); if (!data.idsServicos.length) return toast('Selecione pelo menos um serviço para a OS.', true); data.idServico = data.idsServicos[0]; if (!mode) data.status = 'Aberto'; }
  Object.keys(data).forEach(key => { if (['valor', 'prazo', 'idCliente', 'idServico'].includes(key)) data[key] = Number(data[key]); });
  const ordemExistente = resources.Os.find(os => os.id === Number(id));
  if (imagens.length + (ordemExistente?.imagens?.length || 0) > 5) return toast('Cada ordem de serviço permite no máximo 5 imagens.', true);
  try {
    const resultado = await api(id ? `${type}/${id}` : type, { method: id ? 'PUT' : 'POST', body: JSON.stringify(data) });
    if (imagens.length) {
      const upload = new FormData();
      imagens.forEach(imagem => upload.append('imagens', imagem));
      const response = await fetch(`/api/Os/${resultado.id}/imagens`, { method: 'POST', body: upload, headers: accessToken ? { Authorization: `Bearer ${accessToken}` } : {} });
      if (!response.ok) throw new Error((await response.text()) || 'Não foi possível enviar as imagens.');
    }
    const emailFalhou = type === 'Os' && data.status === 'Concluído' && !resultado.emailFinalizacaoEnviadoEm;
    toast(emailFalhou
      ? `${labels[type]} salva, mas ${resultado.emailFinalizacaoErro || 'o e-mail não foi enviado.'}`
      : `${labels[type][0].toUpperCase() + labels[type].slice(1)} ${id ? 'atualizado' : 'cadastrado'} com sucesso.`, emailFalhou);
    resetForm(form);
    await load();
  } catch (error) { toast(error.message, true); }
}));
document.querySelectorAll('.cancel-edit').forEach(button => button.addEventListener('click', () => resetForm(button.closest('form'))));
document.querySelectorAll('#os-imagens, #os-edit-imagens').forEach(input => input.addEventListener('change', event => { const imagens = Array.from(event.target.files); if (imagens.length > 5) { toast('Selecione no máximo 5 imagens.', true); event.target.value = ''; return; } const preview = document.querySelector(`#${event.target.id === 'os-edit-imagens' ? 'os-edit-' : ''}image-preview`); preview.innerHTML = imagens.map(imagem => `<img src="${URL.createObjectURL(imagem)}" alt="Prévia da imagem selecionada" />`).join(''); }));
document.querySelector('#os-servico-options')?.addEventListener('change', () => { updateServiceSummary(); renderSelectedServices(); });
document.querySelector('#os-edit-servico-options')?.addEventListener('change', () => { updateServiceSummary('edit'); renderSelectedServices('edit'); });
document.addEventListener('click', event => { const button = event.target.closest('[data-remove-service]'); if (!button) return; const mode = button.closest('.os-form-panel')?.querySelector('[id$="-servico-options"]')?.id.includes('edit') ? 'edit' : ''; const input = document.querySelector(`#os${mode ? `-${mode}` : ''}-servico-options input[value="${button.dataset.removeService}"]`); if (input) input.checked = false; updateServiceSummary(mode); renderSelectedServices(mode); });
document.querySelector('#login-form').addEventListener('submit', async event => {
  event.preventDefault();
  const form = event.currentTarget;
  const button = form.querySelector('button[type="submit"]');
  button.disabled = true; button.textContent = 'Entrando…';
  try {
    const response = await fetch('/api/Auth/login', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(Object.fromEntries(new FormData(form))) });
    if (!response.ok) throw new Error((await response.text()) || 'Não foi possível entrar.');
    const user = await response.json();
    accessToken = user.token;
    sessionStorage.setItem('senyth-access-token', accessToken);
    showPanel(user);
  } catch (error) {
    showLogin(error.message.replace(/^"|"$/g, ''));
  } finally { button.disabled = false; button.textContent = 'Entrar no painel'; }
});
document.querySelector('#show-register').addEventListener('click', () => showAuthCard('#register-form'));
document.querySelector('#show-login').addEventListener('click', () => showAuthCard('#login-form'));
document.querySelector('#request-email-code').addEventListener('click', async () => {
  const form = document.querySelector('#register-form'); const email = form.elements.email.value.trim(); const error = document.querySelector('#register-error'); const button = document.querySelector('#request-email-code');
  if (!email || !form.elements.email.checkValidity()) { error.textContent = 'Informe um e-mail válido antes de solicitar o código.'; error.hidden = false; return; }
  button.disabled = true; button.textContent = 'Enviando…'; error.hidden = true;
  try { const response = await fetch('/api/Auth/request-email-code', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ email }) }); if (!response.ok) throw new Error(await errorMessage(response)); const result = await response.json(); document.querySelector('#register-code-field').hidden = false; document.querySelector('#register-code').required = true; if (result.developmentCode) { document.querySelector('#register-code').value = result.developmentCode; toast(`Código de desenvolvimento: ${result.developmentCode}`); } else toast(result.message); }
  catch (requestError) { error.textContent = requestError.message.replace(/^"|"$/g, ''); error.hidden = false; }
  finally { button.disabled = false; button.textContent = 'Reenviar código de validação'; }
});
document.querySelector('#register-form').addEventListener('submit', async event => {
  event.preventDefault();
  const form = event.currentTarget; const button = form.querySelector('button[type="submit"]'); const error = document.querySelector('#register-error');
  button.disabled = true; button.textContent = 'Criando…'; error.hidden = true;
  try {
    const response = await fetch('/api/Auth/register', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(Object.fromEntries(new FormData(form))) });
    if (!response.ok) throw new Error((await response.text()) || 'Não foi possível criar a conta.');
    form.reset(); document.querySelector('#register-code-field').hidden = true; document.querySelector('#register-code').required = false; showAuthCard('#login-form'); toast('Conta criada. Entre para acessar o portal.');
  } catch (registerError) { error.textContent = registerError.message.replace(/^"|"$/g, ''); error.hidden = false; }
  finally { button.disabled = false; button.textContent = 'Criar conta'; }
});
document.querySelector('#logout-button').addEventListener('click', async () => {
  try { await api('Auth/logout', { method: 'POST' }); } finally { showLogin(); }
});
(async () => {
  const savedToken = sessionStorage.getItem('senyth-access-token');
  if (!savedToken) return showLogin();
  accessToken = savedToken;
  try { showPanel(await api('Auth/me')); }
  catch { showLogin(); }
})();
