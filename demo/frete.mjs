// Mesmas tarifas fictícias de sql/01-modelo.sql, em centavos.
const empresas = [
  { id: 1, nome: 'Rota Serena', base: 850, porKg: 210, dias: 7 },
  { id: 2, nome: 'Via Cedro', base: 1200, porKg: 160, dias: 5 },
  { id: 3, nome: 'Ponte Azul', base: 1500, porKg: 280, dias: 3 },
  { id: 4, nome: 'Vento Sul', base: 2200, porKg: 320, dias: 2 },
];

export function calcular(dados) {
  const erros = {};
  for (const campo of ['cepOrigem', 'cepDestino']) {
    if (!/^[0-9]{5}-?[0-9]{3}$/.test(dados[campo])) erros[campo] = ['Informe um CEP com oito dígitos.'];
  }
  const peso = dados.pesoKg;
  const gramas = Math.round(peso * 1000);
  if (!(peso > 0 && peso <= 999999.999 && gramas / 1000 === peso)) {
    erros.pesoKg = ['Informe de 0,001 a 999999,999 kg, com até três casas decimais.'];
  }
  let volume = 1;
  for (const campo of ['alturaCm', 'larguraCm', 'comprimentoCm']) {
    const medida = dados[campo];
    const centesimos = Math.round(medida * 100);
    if (!(medida > 0 && medida <= 300 && centesimos / 100 === medida)) {
      erros[campo] = ['Informe de 0,01 a 300 cm, com até duas casas decimais.'];
    }
    volume *= centesimos;
  }
  if (Object.keys(erros).length) {
    throw Object.assign(new Error('Confira os dados informados.'), { campos: erros });
  }

  // Cada grama cubado corresponde a 6 cm³, ou 6 milhões de unidades do volume acima.
  const pesoCobrado = Math.max(gramas, Math.ceil(volume / 6000000));
  const mesmaZona = dados.cepOrigem[0] === dados.cepDestino[0];
  const opcoes = empresas.map(empresa => {
    // Só arredonde ao centavo depois do acréscimo de zona.
    const subtotal = empresa.base * 1000 + pesoCobrado * empresa.porKg;
    const centavos = Math.round(subtotal * (mesmaZona ? 100 : 120) / 100000);
    return {
      transportadoraId: empresa.id,
      nomeTransportadora: empresa.nome,
      valorFrete: Math.max(1, centavos) / 100,
      prazoDias: empresa.dias + (mesmaZona ? 0 : 2),
    };
  });
  const menorValor = Math.min(...opcoes.map(o => o.valorFrete));
  const menorPrazoDias = Math.min(...opcoes.map(o => o.prazoDias));
  for (const opcao of opcoes) {
    opcao.maisBarata = opcao.valorFrete === menorValor;
    opcao.maisRapida = opcao.prazoDias === menorPrazoDias;
  }
  return { ...dados, opcoes, menorValor, menorPrazoDias };
}
