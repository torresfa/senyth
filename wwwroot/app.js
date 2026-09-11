const resources = { Cliente: [], Servico: [], Os: [] };
const labels = { Cliente: 'cliente', Servico: 'serviço', Os: 'ordem de serviço' };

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

const api = async (path, options = {}) => {
  const response = await fetch(`/api/${path}`, { headers: { 'Content-Type': 'application/json' }, ...options });
  if (response.status === 401) {
    showLogin();
    throw new Error('Sua sessão expirou. Entre novamente para continuar.');
  }
  if (!response.ok) throw new Error((await response.text()) || 'Não foi possível concluir a operação.');
  return response.status === 204 ? null : response.json();
};

function showLogin(message = '') {
  document.body.classList.remove('loading-auth', 'authenticated');
  const error = document.querySelector('#login-error');
  error.textContent = message; error.hidden = !message;
}

function showPanel(user) {
  document.body.classList.remove('loading-auth');
  document.body.classList.add('authenticated');
  document.querySelector('#current-user').textContent = user.email;
  document.querySelector('#login-form').reset();
  document.querySelector('#login-error').hidden = true;
  goTo(location.hash.replace('#', '') || 'inicio');
  load();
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
  document.querySelector('#os-total').textContent = `${ordens.length} total`;
  renderStatusChart(ordens);
  document.querySelector('#cliente-list').innerHTML = clientes.length ? clientes.map(c => `<article class="record"><div class="record-header"><strong>${escapeHtml(c.nome)}</strong><button class="edit" data-edit="Cliente" data-id="${c.id}">Editar</button></div><p>${escapeHtml(c.email)} · ${escapeHtml(c.celular)}</p><p>CPF: ${escapeHtml(c.cpf)}</p></article>`).join('') : empty('Nenhum cliente cadastrado.');
  document.querySelector('#servico-list').innerHTML = servicos.length ? servicos.map(s => `<article class="record"><div class="record-header"><strong>${escapeHtml(s.nome)}</strong><button class="edit" data-edit="Servico" data-id="${s.id}">Editar</button></div><p>${escapeHtml(s.descricao)}</p><p>Valor: ${formatMoney(s.valor)}</p></article>`).join('') : empty('Nenhum serviço cadastrado.');
  const ordersHtml = ordens.length ? ordens.map(orderTemplate).join('') : empty('Nenhuma ordem cadastrada.');
  document.querySelector('#os-list').innerHTML = ordersHtml;
  document.querySelector('#recent-orders').innerHTML = ordens.length ? `<div class="record-list">${ordens.slice(-5).reverse().map(orderTemplate).join('')}</div>` : empty('Ainda não há ordens de serviço.');
  setOptions('#os-cliente', clientes, 'nome'); setOptions('#os-servico', servicos, 'nome');
}
function renderStatusChart(ordens) {
  const status = [
    { key: 'Aberto', css: 'aberto' },
    { key: 'Pendente', css: 'pendente' },
    { key: 'Concluído', css: 'concluido' }
  ].map(item => ({ ...item, quantidade: ordens.filter(ordem => (ordem.status || 'Aberto') === item.key).length }));
  const maiorQuantidade = Math.max(...status.map(item => item.quantidade), 1);
  document.querySelector('#status-chart-total').textContent = `${ordens.length} total`;
  document.querySelector('#status-chart').innerHTML = status.map(item => `<div class="status-bar"><span class="status-bar-label">${item.key}</span><div class="status-bar-track"><div class="status-bar-value ${item.css}" style="width:${(item.quantidade / maiorQuantidade) * 100}%"></div></div><span class="status-bar-count">${item.quantidade}</span></div>`).join('');
}
function orderTemplate(o) { const cliente = resources.Cliente.find(c => c.id === o.idCliente); const servico = resources.Servico.find(s => s.id === o.idServico); const imagens = (o.imagens || []).map(imagem => `<a href="${imagem.url}" target="_blank" rel="noreferrer"><img src="${imagem.url}" alt="Condição do notebook" /></a>`).join(''); const status = o.status || 'Aberto'; const finalizacao = o.dataFinalizacao ? `<small>Concluída por ${escapeHtml(o.usuarioFinalizacao || 'usuário')} em ${formatDateTime(o.dataFinalizacao)}</small>` : ''; return `<article class="record order-row"><div><strong>${escapeHtml(cliente?.nome || `Cliente #${o.idCliente}`)}</strong><small>${escapeHtml(servico?.nome || `Serviço #${o.idServico}`)}</small></div><div><p>${escapeHtml(o.relato)}</p>${imagens ? `<div class="stored-images">${imagens}</div>` : ''}</div><div><span class="status-pill status-${status.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase()}">${escapeHtml(status)}</span><small>${o.prazo} dia${o.prazo === 1 ? '' : 's'} de prazo</small>${finalizacao}<button class="edit" data-edit="Os" data-id="${o.id}">Editar</button></div></article>`; }
function empty(message) { return `<div class="empty">${message}</div>`; }
function escapeHtml(value) { const div = document.createElement('div'); div.textContent = value ?? ''; return div.innerHTML; }
function formatMoney(value) { return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL', maximumFractionDigits: 0 }).format(value); }
function formatDateTime(value) { return new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Sao_Paulo' }).format(new Date(value)); }
function setOptions(selector, records, field) { const select = document.querySelector(selector), selected = select.value; select.innerHTML = `<option value="">Selecione uma opção</option>${records.map(r => `<option value="${r.id}">${escapeHtml(r[field])}</option>`).join('')}`; select.value = selected; }

async function load() { try { const results = await Promise.all(Object.keys(resources).map(type => api(type))); Object.keys(resources).forEach((type, i) => resources[type] = results[i]); render(); } catch (error) { toast(`Erro ao carregar dados: ${error.message}`, true); } }
function goTo(page) { document.querySelectorAll('.page').forEach(p => p.classList.toggle('active', p.id === page)); document.querySelectorAll('.nav-link').forEach(a => a.classList.toggle('active', a.dataset.page === page)); history.replaceState(null, '', `#${page}`); }
function resetForm(form) { form.reset(); form.id.value = ''; if (form.dataset.resource === 'Os') document.querySelector('#image-preview').innerHTML = ''; const type = form.dataset.resource; document.querySelector(`#${type.toLowerCase()}-form-title`)?.replaceChildren(document.createTextNode(type === 'Os' ? 'Nova ordem' : `Novo ${labels[type]}`)); form.querySelector('.cancel-edit').hidden = true; }
function edit(type, id) { const item = resources[type].find(x => x.id === Number(id)); const form = document.querySelector(`form[data-resource="${type}"]`); goTo(type === 'Os' ? 'ordens' : type.toLowerCase() + 's'); Object.entries(item).forEach(([key, value]) => { if (form.elements[key]) form.elements[key].value = value; }); document.querySelector(`#${type.toLowerCase()}-form-title`).textContent = `Editar ${labels[type]}`; form.querySelector('.cancel-edit').hidden = false; form.scrollIntoView({ behavior:'smooth', block:'start' }); }

const temaSalvo = localStorage.getItem('senyth-theme');
setTheme(temaSalvo || (window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light'));
document.querySelector('#theme-toggle').addEventListener('click', () => {
  const novoTema = document.documentElement.dataset.theme === 'dark' ? 'light' : 'dark';
  localStorage.setItem('senyth-theme', novoTema);
  setTheme(novoTema);
});
document.querySelectorAll('.nav-link').forEach(link => link.addEventListener('click', () => goTo(link.dataset.page)));
document.querySelectorAll('[data-go]').forEach(button => button.addEventListener('click', () => goTo(button.dataset.go)));
document.addEventListener('click', event => { const button = event.target.closest('[data-edit]'); if (button) edit(button.dataset.edit, button.dataset.id); });
document.querySelectorAll('form[data-resource]').forEach(form => form.addEventListener('submit', async event => { event.preventDefault(); const type = form.dataset.resource, data = Object.fromEntries(new FormData(form)); const id = data.id; const imagens = type === 'Os' ? Array.from(form.imagens.files) : []; delete data.id; delete data.imagens; Object.keys(data).forEach(key => { if (['valor','prazo','idCliente','idServico'].includes(key)) data[key] = Number(data[key]); }); const ordemExistente = resources.Os.find(os => os.id === Number(id)); if (imagens.length + (ordemExistente?.imagens?.length || 0) > 5) return toast('Cada ordem de serviço permite no máximo 5 imagens.', true); try { const resultado = await api(id ? `${type}/${id}` : type, { method: id ? 'PUT' : 'POST', body: JSON.stringify(data) }); if (imagens.length) { const upload = new FormData(); imagens.forEach(imagem => upload.append('imagens', imagem)); const response = await fetch(`/api/Os/${resultado.id}/imagens`, { method: 'POST', body: upload }); if (!response.ok) throw new Error((await response.text()) || 'Não foi possível enviar as imagens.'); } toast(`${labels[type][0].toUpperCase() + labels[type].slice(1)} ${id ? 'atualizado' : 'cadastrado'} com sucesso.`); resetForm(form); await load(); } catch (error) { toast(error.message, true); } }));
document.querySelectorAll('.cancel-edit').forEach(button => button.addEventListener('click', () => resetForm(button.closest('form'))));
document.querySelector('#os-imagens').addEventListener('change', event => { const imagens = Array.from(event.target.files); if (imagens.length > 5) { toast('Selecione no máximo 5 imagens.', true); event.target.value = ''; return; } document.querySelector('#image-preview').innerHTML = imagens.map(imagem => `<img src="${URL.createObjectURL(imagem)}" alt="Prévia da imagem selecionada" />`).join(''); });
document.querySelector('#login-form').addEventListener('submit', async event => {
  event.preventDefault();
  const form = event.currentTarget;
  const button = form.querySelector('button[type="submit"]');
  button.disabled = true; button.textContent = 'Entrando…';
  try {
    const response = await fetch('/api/Auth/login', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(Object.fromEntries(new FormData(form))) });
    if (!response.ok) throw new Error((await response.text()) || 'Não foi possível entrar.');
    showPanel(await response.json());
  } catch (error) {
    showLogin(error.message.replace(/^"|"$/g, ''));
  } finally { button.disabled = false; button.textContent = 'Entrar no painel'; }
});
document.querySelector('#logout-button').addEventListener('click', async () => {
  try { await fetch('/api/Auth/logout', { method: 'POST' }); } finally { showLogin(); }
});
(async () => {
  try {
    const response = await fetch('/api/Auth/me');
    if (!response.ok) return showLogin();
    showPanel(await response.json());
  } catch { showLogin(); }
})();
