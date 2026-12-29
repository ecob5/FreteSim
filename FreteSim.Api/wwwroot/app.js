const el = (id) => document.getElementById(id);
const form = el('formulario');
const campos = [...form.querySelectorAll('input')];
const moeda = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' });
const numero = new Intl.NumberFormat('pt-BR', { maximumFractionDigits: 3 });
const data = new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short' });
const porPagina = 8;
let atual = null;
let pagina = 1;
let carregamento;
let salvando = false;

const cep = (valor) =>
  valor
    .replace(/\D/g, '')
    .slice(0, 8)
    .replace(/^(\d{5})(\d)/, '$1-$2');
const dias = (prazo) => (prazo === 1 ? '1 dia' : prazo + ' dias');
const icone = (nome) => '<svg aria-hidden="true"><use href="#' + nome + '"/></svg>';

async function requisicao(url, opcoes) {
  const resposta = await fetch(url, opcoes);
  const corpo = await resposta.json().catch(() => null);
  if (!resposta.ok || !corpo) {
    const erro = new Error(corpo?.title || 'Não foi possível concluir a solicitação.');
    erro.campos = corpo?.errors;
    throw erro;
  }
  return corpo;
}

function limparErros() {
  el('aviso').hidden = true;
  form.querySelectorAll('small').forEach((item) => item.remove());
  campos.forEach((campo) => {
    campo.removeAttribute('aria-invalid');
    campo.removeAttribute('aria-describedby');
  });
}

function erroCampo(campo, mensagem) {
  const aviso = document.createElement('small');
  aviso.id = 'erro-' + campo.name;
  aviso.textContent = mensagem;
  campo.setAttribute('aria-invalid', 'true');
  campo.setAttribute('aria-describedby', aviso.id);
  campo.closest('label').append(aviso);
}

function mostrarErro(erro) {
  if (erro.name === 'AbortError') return;
  el('aviso').hidden = false;
  el('aviso').textContent =
    erro instanceof TypeError
      ? 'Não foi possível acessar a API. Confira a conexão e tente novamente.'
      : erro.message;
  for (const [chave, mensagens] of Object.entries(erro.campos || {})) {
    const campo = campos.find((c) => c.name === chave);
    if (campo) erroCampo(campo, mensagens[0]);
  }
  form.querySelector('[aria-invalid]')?.focus();
}

function preencher(dados) {
  for (const campo of campos) {
    const valor = dados[campo.name];
    campo.value = campo.name.startsWith('cep') ? cep(valor) : numero.format(valor).replaceAll('.', '');
  }
}

function lerEncomenda() {
  const dados = {};
  for (const campo of campos) {
    const valor = campo.value.trim();
    if (campo.name.startsWith('cep')) {
      if (valor.length !== 9) erroCampo(campo, 'Digite os oito números do CEP.');
      dados[campo.name] = valor;
    } else {
      const normalizado = valor.replace(',', '.');
      if (!/^\d+(\.\d+)?$/.test(normalizado) || !Number.isFinite(Number(normalizado)))
        erroCampo(campo, 'Informe um número válido.');
      dados[campo.name] = Number(normalizado);
    }
  }
  const invalido = form.querySelector('[aria-invalid]');
  if (invalido) invalido.focus();
  return invalido ? null : dados;
}

// As marcas são ilustrações locais. Para novos cadastros, use as iniciais.
const marcas = {
  'Rota Serena': ['#e4f6ed', '#12865d', 'M3 24 14 5h6L9 24Zm10 0 6-10 3 5-3 5Zm9-17 10 17h-7l-6-11Z'],
  'Via Cedro': ['#eeebff', '#6951d8', 'M1 7h7l7 13 7-13h8L19 26h-8Zm10 0h8l-4 8Z'],
  'Ponte Azul': [
    '#e4f0ff',
    '#2174d8',
    'M2 25V12l9-6v19H7V14l-1 1v10Zm12 0V4h4v21Zm7-19 9 6v13h-4V15l-1-1v11h-4Z',
  ],
  'Vento Sul': ['#ffede3', '#ed571d', 'M1 10h17l-5 5H5Zm7 7h14l-5 5h-5ZM23 4h9L16 29h-5l9-13h-5Z'],
};

function desenharOfertas() {
  if (!atual) return;
  const porPreco = el('ordem').value === 'preco';
  // Apenas a ordem muda. Os preços, prazos e destaques vêm da API.
  const opcoes = [...atual.opcoes].sort((a, b) => {
    const preco = a.valorFrete - b.valorFrete;
    const prazo = a.prazoDias - b.prazoDias;
    return (porPreco ? preco || prazo : prazo || preco) || a.transportadoraId - b.transportadoraId;
  });

  el('ofertas').replaceChildren();
  for (const opcao of opcoes) {
    const item = document.createElement('article');
    item.className = 'oferta';
    item.innerHTML =
      '<div class="logo" aria-hidden="true"></div><div class="empresa">' +
      '<div class="nome"><strong></strong></div><div class="tempo">' +
      icone('relogio') +
      'Entrega em ' +
      dias(opcao.prazoDias) +
      '</div></div><span class="valor"></span>';
    const nome = opcao.nomeTransportadora;
    const logo = item.querySelector('.logo');
    if (Object.hasOwn(marcas, nome)) {
      const [fundo, cor, desenho] = marcas[nome];
      logo.style.background = fundo;
      logo.style.color = cor;
      logo.innerHTML = '<svg viewBox="0 0 32 32"><path d="' + desenho + '"/></svg>';
    } else {
      logo.style.background = '#edf0f5';
      logo.textContent = nome.slice(0, 2).toUpperCase();
    }
    const titulo = item.querySelector('.nome');
    titulo.querySelector('strong').textContent = nome;
    if (opcao.maisBarata)
      titulo.insertAdjacentHTML(
        'beforeend',
        '<span class="selo">' + icone('etiqueta') + 'Mais barata</span>',
      );
    if (opcao.maisRapida)
      titulo.insertAdjacentHTML(
        'beforeend',
        '<span class="selo rapida">' + icone('raio') + 'Mais rápida</span>',
      );
    item.querySelector('.valor').textContent = moeda.format(opcao.valorFrete);
    el('ofertas').append(item);
  }
  el('resumo').hidden = false;
  el('resumo').innerHTML = '<span></span><a href="#historico">Ver histórico →</a>';
  el('resumo').firstChild.textContent =
    'Cotação #' + atual.id + ' · ' + data.format(new Date(atual.criadaEmUtc));
  el('ordem').disabled = false;
}

function estadoVazio(mensagem, exemplo = false) {
  atual = null;
  el('resumo').hidden = true;
  el('ordem').disabled = true;
  el('ofertas').innerHTML = '<div class="vazio">' + icone('caminhao') + '<p></p></div>';
  const area = el('ofertas').firstChild;
  area.querySelector('p').textContent = mensagem;
  if (exemplo) {
    const botao = document.createElement('button');
    botao.textContent = 'Preencher exemplo';
    botao.onclick = () => {
      limparErros();
      preencher({
        cepOrigem: '01001000',
        cepDestino: '20040002',
        pesoKg: 1.25,
        alturaCm: 20,
        larguraCm: 20,
        comprimentoCm: 30,
      });
      estadoVazio('Clique em Calcular frete para comparar as ofertas.');
      el('calcular').focus();
    };
    area.append(botao);
  }
}

function novaCotacao() {
  limparErros();
  form.reset();
  estadoVazio('Informe os dados da encomenda para ver as opções de entrega.', true);
}

// Alterar a encomenda invalida os resultados exibidos, mas preserva a cotação salva.
function editar() {
  if (location.hash.startsWith('#cotacao/')) history.replaceState(null, '', '#simulador');
  carregamento?.abort();
  limparErros();
  estadoVazio('Calcule o frete para ver as opções desta encomenda.');
}

form.oninput = (evento) => {
  const campo = evento.target;
  if (campo.name.startsWith('cep')) {
    const antes = campo.value.slice(0, campo.selectionStart).replace(/\D/g, '').length;
    campo.value = cep(campo.value);
    const posicao = antes > 5 ? antes + 1 : antes;
    campo.setSelectionRange(posicao, posicao);
  }
  editar();
};
el('inverter').onclick = () => {
  const { cepOrigem, cepDestino } = form.elements;
  [cepOrigem.value, cepDestino.value] = [cepDestino.value, cepOrigem.value];
  editar();
};
el('limpar').onclick = () => {
  history.replaceState(null, '', '#simulador');
  carregamento?.abort();
  novaCotacao();
  form.elements.cepOrigem.focus();
};
el('ordem').onchange = desenharOfertas;
el('nova').onclick = novaCotacao;

form.onsubmit = async (evento) => {
  evento.preventDefault();
  if (salvando) return;
  limparErros();
  const dados = lerEncomenda();
  if (!dados) return;
  carregamento?.abort();
  salvando = true;
  for (const controle of form.elements) controle.disabled = true;
  estadoVazio('Consultando as transportadoras…');
  try {
    atual = await requisicao('/api/cotacoes', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(dados),
    });
    desenharOfertas();
    pagina = 1;
    if (location.hash === '#historico') navegar();
    else {
      history.replaceState(null, '', '#cotacao/' + atual.id);
      if (innerWidth <= 920) el('ofertas').parentElement.scrollIntoView({ block: 'start' });
    }
  } catch (erro) {
    estadoVazio('Confira os dados e tente novamente.');
    mostrarErro(erro);
  } finally {
    salvando = false;
    for (const controle of form.elements) controle.disabled = false;
    form.querySelector('[aria-invalid]')?.focus();
  }
};

async function historico(signal) {
  el('registros').textContent = 'Carregando…';
  el('anterior').disabled = el('proxima').disabled = true;
  const registros = await requisicao('/api/cotacoes?pagina=' + pagina + '&tamanho=' + porPagina, {
    signal,
  });
  if (signal.aborted) return;
  el('registros').replaceChildren();
  if (!registros.length) el('registros').textContent = 'Nenhuma cotação nesta página.';
  for (const c of registros) {
    const link = document.createElement('a');
    link.className = 'registro';
    link.href = '#cotacao/' + c.id;
    const colunas = [
      ['Cotação #' + c.id, data.format(new Date(c.criadaEmUtc))],
      [cep(c.cepOrigem) + ' → ' + cep(c.cepDestino), numero.format(c.pesoKg) + ' kg'],
      [c.menorValor == null ? '—' : moeda.format(c.menorValor), 'Menor preço'],
      [c.menorPrazoDias == null ? '—' : dias(c.menorPrazoDias), 'Menor prazo'],
    ];
    for (const [valor, legenda] of colunas) {
      const coluna = document.createElement('span');
      const detalhe = document.createElement('em');
      detalhe.textContent = legenda;
      coluna.append(valor, detalhe);
      link.append(coluna);
    }
    link.insertAdjacentHTML('beforeend', icone('seta'));
    el('registros').append(link);
  }
  el('pagina').textContent = 'Página ' + pagina;
  el('anterior').disabled = pagina === 1;
  // Só consulte a próxima página se a atual estiver cheia.
  if (registros.length === porPagina) {
    const seguinte = await requisicao('/api/cotacoes?pagina=' + (pagina + 1) + '&tamanho=' + porPagina, {
      signal,
    });
    if (!signal.aborted) el('proxima').disabled = !seguinte.length;
  }
}

async function navegar(inicio = false) {
  carregamento?.abort();
  carregamento = new AbortController();
  const { signal } = carregamento;
  const lista = location.hash === '#historico';
  const id = location.hash.match(/^#cotacao\/(\d+)$/)?.[1];
  limparErros();
  el('cotador').hidden = lista;
  el('lista').hidden = !lista;
  document.title = lista ? 'Histórico · FreteSim' : 'Simulador de frete · FreteSim';
  document.querySelector('h1').textContent = lista ? 'Histórico de cotações' : 'Simulador de frete';
  el('descricao').textContent = lista
    ? 'Consulte os preços e prazos das suas simulações anteriores.'
    : 'Compare preços e prazos de entrega em uma só consulta.';
  for (const link of document.querySelectorAll('nav a')) {
    if (link.hash === (lista ? '#historico' : '#simulador')) link.setAttribute('aria-current', 'page');
    else link.removeAttribute('aria-current');
  }
  window.scrollTo(0, 0);
  try {
    if (lista) {
      if (!atual && !salvando && !campos.some((c) => c.value)) novaCotacao();
      return await historico(signal);
    }
    if (salvando) return;
    if (!inicio && !id) return;
    form.reset();
    estadoVazio('Carregando cotação…');
    const chave = id || (await requisicao('/api/cotacoes?tamanho=1', { signal }))[0]?.id;
    if (!chave) return novaCotacao();
    const detalhe = await requisicao('/api/cotacoes/' + chave, { signal });
    if (signal.aborted) return;
    atual = detalhe;
    preencher(detalhe);
    desenharOfertas();
  } catch (erro) {
    if (signal.aborted) return;
    if (lista) el('registros').textContent = 'Não foi possível abrir o histórico.';
    else novaCotacao();
    mostrarErro(erro);
  }
}

el('anterior').onclick = () => {
  pagina--;
  navegar();
};
el('proxima').onclick = () => {
  pagina++;
  navegar();
};
window.onhashchange = () => navegar();
fetch('/swagger/v1/swagger.json')
  .then((r) => {
    document.querySelector('.api').hidden = !r.ok;
  })
  .catch(() => {});
novaCotacao();
navegar(true);
