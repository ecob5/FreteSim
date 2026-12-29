import { mkdirSync, readFileSync, writeFileSync, copyFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { resolve } from 'node:path';

const raiz = fileURLToPath(new URL('../', import.meta.url));
const origem = resolve(raiz, 'FreteSim.Api/wwwroot');
const destino = resolve(raiz, '_site');
mkdirSync(resolve(destino, 'fonts'), { recursive: true });

// Publicar somente os arquivos públicos. Não copiar configuração, banco ou código da API.
for (const nome of ['estilo.css', 'marca.svg', 'estrada.svg', 'fonts/manrope.woff2', 'fonts/OFL.txt']) {
  copyFileSync(resolve(origem, nome), resolve(destino, nome));
}
for (const nome of ['frete.mjs', 'local.mjs', 'demo.css']) {
  copyFileSync(resolve(raiz, 'demo', nome), resolve(destino, nome));
}

// Mantém a versão ASP.NET intacta. Se a estrutura da tela mudar, interrompe o build
// em vez de publicar uma versão com chamadas à API local.
function substituir(texto, padrao, novo) {
  const resultado = texto.replace(padrao, novo);
  if (resultado === texto) throw new Error('Confira a integração da demo com ' + padrao);
  return resultado;
}

let html = readFileSync(resolve(origem, 'index.html'), 'utf8');
html = substituir(html, '<script defer src="app.js"></script>', `<link rel="stylesheet" href="demo.css">
    <script type="module" src="app.js"></script>`);
html = substituir(html, /<a class="api"[^]*?<\/a>/, `<a class="api" href="https://github.com/ecob5/FreteSim" target="_blank" rel="noopener">
          <svg><use href="#codigo"/></svg>GitHub<svg><use href="#externo"/></svg></a>`);
html = substituir(html, '<p id="aviso"', `<aside class="demo"><strong>Demonstração</strong>
        <span id="armazenamento">Cálculo em JavaScript. O histórico fica apenas neste navegador.</span>
      </aside>
      <p id="aviso"`);
html = substituir(html, '<div class="paginacao">', `<button id="apagar" type="button" hidden>Apagar histórico local</button>
        <div class="paginacao">`);
writeFileSync(resolve(destino, 'index.html'), html);

let js = readFileSync(resolve(origem, 'app.js'), 'utf8');
js = substituir(js, /async function requisicao\([^]*?\n\}/, "import { requisicao } from './local.mjs';");
js = substituir(js, /fetch\('\/swagger[^]*?\.catch\(\(\) => \{\}\);/, '');
js = substituir(js, "'Cotação #' + atual.id", "atual.id === undefined ? 'Exemplo de cotação' : 'Cotação #' + atual.id");
js = substituir(js, 'Os preços, prazos e destaques vêm da API.', 'Os preços, prazos e destaques vêm da simulação local.');
js = substituir(js, 'Não foi possível acessar a API. Confira a conexão e tente novamente.', 'Não foi possível abrir a simulação. Recarregue a página.');
if (js.includes('fetch(') || html.includes('/swagger/')) throw new Error('Há uma dependência da API na demo.');
writeFileSync(resolve(destino, 'app.js'), js);
