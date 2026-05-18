import client from './client';

export const listarPeixes = () => client.get('/PeixeNativo/listar');
export const obterPeixe = (id) => client.get(`/PeixeNativo/obter/${id}`);
export const criarPeixe = (dados) => client.post('/PeixeNativo/criar', dados);
export const atualizarPeixe = (id, dados) => client.put(`/PeixeNativo/atualizar/${id}`, dados);
export const deletarPeixe = (id) => client.delete(`/PeixeNativo/deletar/${id}`);
