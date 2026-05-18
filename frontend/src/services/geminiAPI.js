import client from './client';

export async function gerarDicasPesca(nome, nivel) {
  const { data } = await client.post('/IA/DicasPesca', { nome, nivel });
  return data.dicas;
}
