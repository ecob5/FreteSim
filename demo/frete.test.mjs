import test from 'node:test';
import assert from 'node:assert/strict';
import { calcular } from './frete.mjs';

const caixa = {
  cepOrigem: '01001-000', cepDestino: '20040002', pesoKg: 1.25,
  alturaCm: 20, larguraCm: 20, comprimentoCm: 30,
};

test('Peso cubado, preço e prazo entre zonas conforme o exemplo da API', () => {
  const { opcoes } = calcular(caixa);
  assert.deepEqual(opcoes.map(o => [o.valorFrete, o.prazoDias]), [[15.24, 9], [18.24, 7], [24.72, 5], [34.08, 4]]);
  assert.deepEqual(opcoes.filter(o => o.maisRapida).map(o => o.transportadoraId), [4]);
});

test('A menor tarifa muda com o peso e preserva o empate aos 7 kg', () => {
  for (const [pesoKg, ids] of [[6, [1]], [7, [1, 2]], [8, [2]]]) {
    const { opcoes } = calcular({ ...caixa, cepDestino: '01002000', pesoKg });
    assert.deepEqual(opcoes.filter(o => o.maisBarata).map(o => o.transportadoraId), ids);
  }
});

test('Arredonda meio centavo para cima', () => {
  assert.equal(calcular({ ...caixa, cepDestino: '01002000', pesoKg: 2.05 }).menorValor, 12.81);
});

test('Rejeita campos inválidos antes de gerar ofertas', () => {
  for (const invalido of [{ pesoKg: 0 }, { pesoKg: 1.0001 }, { cepDestino: '123' }, { alturaCm: 301 }, { larguraCm: -2 }]) {
    assert.throws(() => calcular({ ...caixa, ...invalido }), /Confira os dados/);
  }
});
