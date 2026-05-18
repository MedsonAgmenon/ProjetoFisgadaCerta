import client from './client';

export const listarClimas = () => client.get('/Clima/PrevisaoSemana');
export const obterClimaHoje = () => client.get('/Clima/Hoje');
