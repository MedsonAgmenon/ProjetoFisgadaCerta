import client from './client';

export const listarUsuarios = () => client.get('/Usuario/listar');
export const obterUsuario = (id) => client.get(`/Usuario/obter/${id}`);
export const criarUsuario = (dados) => client.post('/Usuario/criar', dados);
export const atualizarUsuario = (id, dados) => client.put(`/Usuario/atualizar/${id}`, dados);
export const deletarUsuario = (id) => client.delete(`/Usuario/deletar/${id}`);
export const alterarSenha = (id, dados) => client.put(`/Usuario/alterarSenha/${id}`, dados);
