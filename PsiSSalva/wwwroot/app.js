const API_URL = '/api';
const MAPTILER_KEY = 'YVA7EMUH9hDcdEpYT5qh';

const BAIRROS_SALVADOR = {
    'Itapuã': [-12.9482, -38.3614],
    'Pituba': [-12.9998, -38.4572],
    'Barra': [-13.0086, -38.5295],
    'Rio Vermelho': [-13.0124, -38.4910],
    'Cabula': [-12.9560, -38.4590],
    'Liberdade': [-12.9456, -38.4975],
    'Caminho das Árvores': [-12.9815, -38.4555]
};

let todosProfissionais = [];
let usuarioAtual = null;
let mapaSalvador = null;
let camadaMarcadores = null;
let mapaPicker = null;
let marcadorPicker = null;

document.addEventListener('DOMContentLoaded', () => {
    configurarTemaInicial();
    carregarProfissionais();

    const token = localStorage.getItem('nossa_token');
    if (token) {
        usuarioAtual = decodificarJwt(token);
        if (usuarioAtual) entrarNoDashboard();
    }
});

function configurarTemaInicial() {
    const salvo = localStorage.getItem('nossa_theme') || 'light';
    aplicarTema(salvo);

    document.getElementById('btnThemeToggle').addEventListener('click', () => {
        const atual = document.documentElement.getAttribute('data-theme');
        aplicarTema(atual === 'light' ? 'dark' : 'light');
    });
}

function aplicarTema(tema) {
    document.documentElement.setAttribute('data-theme', tema);
    localStorage.setItem('nossa_theme', tema);
    document.getElementById('themeIcon').innerHTML = tema === 'light' ? '<i class="bi bi-moon-fill"></i>' : '<i class="bi bi-sun-fill"></i>';
    document.getElementById('themeLabel').textContent = tema === 'light' ? 'Invert Colors' : 'Invert Colors';
}

function irParaInicio() {
    document.getElementById('viewLanding').classList.remove('hidden');
    document.getElementById('viewAuth').classList.add('hidden');
    document.getElementById('viewApp').classList.add('hidden');
    document.getElementById('landingNav').classList.remove('hidden');
    document.getElementById('btnHamburger').classList.add('hidden');
    toggleSidebar(false);
}

function abrirAuth(aba = 'login', rolePreSelecionada = '') {
    document.getElementById('viewLanding').classList.add('hidden');
    document.getElementById('viewApp').classList.add('hidden');
    document.getElementById('viewAuth').classList.remove('hidden');
    alternarAbaAuth(aba);

    if (rolePreSelecionada) {
        const radio = document.querySelector(`input[name="cadRole"][value="${rolePreSelecionada}"]`);
        if (radio) radio.checked = true;
    }
}

function alternarAbaAuth(aba) {
    const isLogin = aba === 'login';
    document.getElementById('tabLogin').classList.toggle('active', isLogin);
    document.getElementById('tabCadastro').classList.toggle('active', !isLogin);
    document.getElementById('formLogin').classList.toggle('hidden', !isLogin);
    document.getElementById('formCadastro').classList.toggle('hidden', isLogin);
}

function preencherDemo(email, senha) {
    document.getElementById('loginEmail').value = email;
    document.getElementById('loginSenha').value = senha;
}

async function loginRapidoAdmin() {
    abrirAuth('login');
    preencherDemo('admin@nossaterapia.com', '123456');
}

async function realizarLogin(e) {
    e.preventDefault();
    const email = document.getElementById('loginEmail').value;
    const senha = document.getElementById('loginSenha').value;

    try {
        const resp = await fetch(`${API_URL}/Auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, senha })
        });
        const data = await resp.json();

        if (!resp.ok) {
            mostrarToast(data.erro || 'E-mail ou senha inválidos.');
            return;
        }

        localStorage.setItem('nossa_token', data.token);
        usuarioAtual = decodificarJwt(data.token);
        mostrarToast(`Bem-vindo(a), ${usuarioAtual.nome}!`);
        entrarNoDashboard();
    } catch {
        mostrarToast('Erro ao conectar com a API.');
    }
}

async function realizarCadastro(e) {
    e.preventDefault();
    const payload = {
        nome: document.getElementById('cadNome').value,
        email: document.getElementById('cadEmail').value,
        telefone: document.getElementById('cadTelefone').value,
        senha: document.getElementById('cadSenha').value,
        role: document.querySelector('input[name="cadRole"]:checked').value
    };

    try {
        const resp = await fetch(`${API_URL}/Auth/registrar`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });
        const data = await resp.json();

        if (!resp.ok) {
            mostrarToast(data.erro || 'Não foi possível cadastrar.');
            return;
        }

        document.getElementById('loginEmail').value = payload.email;
        document.getElementById('loginSenha').value = payload.senha;
        await realizarLogin(new Event('submit'));
    } catch {
        mostrarToast('Erro ao cadastrar usuário.');
    }
}

function alternarVisibilidadeSenha(inputId) {
    const input = document.getElementById(inputId);
    const icon = input.nextElementSibling.querySelector('i');

    if (input.type === 'password') {
        input.type = 'text';
        icon.classList.remove('bi-eye');
        icon.classList.add('bi-eye-slash');
    } else {
        input.type = 'password';
        icon.classList.remove('bi-eye-slash');
        icon.classList.add('bi-eye');
    }
}

function sairDoSistema() {
    localStorage.removeItem('nossa_token');
    usuarioAtual = null;
    toggleSidebar(false);

    const formLogin = document.getElementById('formLogin');
    if (formLogin) formLogin.reset();

    const formCadastro = document.getElementById('formCadastro');
    if (formCadastro) formCadastro.reset();

    const emailInput = document.getElementById('loginEmail');
    const senhaInput = document.getElementById('loginSenha');
    if (emailInput) emailInput.value = '';
    if (senhaInput) senhaInput.value = '';

    trocarPainel('panelCatalogo');

    document.getElementById('guestActions').classList.remove('hidden');
    document.getElementById('userBadge').classList.add('hidden');
    irParaInicio();
    mostrarToast('Você saiu do sistema.');
}

function decodificarJwt(token) {
    try {
        const base64Url = token.split('.')[1];
        const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
        const jsonPayload = decodeURIComponent(
            atob(base64)
                .split('')
                .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
                .join('')
        );
        const payload = JSON.parse(jsonPayload);
        return {
            id: payload.nameid || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
            nome: payload.unique_name || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'],
            email: payload.email || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'],
            role: payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
        };
    } catch {
        return null;
    }
}

async function entrarNoDashboard() {
    document.getElementById('viewLanding').classList.add('hidden');
    document.getElementById('viewAuth').classList.add('hidden');
    document.getElementById('landingNav').classList.add('hidden');
    document.getElementById('guestActions').classList.add('hidden');

    document.getElementById('viewApp').classList.remove('hidden');
    document.getElementById('btnHamburger').classList.remove('hidden');
    document.getElementById('userBadge').classList.remove('hidden');

    document.getElementById('userNameDisplay').textContent = usuarioAtual.nome;
    document.getElementById('userRolePill').textContent = usuarioAtual.role;
    document.getElementById('sidebarUserName').textContent = usuarioAtual.nome;
    document.getElementById('sidebarUserRole').textContent = usuarioAtual.role;
    document.getElementById('sidebarAvatar').textContent = usuarioAtual.nome.charAt(0).toUpperCase();

    const isProf = usuarioAtual.role === 'Profissional';
    const isAdmin = usuarioAtual.role === 'Admin';

    document.getElementById('menuMeuAnuncio').classList.toggle('hidden', !isProf);
    document.getElementById('menuNotifProf').classList.toggle('hidden', !isProf);
    document.getElementById('menuNotifAdmin').classList.toggle('hidden', !isAdmin);
    document.getElementById('menuAdmin').classList.toggle('hidden', !isAdmin);

    trocarPainel('panelCatalogo');
    toggleSidebar(false);

    await carregarProfissionais();
    inicializarMapaSalvador();
}

function toggleSidebar(abrir) {
    const sidebar = document.getElementById('leftSidebar');
    const overlay = document.getElementById('sidebarOverlay');
    const estado = typeof abrir === 'boolean' ? abrir : !sidebar.classList.contains('open');
    sidebar.classList.toggle('open', estado);
    overlay.classList.toggle('hidden', !estado);
}

function trocarPainel(panelId) {
    document.querySelectorAll('.app-panel').forEach(p => p.classList.add('hidden'));
    document.getElementById(panelId).classList.remove('hidden');

    document.querySelectorAll('.menu-item').forEach(m => {
        m.classList.toggle('active', m.dataset.panel === panelId);
    });

    toggleSidebar(false);

    if (panelId === 'panelAgendamentos') carregarAgendamentos();
    if (panelId === 'panelAnuncio') preencherFormularioEdicao();
    if (panelId === 'panelNotifProf') carregarNotificacoesProfissional();
    if (panelId === 'panelNotifAdmin') carregarNotificacoesAdmin();
    if (panelId === 'panelAdmin') carregarDadosAdmin();
}

async function carregarProfissionais() {
    try {
        const resp = await fetch(`${API_URL}/Profissionais`);
        todosProfissionais = await resp.json();

        renderizarLandingCards(todosProfissionais);
        atualizarMetricas(todosProfissionais);
        atualizarOpcoesBairros(todosProfissionais);
        aplicarFiltros();
    } catch (err) {
        console.error('Erro ao buscar profissionais:', err);
    }
}

function renderizarLandingCards(lista) {
    const grid = document.getElementById('landingCardsGrid');
    grid.innerHTML = lista.slice(0, 8).map(p => {
        const iniciais = p.nome.split(' ').map(n => n[0]).slice(0, 2).join('').toUpperCase();
        return `
            <article class="landing-pro-card">
                <div class="pro-card-top">
                    <div class="initials-box">${iniciais}</div>
                    <div>
                        <h3>${p.nome}</h3>
                        <small class="ad-sub">${p.categoria} • ${p.registroProfissional}</small>
                    </div>
                </div>
                <p class="ad-bio">${p.bio || 'Atendimento psicológico acolhedor e acessível.'}</p>
                <div class="tags-row">
                    <span class="tag-pill">${p.especialidade}</span>
                    ${p.terapiaCasal ? '<span class="tag-pill">Terapia de Casal</span>' : ''}
                    <span class="tag-pill">${p.cidade || 'Salvador - BA'}</span>
                </div>
                <div style="margin-top:auto; padding-top:10px; border-top:1px solid var(--border-color); display:flex; justify-content:space-between; align-items:center;">
                    <small class="ad-sub">${p.atendimentoOnline ? '<i class="bi bi-laptop"></i> Online' : ''} ${p.atendimentoPresencial ? '<i class="bi bi-geo-alt-fill"></i> Presencial' : ''}</small>
                    <button class="btn btn-primary" onclick="abrirAuth('login')">Ver detalhes</button>
                </div>
            </article>
        `;
    }).join('');
}

function atualizarMetricas(lista) {
    document.getElementById('statTotalAnuncios').textContent = lista.length;
    if (lista.length > 0) {
        const menor = Math.min(...lista.map(p => p.valorSessao));
        document.getElementById('statMenorValor').textContent = `R$ ${menor}`;
    }
}

function atualizarSliderValor() {
    const val = document.getElementById('filtroValorMax').value;
    document.getElementById('valorMaxLabel').textContent = `R$ ${val}`;
    aplicarFiltros();
}

function aplicarFiltros() {
    const termo = document.getElementById('filtroTermo').value.toLowerCase();
    const categoria = document.getElementById('filtroCategoria').value;
    const modalidade = document.getElementById('filtroModalidade').value;
    const bairro = document.getElementById('filtroBairro').value.toLowerCase();
    const valorMax = parseFloat(document.getElementById('filtroValorMax').value);
    const casal = document.getElementById('filtroCasal').checked;

    const filtrados = todosProfissionais.filter(p => {
        const matchTermo = !termo ||
            p.nome.toLowerCase().includes(termo) ||
            p.especialidade.toLowerCase().includes(termo) ||
            (p.cidade && p.cidade.toLowerCase().includes(termo)) ||
            (p.nomeAgenciaOuClinica && p.nomeAgenciaOuClinica.toLowerCase().includes(termo));

        const matchCat = !categoria || p.categoria === categoria;
        const matchMod = !modalidade ||
            (modalidade === 'online' && p.atendimentoOnline) ||
            (modalidade === 'presencial' && p.atendimentoPresencial);
        const matchBairro = !bairro || (p.cidade && p.cidade.toLowerCase().includes(bairro));
        const matchValor = p.valorSessao <= valorMax;
        const matchCasal = !casal || p.terapiaCasal;

        return matchTermo && matchCat && matchMod && matchBairro && matchValor && matchCasal;
    });

    document.getElementById('contadorResultados').textContent = `${filtrados.length} anúncios encontrados`;
    renderizarCatalogo(filtrados);
    atualizarMarcadoresMapa(filtrados);
}

function renderizarCatalogo(lista) {
    const grid = document.getElementById('catalogoGrid');
    if (lista.length === 0) {
        grid.innerHTML = `<p class="ad-sub">Nenhum consultório ou profissional encontrado com esses filtros.</p>`;
        return;
    }

    grid.innerHTML = lista.map(p => `
        <article class="ad-card">
            <div class="ad-card-banner">
                <div>
                    <span class="badge-type">${p.tipoVinculo === 'Agencia' ? 'Clínica / Agência' : 'Consultório Próprio'}</span>
                    <div style="font-size:0.78rem; margin-top:6px; opacity:0.9;">${p.categoria} • ${p.registroProfissional}</div>
                </div>
                <span class="price-badge">R$ ${p.valorSessao}/sessão</span>
            </div>
            <div class="ad-card-body">
                <h3>${p.nomeAgenciaOuClinica || p.nome}</h3>
                <div class="ad-sub"><strong>Profissional:</strong> ${p.nome}</div>
                <div class="ad-sub"><i class="bi bi-geo-alt-fill"></i> ${p.cidade || 'Salvador'} • <i class="bi bi-telephone-fill"></i> ${p.telefone || 'Contato na plataforma'}</div>
                <p class="ad-bio">${p.bio || ''}</p>
                <div class="tags-row">
                    <span class="tag-pill">${p.especialidade}</span>
                    ${p.atendimentoOnline ? '<span class="tag-pill">Online</span>' : ''}
                    ${p.atendimentoPresencial ? '<span class="tag-pill">Presencial</span>' : ''}
                    ${p.terapiaCasal ? '<span class="tag-pill">Terapia de Casal</span>' : ''}
                </div>
            </div>
            <div class="ad-card-footer">
                <button class="btn btn-primary btn-block" onclick="abrirDetalhesAnuncio(${p.id})">Ver Detalhes e Agendar</button>
            </div>
        </article>
    `).join('');
}

function abrirDetalhesAnuncio(id) {
    const p = todosProfissionais.find(item => item.id === id);
    if (!p) return;

    const telLimpo = (p.telefone || '').replace(/\D/g, '');
    const linkWhats = `https://wa.me/55${telLimpo}?text=${encodeURIComponent(`Olá ${p.nome}, encontrei seu perfil na noSSA Terapia e gostaria de saber mais sobre as sessões.`)}`;

    const ehMeuAnuncio = usuarioAtual && (
        (p.usuarioId && String(p.usuarioId) === String(usuarioAtual.id)) ||
        (p.nome && p.nome.trim().toLowerCase() === usuarioAtual.nome.trim().toLowerCase())
    );

    document.getElementById('modalConteudo').innerHTML = `
        <span class="badge-type">${p.categoria} • ${p.registroProfissional}</span>
        <h2 style="margin:10px 0 4px;">${p.nomeAgenciaOuClinica || p.nome}</h2>
        <p class="ad-sub"><strong>Terapeuta responsável:</strong> ${p.nome}</p>
        <p style="font-size:1.3rem; font-weight:800; color:var(--verde-eucalipto); margin:12px 0;">
            R$ ${p.valorSessao} <small style="font-size:0.85rem; font-weight:500;">por sessão</small>
        </p>
        <p style="margin-bottom:14px;">${p.bio || ''}</p>

        <div class="tags-row" style="margin-bottom:16px;">
            <span class="tag-pill">Especialidade: ${p.especialidade}</span>
            <span class="tag-pill">Vínculo: ${p.tipoVinculo === 'Agencia' ? 'Clínica/Agência' : 'Consultório Próprio'}</span>
            ${p.terapiaCasal ? '<span class="tag-pill"><i class="bi bi-people-fill"></i> Atende Casal</span>' : ''}
        </div>

        <p class="ad-sub" style="margin-bottom:18px;">
            <strong>Endereço:</strong> ${p.endereco || 'Atendimento Online'} (${p.cidade || 'Salvador'})<br>
            <strong>Contato direto:</strong> ${p.telefone || 'Não informado'}
        </p>

        <hr style="border:none; border-top:1px solid var(--border-color); margin:16px 0;" />

        ${ehMeuAnuncio ? `
            <div style="margin-top:12px;">
                <p class="ad-sub" style="margin-bottom:10px;">Este é o seu anúncio publicado.</p>
                <button type="button" class="btn btn-primary btn-block" onclick="fecharModalDetalhes(); trocarPainel('panelAnuncio');">
                    <i class="bi bi-pencil-square"></i> Editar Meu Anúncio
                </button>
            </div>
        ` : `
            <h3 style="margin-bottom:10px;">Agendar Sessão</h3>
            <form onsubmit="confirmarAgendamento(event, ${p.id})">
                <label>Data e Horário</label>
                <input type="datetime-local" id="agDataHora" required />

                <div style="display:grid; grid-template-columns:1fr 1fr; gap:10px;">
                    <div>
                        <label>Modalidade</label>
                        <select id="agModalidade">
                            ${p.atendimentoOnline ? '<option value="Online">Online</option>' : ''}
                            ${p.atendimentoPresencial ? '<option value="Presencial">Presencial (Salvador)</option>' : ''}
                        </select>
                    </div>
                    <div>
                        <label>Tipo de Terapia</label>
                        <select id="agTipo">
                            <option value="Individual">Individual</option>
                            ${p.terapiaCasal ? '<option value="Casal">Terapia de Casal</option>' : ''}
                        </select>
                    </div>
                </div>

                <label>Observações (opcional)</label>
                <input type="text" id="agObs" placeholder="Ex: Primeira sessão, preferência de horário..." />

                <div style="display:flex; gap:10px; flex-wrap:wrap; margin-top:8px;">
                    <button type="submit" class="btn btn-primary" style="flex:1;">Confirmar Agendamento</button>
                    <a href="${linkWhats}" target="_blank" class="btn btn-secondary"><i class="bi bi-whatsapp"></i> WhatsApp</a>
                </div>
            </form>
        `}
    `;

    const inputData = document.getElementById('agDataHora');
    if (inputData) {
        const agora = new Date();
        const maxData = new Date();
        maxData.setMonth(maxData.getMonth() + 6);
        const toLocalISO = d => new Date(d.getTime() - d.getTimezoneOffset() * 60000).toISOString().slice(0, 16);
        inputData.min = toLocalISO(agora);
        inputData.max = toLocalISO(maxData);
    }

    document.getElementById('modalDetalhes').classList.remove('hidden');
}

function fecharModalDetalhes() {
    document.getElementById('modalDetalhes').classList.add('hidden');
}

function fecharModalSeFora(e) {
    if (e.target.id === 'modalDetalhes') fecharModalDetalhes();
}

async function confirmarAgendamento(e, profissionalId) {
    e.preventDefault();
    const token = localStorage.getItem('nossa_token');
    const payload = {
        profissionalId,
        dataHora: document.getElementById('agDataHora').value,
        modalidade: document.getElementById('agModalidade').value,
        tipoSessao: document.getElementById('agTipo').value,
        observacoes: document.getElementById('agObs').value
    };

    const resp = await fetch(`${API_URL}/Agendamentos`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${token}`
        },
        body: JSON.stringify(payload)
    });

    const data = await resp.json();
    if (!resp.ok) {
        mostrarToast(data.erro || 'Apenas contas de Cliente ou Admin podem agendar.');
        return;
    }

    fecharModalDetalhes();
    mostrarToast('Agendamento solicitado com sucesso!');
}

function inicializarMapaPicker(latInicial = -12.9777, lngInicial = -38.4550) {
    setTimeout(() => {
        if (!mapaPicker) {
            mapaPicker = L.map('mapaPicker', {
                center: [latInicial, lngInicial],
                zoom: 12
            });
            L.tileLayer(`https://api.maptiler.com/maps/streets-v2/{z}/{x}/{y}.png?key=${MAPTILER_KEY}`, {
                attribution: '&copy; MapTiler &copy; OpenStreetMap'
            }).addTo(mapaPicker);

            mapaPicker.on('click', async (e) => {
                const { lat, lng } = e.latlng;
                posicionarMarcadorPicker(lat, lng);
                await preencherEnderecoPorCoordenadas(lat, lng);
            });
        } else {
            mapaPicker.setView([latInicial, lngInicial], 14);
            mapaPicker.invalidateSize();
        }
        posicionarMarcadorPicker(latInicial, lngInicial);
    }, 200);
}

function posicionarMarcadorPicker(lat, lng) {
    document.getElementById('profLat').value = lat;
    document.getElementById('profLng').value = lng;
    if (marcadorPicker) {
        marcadorPicker.setLatLng([lat, lng]);
    } else if (mapaPicker) {
        marcadorPicker = L.marker([lat, lng]).addTo(mapaPicker);
    }
}

async function buscarPorCep() {
    const cep = document.getElementById('profCep').value.replace(/\D/g, '');
    if (cep.length !== 8) return;

    try {
        const resp = await fetch(`https://viacep.com.br/ws/${cep}/json/`);
        const dados = await resp.json();
        if (dados.erro) {
            mostrarToast('CEP não encontrado.');
            return;
        }
        if (dados.bairro) document.getElementById('profBairro').value = dados.bairro;
        const rua = [dados.logradouro, dados.complemento].filter(Boolean).join(', ');
        if (rua) document.getElementById('profEndereco').value = rua;

        const query = encodeURIComponent(`${dados.logradouro}, ${dados.bairro}, Salvador, Bahia, Brasil`);
        const geoResp = await fetch(`https://nominatim.openstreetmap.org/search?format=json&q=${query}`);
        const geo = await geoResp.json();
        if (geo.length > 0) {
            const lat = parseFloat(geo[0].lat);
            const lng = parseFloat(geo[0].lon);
            if (mapaPicker) mapaPicker.setView([lat, lng], 16);
            posicionarMarcadorPicker(lat, lng);
        }
    } catch {
        mostrarToast('Erro ao consultar CEP.');
    }
}

async function preencherEnderecoPorCoordenadas(lat, lng) {
    try {
        const resp = await fetch(`https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lng}`);
        const dados = await resp.json();
        if (dados.address) {
            const bairro = dados.address.suburb || dados.address.neighbourhood || dados.address.city_district || '';
            const rua = [dados.address.road, dados.address.house_number].filter(Boolean).join(', ');
            if (bairro) document.getElementById('profBairro').value = bairro;
            if (rua) document.getElementById('profEndereco').value = rua;
            if (dados.address.postcode) document.getElementById('profCep').value = dados.address.postcode;
        }
    } catch {
        mostrarToast('Não foi possível obter o endereço desse ponto.');
    }
}

function preencherFormularioEdicao() {
    const meuAnuncio = todosProfissionais.find(p =>
        (p.usuarioId && String(p.usuarioId) === String(usuarioAtual.id)) ||
        (p.nome && p.nome.trim().toLowerCase() === usuarioAtual.nome.trim().toLowerCase())
    );
    if (!meuAnuncio) {
        inicializarMapaPicker();
        return;
    }

    document.getElementById('profCategoria').value = meuAnuncio.categoria || 'Psicologo';
    document.getElementById('profRegistro').value = meuAnuncio.registroProfissional || '';
    document.getElementById('profVinculo').value = meuAnuncio.tipoVinculo || 'ConsultorioProprio';
    document.getElementById('profClinica').value = meuAnuncio.nomeAgenciaOuClinica || '';
    document.getElementById('profEspecialidade').value = meuAnuncio.especialidade || '';
    document.getElementById('profValor').value = meuAnuncio.valorSessao ?? '';
    document.getElementById('profEndereco').value = meuAnuncio.endereco || '';
    document.getElementById('profOnline').checked = !!meuAnuncio.atendimentoOnline;
    document.getElementById('profPresencial').checked = !!meuAnuncio.atendimentoPresencial;
    document.getElementById('profCasal').checked = !!meuAnuncio.terapiaCasal;
    document.getElementById('profBio').value = meuAnuncio.bio || '';

    const bairroLimpo = (meuAnuncio.cidade || '').replace('Salvador - ', '').trim();
    document.getElementById('profBairro').value = bairroLimpo;

    const lat = meuAnuncio.latitude || -12.9777;
    const lng = meuAnuncio.longitude || -38.4550;
    inicializarMapaPicker(lat, lng);
}

async function salvarAnuncioProfissional(e) {
    e.preventDefault();
    const token = localStorage.getItem('nossa_token');
    const latInput = parseFloat(document.getElementById('profLat').value);
    const lngInput = parseFloat(document.getElementById('profLng').value);
    const bairro = document.getElementById('profBairro').value.trim();
    const coords = (!isNaN(latInput) && !isNaN(lngInput))
        ? [latInput, lngInput]
        : (BAIRROS_SALVADOR[bairro] || [-12.9714, -38.5014]);

    const payload = {
        categoria: document.getElementById('profCategoria').value,
        registroProfissional: document.getElementById('profRegistro').value,
        tipoVinculo: document.getElementById('profVinculo').value,
        nomeAgenciaOuClinica: document.getElementById('profClinica').value,
        especialidade: document.getElementById('profEspecialidade').value,
        valorSessao: parseFloat(document.getElementById('profValor').value),
        atendimentoOnline: document.getElementById('profOnline').checked,
        atendimentoPresencial: document.getElementById('profPresencial').checked,
        terapiaCasal: document.getElementById('profCasal').checked,
        endereco: document.getElementById('profEndereco').value,
        cidade: `Salvador - ${bairro}`,
        latitude: coords[0],
        longitude: coords[1],
        bio: document.getElementById('profBio').value
    };

    const resp = await fetch(`${API_URL}/Profissionais/meu-perfil`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${token}`
        },
        body: JSON.stringify(payload)
    });

    if (resp.ok) {
        mostrarToast('Anúncio salvo e publicado no catálogo!');
        await carregarProfissionais();
        trocarPainel('panelCatalogo');
    } else {
        mostrarToast('Erro ao salvar anúncio.');
    }
}

function atualizarOpcoesBairros(lista) {
    const select = document.getElementById('filtroBairro');
    if (!select) return;

    const valorAtual = select.value;
    const bairrosUnicos = [...new Set(
        lista
            .map(p => (p.cidade || '').replace('Salvador - ', '').trim())
            .filter(Boolean)
    )].sort((a, b) => a.localeCompare(b, 'pt-BR'));

    select.innerHTML = `<option value="">Todos os bairros (Salvador)</option>` +
        bairrosUnicos.map(b => `<option value="${b}">${b}</option>`).join('');

    if (bairrosUnicos.includes(valorAtual)) {
        select.value = valorAtual;
    }
}

async function carregarAgendamentos() {
    const token = localStorage.getItem('nossa_token');
    const resp = await fetch(`${API_URL}/Agendamentos/meus`, {
        headers: { 'Authorization': `Bearer ${token}` }
    });
    const lista = await resp.json();
    const box = document.getElementById('listaAgendamentos');

    if (lista.length === 0) {
        box.innerHTML = `<p class="ad-sub">Nenhum agendamento registrado até o momento.</p>`;
        return;
    }

    box.innerHTML = lista.map(a => {
        const statusClass = a.status === 'Recusado'
            ? 'status-recusado'
            : (a.status === 'Confirmado' ? 'status-confirmado' : '');

        return `
        <div class="list-row-card">
            <div>
                <strong>${a.profissional || usuarioAtual.nome}</strong> • <span class="role-pill ${statusClass}">${a.status}</span>
                <div class="ad-sub">Paciente: ${a.cliente || usuarioAtual.nome} | Data: ${new Date(a.dataHora).toLocaleString('pt-BR')}</div>
                <div class="ad-sub">${a.modalidade} • ${a.tipoSessao} • R$ ${a.valor}</div>
            </div>
            ${usuarioAtual.role !== 'Cliente' && a.status === 'Pendente' ? `
                <div style="display:flex; gap:8px; flex-wrap:wrap;">
                    <button class="btn btn-primary" onclick="confirmarStatusAgendamento(${a.id})">Confirmar</button>
                    <button class="btn btn-danger" onclick="recusarStatusAgendamento(${a.id})">Recusar</button>
                </div>
            ` : ''}
        </div>
        `;
    }).join('');
}

async function confirmarStatusAgendamento(id) {
    const token = localStorage.getItem('nossa_token');
    await fetch(`${API_URL}/Agendamentos/${id}/status`, {
        method: 'PATCH',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${token}`
        },
        body: JSON.stringify('Confirmado')
    });
    carregarAgendamentos();
    mostrarToast('Agendamento confirmado!');
}

async function carregarNotificacoesProfissional() {
    const token = localStorage.getItem('nossa_token');
    const resp = await fetch(`${API_URL}/Agendamentos/meus`, {
        headers: { 'Authorization': `Bearer ${token}` }
    });
    const lista = await resp.json();
    const box = document.getElementById('listaNotifProf');

    if (!Array.isArray(lista) || lista.length === 0) {
        box.innerHTML = `<div class="list-row-card"><p class="ad-sub">Nenhuma notificação de agendamento recebida ainda.</p></div>`;
        return;
    }

    box.innerHTML = lista.map(a => {
        const statusClass = a.status === 'Recusado'
            ? 'status-recusado'
            : (a.status === 'Confirmado' ? 'status-confirmado' : '');

        return `
        <div class="list-row-card" style="flex-direction:column; align-items:flex-start;">
            <div style="width:100%; display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:8px;">
                <strong><i class="bi bi-bell-fill"></i> Novo agendamento de ${a.cliente || 'Cliente'}</strong>
                <span class="role-pill ${statusClass}">${a.status}</span>
            </div>
            ${a.telefoneCliente ? `<div class="ad-sub"><strong>WhatsApp do Cliente:</strong> ${a.telefoneCliente}</div>` : ''}
            <div class="ad-sub">
                <strong>Data/Hora:</strong> ${new Date(a.dataHora).toLocaleString('pt-BR')} |
                <strong>Modalidade:</strong> ${a.modalidade} |
                <strong>Tipo:</strong> ${a.tipoSessao} |
                <strong>Valor:</strong> R$ ${a.valor}
            </div>
            ${a.observacoes ? `<div class="ad-sub"><strong>Obs.:</strong> ${a.observacoes}</div>` : ''}
            ${a.status === 'Pendente' ? `
                <div style="display:flex; gap:8px; margin-top:6px; flex-wrap:wrap;">
                    <button class="btn btn-primary" onclick="confirmarStatusAgendamento(${a.id});">
                        Confirmar Agendamento
                    </button>
                    <button class="btn btn-danger" onclick="recusarStatusAgendamento(${a.id});">
                        Recusar Agendamento
                    </button>
                </div>
            ` : ''}
        </div>
        `;
    }).join('');
}

function recusarStatusAgendamento(id) {
    const conteudo = document.getElementById('modalConteudo');
    conteudo.innerHTML = `
        <div style="text-align:center; padding: 10px 6px;">
            <div style="font-size: 2.5rem; color: #B83B3B; margin-bottom: 10px;">
                <i class="bi bi-exclamation-triangle-fill"></i>
            </div>
            <h2 style="margin-bottom: 8px;">Recusar agendamento?</h2>
            <p class="auth-desc" style="margin-bottom: 20px;">
                Tem certeza que deseja recusar este agendamento? O cliente verá o status como <strong>Recusado</strong>.
            </p>
            <div style="display:flex; gap:10px; justify-content:center; flex-wrap:wrap;">
                <button type="button" class="btn btn-outline" onclick="fecharModalDetalhes()">Cancelar</button>
                <button type="button" class="btn btn-danger" onclick="confirmarRecusaAgendamento(${id})">Sim, recusar</button>
            </div>
        </div>
    `;
    document.getElementById('modalDetalhes').classList.remove('hidden');
}

async function confirmarRecusaAgendamento(id) {
    fecharModalDetalhes();

    const token = localStorage.getItem('nossa_token');
    const resp = await fetch(`${API_URL}/Agendamentos/${id}/status`, {
        method: 'PATCH',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${token}`
        },
        body: JSON.stringify('Recusado')
    });

    if (resp.ok) {
        mostrarToast('Agendamento recusado.');
        await carregarNotificacoesProfissional();
        await carregarAgendamentos();
    } else {
        mostrarToast('Erro ao recusar agendamento.');
    }
}

async function carregarNotificacoesAdmin() {
    await carregarProfissionais();
    const box = document.getElementById('listaNotifAdmin');

    if (todosProfissionais.length === 0) {
        box.innerHTML = `<div class="list-row-card"><p class="ad-sub">Nenhum anúncio cadastrado no momento.</p></div>`;
        return;
    }

    const recentes = [...todosProfissionais].sort((a, b) => b.id - a.id);
    box.innerHTML = recentes.map(p => `
        <div class="list-row-card" style="flex-direction:column; align-items:flex-start;">
            <strong><i class="bi bi-megaphone-fill"></i> Um novo anúncio foi adicionado no site:</strong>
            <div class="ad-sub">
                <strong>Consultório/Clínica:</strong> ${p.nomeAgenciaOuClinica || p.nome} |
                <strong>Profissional:</strong> ${p.nome} (${p.categoria} • ${p.registroProfissional})
            </div>
            <div class="ad-sub">
                <strong>Local:</strong> ${p.cidade || 'Salvador'} |
                <strong>Especialidade:</strong> ${p.especialidade} |
                <strong>Valor:</strong> R$ ${p.valorSessao}/sessão |
                <strong>Contato:</strong> ${p.telefone || 'Não informado'}
            </div>
        </div>
    `).join('');
}

async function carregarDadosAdmin() {
    const token = localStorage.getItem('nossa_token');
    const resp = await fetch(`${API_URL}/Usuarios`, {
        headers: { 'Authorization': `Bearer ${token}` }
    });
    const usuarios = await resp.json();

    document.getElementById('adminUsuariosList').innerHTML = usuarios.map(u => `
        <div class="list-row-card">
            <div>
                <strong>${u.nome}</strong> <span class="role-pill">${u.role}</span>
                <div class="ad-sub">${u.email} • ${u.telefone || ''}</div>
            </div>
            ${u.role !== 'Admin' ? `<button class="btn btn-danger" onclick="adminDeletarUsuario(${u.id})">Excluir</button>` : ''}
        </div>
    `).join('');

    document.getElementById('adminAnunciosList').innerHTML = todosProfissionais.map(p => `
        <div class="list-row-card">
            <div>
                <strong>${p.nomeAgenciaOuClinica || p.nome}</strong>
                <div class="ad-sub">${p.cidade} • R$ ${p.valorSessao}</div>
            </div>
            <button class="btn btn-danger" onclick="adminDeletarAnuncio(${p.id})">Remover</button>
        </div>
    `).join('');
}

async function adminDeletarUsuario(id) {
    const token = localStorage.getItem('nossa_token');
    await fetch(`${API_URL}/Usuarios/${id}`, {
        method: 'DELETE',
        headers: { 'Authorization': `Bearer ${token}` }
    });
    mostrarToast('Usuário removido.');
    carregarDadosAdmin();
}

async function adminDeletarAnuncio(id) {
    const token = localStorage.getItem('nossa_token');
    await fetch(`${API_URL}/Profissionais/${id}`, {
        method: 'DELETE',
        headers: { 'Authorization': `Bearer ${token}` }
    });
    mostrarToast('Anúncio removido.');
    await carregarProfissionais();
    carregarDadosAdmin();
}

function inicializarMapaSalvador() {
    if (mapaSalvador) {
        setTimeout(() => mapaSalvador.invalidateSize(), 200);
        return;
    }

    const limitesSalvador = L.latLngBounds(
        [-13.0350, -38.5600],
        [-12.8200, -38.3000]
    );

    mapaSalvador = L.map('salvadorMap', {
        center: [-12.9777, -38.4550],
        zoom: 12,
        minZoom: 11,
        maxBounds: limitesSalvador,
        maxBoundsViscosity: 1.0
    });

    L.tileLayer(`https://api.maptiler.com/maps/streets-v2/{z}/{x}/{y}.png?key=${MAPTILER_KEY}`, {
        attribution: '&copy; MapTiler &copy; OpenStreetMap'
    }).addTo(mapaSalvador);

    camadaMarcadores = L.layerGroup().addTo(mapaSalvador);
    atualizarMarcadoresMapa(todosProfissionais);

    camadaMarcadores = L.layerGroup().addTo(mapaSalvador);
    atualizarMarcadoresMapa(todosProfissionais);
    carregarPontosExternosMapa();
}

function atualizarMarcadoresMapa(lista) {
    if (!camadaMarcadores) return;
    camadaMarcadores.clearLayers();

    lista.forEach(p => {
        if (p.atendimentoPresencial && p.latitude && p.longitude) {
            const marker = L.marker([p.latitude, p.longitude]);
            marker.bindPopup(`
                <strong>${p.nomeAgenciaOuClinica || p.nome}</strong><br>
                ${p.cidade} • <b>R$ ${p.valorSessao}</b><br>
                <button onclick="abrirDetalhesAnuncio(${p.id})" style="margin-top:6px; padding:4px 10px; background:#173D3A; color:#F3EDE0; border:none; border-radius:6px; cursor:pointer;">
                    Ver / Agendar
                </button>
            `);
            camadaMarcadores.addLayer(marker);
        }
    });
}

function mudarTamanhoMapa(tamanho) {
    const widget = document.getElementById('mapWidget');
    widget.classList.remove('map-large', 'map-medium', 'map-mini');
    widget.classList.add(`map-${tamanho}`);

    if (mapaSalvador && tamanho !== 'mini') {
        setTimeout(() => mapaSalvador.invalidateSize(), 260);
    }
}

function mostrarToast(msg) {
    const toast = document.getElementById('toast');
    toast.textContent = msg;
    toast.classList.remove('hidden');
    setTimeout(() => toast.classList.add('hidden'), 3200);
} 

let pontosExternosCache = [];

async function carregarPontosExternosMapa() {
    if (!mapaSalvador) return;

    try {
        const resp = await fetch('saude_mental_salvador.json');
        if (!resp.ok) return;

        const geojson = await resp.json();
        pontosExternosCache = geojson.features || [];

        L.geoJSON(geojson, {
            pointToLayer: (feature, latlng) => {
                return L.circleMarker(latlng, {
                    radius: 6,
                    fillColor: '#739D91',
                    color: '#173D3A',
                    weight: 2,
                    opacity: 1,
                    fillOpacity: 0.85
                });
            },
            onEachFeature: (feature, layer) => {
                const index = pontosExternosCache.indexOf(feature);
                const props = feature.properties || {};
                const nome = props.name || 'Local de Saúde Mental';
                const bairro = props['addr:suburb'] || 'Salvador - BA';

                layer.bindPopup(`
                    <strong>${nome}</strong><br>
                    <small>${bairro}</small><br>
                    <button onclick="abrirDetalhesPontoExterno(${index})" style="margin-top:6px; padding:4px 10px; background:#173D3A; color:#F3EDE0; border:none; border-radius:6px; cursor:pointer; width:100%;">
                        Ver Detalhes
                    </button>
                `);
            }
        }).addTo(mapaSalvador);
    } catch (err) {
        console.error('Erro ao carregar pontos externos do mapa:', err);
    }
}

function abrirDetalhesPontoExterno(index) {
    const feature = pontosExternosCache[index];
    if (!feature) return;

    const props = feature.properties || {};
    const coords = feature.geometry?.coordinates || [];
    const lng = coords[0];
    const lat = coords[1];

    const nome = props.name || 'Local de Saúde Mental';
    const rua = props['addr:street'] || '';
    const numero = props['addr:housenumber'] || '';
    const bairro = props['addr:suburb'] || 'Salvador - BA';
    const endereco = rua ? `${rua}${numero ? ', ' + numero : ''} - ${bairro}` : bairro;

    const telefone = props.phone || props['contact:phone'] || '';
    const horario = props.opening_hours || '';
    const site = props.website || props['contact:website'] || '';
    const tipo = props.healthcare || props.amenity || props.office || 'Saúde Mental';

    const linkMaps = `https://www.google.com/maps/search/?api=1&query=${lat},${lng}`;
    const linkGoogle = `https://www.google.com/search?q=${encodeURIComponent(nome + ' Salvador BA')}`;

    document.getElementById('modalConteudo').innerHTML = `
        <span class="badge-type">Rede Pública / Externa</span>
        <h2 style="margin:10px 0 6px;">${nome}</h2>
        <p class="ad-sub" style="margin-bottom:14px;">
            <i class="bi bi-geo-alt-fill"></i> ${endereco}
        </p>

        <div class="tags-row" style="margin-bottom:16px;">
            <span class="tag-pill">${tipo}</span>
            <span class="tag-pill">Fonte: OpenStreetMap</span>
        </div>

        ${telefone ? `<p class="ad-sub" style="margin-bottom:8px;"><strong><i class="bi bi-telephone-fill"></i> Telefone:</strong> ${telefone}</p>` : ''}
        ${horario ? `<p class="ad-sub" style="margin-bottom:8px;"><strong><i class="bi bi-clock-fill"></i> Horário:</strong> ${horario}</p>` : ''}

        <hr style="border:none; border-top:1px solid var(--border-color); margin:16px 0;" />

        <div style="display:flex; flex-direction:column; gap:10px;">
            ${site ? `
                <a href="${site}" target="_blank" rel="noopener" class="btn btn-primary btn-block">
                    <i class="bi bi-globe"></i> Acessar Site Oficial
                </a>
            ` : ''}
            <a href="${linkMaps}" target="_blank" rel="noopener" class="btn btn-secondary btn-block">
                <i class="bi bi-map-fill"></i> Ver Rota no Google Maps
            </a>
            <a href="${linkGoogle}" target="_blank" rel="noopener" class="btn btn-outline btn-block">
                <i class="bi bi-search"></i> Buscar Contato e Informações no Google
            </a>
        </div>
    `;

    document.getElementById('modalDetalhes').classList.remove('hidden');
}