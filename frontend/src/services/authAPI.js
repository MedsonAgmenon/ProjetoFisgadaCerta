import client from './client';

export function fazerLogin(email, senha) {
  return client.post('/Auth/Login', { email, senha });
}
