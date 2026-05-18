import client from './client';

export const listarDicas = () => client.get('/Dica/listar');
export const obterDica = (id) => client.get(`/Dica/obter/${id}`);
export const criarDica = (dados) => client.post('/Dica/criar', dados);
export const atualizarDica = (id, dados) => client.put(`/Dica/atualizar/${id}`, dados);
export const deletarDica = (id) => client.delete(`/Dica/deletar/${id}`);
export const listarDicasPorNivel = (nivel) => client.get(`/Dica/listarPorNivel/${nivel}`);
