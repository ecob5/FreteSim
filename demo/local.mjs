import { calcular } from './frete.mjs';

const chave = 'FreteSim.demo.v1';
const exemplo = calcular({
  cepOrigem: '01001000', cepDestino: '20040002',
  pesoKg: 1.25, alturaCm: 20, larguraCm: 20, comprimentoCm: 30,
});
const apagar = document.getElementById('apagar');
let temporario = false;
let registros = [];

function usarMemoria() {
  temporario = true;
  document.getElementById('armazenamento').textContent =
    'Armazenamento bloqueado. O histórico dura só até recarregar esta página.';
}

function carregar() {
  if (temporario) return;
  try {
    const dados = JSON.parse(localStorage.getItem(chave) || '[]');
    registros = dados.map(({ id, criadaEmUtc, encomenda }) => {
      if (!Number.isSafeInteger(id) || !Number.isFinite(Date.parse(criadaEmUtc))) {
        throw new Error('Registro local inválido.');
      }
      return { id, criadaEmUtc, encomenda, ...calcular(encomenda) };
    });
  } catch {
    usarMemoria();
  }
}

function guardar() {
  if (temporario) return;
  try {
    const dados = registros.map(({ id, criadaEmUtc, encomenda }) => ({ id, criadaEmUtc, encomenda }));
    localStorage.setItem(chave, JSON.stringify(dados));
  } catch {
    usarMemoria();
  }
}

apagar.onclick = () => {
  if (!confirm('Apagar todas as cotações do FreteSim salvas neste navegador?')) return;
  try {
    localStorage.removeItem(chave);
  } catch {
    usarMemoria();
  }
  registros = [];
  location.replace('#simulador');
  location.reload();
};

// A interface usa as mesmas três operações, sem chamar o servidor da aplicação.
export async function requisicao(caminho, opcoes = {}) {
  opcoes.signal?.throwIfAborted();
  carregar();
  if (opcoes.method === 'POST') {
    const encomenda = JSON.parse(opcoes.body);
    const cotacao = {
      ...calcular(encomenda), encomenda,
      id: (registros[0]?.id ?? 0) + 1,
      criadaEmUtc: new Date().toISOString(),
    };
    registros.unshift(cotacao);
    guardar();
    return cotacao;
  }

  const url = new URL(caminho, location.origin);
  const id = url.pathname.split('/').pop();
  if (id === 'exemplo') return exemplo;
  if (id !== 'cotacoes') {
    const registro = registros.find(c => c.id === Number(id));
    if (!registro) throw new Error('Cotação não encontrada neste navegador.');
    return registro;
  }

  // A primeira visita mostra um exemplo sem criar um registro no histórico.
  if (!url.searchParams.has('pagina') && !registros.length) return [{ id: 'exemplo' }];
  apagar.hidden = registros.length === 0;
  const tamanho = Number(url.searchParams.get('tamanho'));
  const inicio = (Number(url.searchParams.get('pagina') || 1) - 1) * tamanho;
  return registros.slice(inicio, inicio + tamanho);
}
