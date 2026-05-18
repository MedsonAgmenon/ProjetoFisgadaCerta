import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import axios from 'axios';
import styles from './Cadastro.module.css';

const NIVEIS = [
  { valor: 'Iniciante',    classe: 'iniciante' },
  { valor: 'Amador',       classe: 'amador' },
  { valor: 'Profissional', classe: 'profissional' },
];

const publicClient = axios.create({ baseURL: 'https://localhost:7100' });

function calcularForca(senha) {
  if (!senha) return 0;
  let score = 0;
  if (senha.length >= 6) score++;
  if (senha.length >= 10) score++;
  if (/[A-Z]/.test(senha)) score++;
  if (/[0-9]/.test(senha)) score++;
  if (/[^A-Za-z0-9]/.test(senha)) score++;
  if (score <= 1) return 1;
  if (score <= 3) return 2;
  return 3;
}

const forcaLabels = {
  1: { texto: 'Fraca', cor: '#e53e3e' },
  2: { texto: 'Média', cor: '#F05A28' },
  3: { texto: 'Forte', cor: '#00B4A6' },
};

const IconeOlho = ({ aberto }) => aberto ? (
  <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
    <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z" />
    <circle cx="12" cy="12" r="3" />
  </svg>
) : (
  <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
    <path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94" />
    <path d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19" />
    <line x1="1" y1="1" x2="23" y2="23" />
  </svg>
);

function Cadastro() {
  const navigate = useNavigate();
  const [form, setForm] = useState({ nome: '', email: '', senha: '', confirmarSenha: '', nivelPescador: '' });
  const [mostrarSenha, setMostrarSenha] = useState(false);
  const [mostrarConfirmar, setMostrarConfirmar] = useState(false);
  const [erros, setErros] = useState({});
  const [erro, setErro] = useState('');
  const [carregando, setCarregando] = useState(false);

  const forca = calcularForca(form.senha);

  function handleChange(e) {
    const { name, value } = e.target;
    setForm(prev => ({ ...prev, [name]: value }));
    if (erros[name]) setErros(prev => ({ ...prev, [name]: null }));
  }

  function validar() {
    const e = {};
    if (!form.nome.trim()) e.nome = 'Nome é obrigatório';
    if (!form.email.trim()) e.email = 'E-mail é obrigatório';
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) e.email = 'E-mail inválido';
    if (!form.senha) e.senha = 'Senha é obrigatória';
    else if (form.senha.length < 6) e.senha = 'Mínimo 6 caracteres';
    if (!form.confirmarSenha) e.confirmarSenha = 'Confirme a senha';
    else if (form.senha !== form.confirmarSenha) e.confirmarSenha = 'As senhas não coincidem';
    if (!form.nivelPescador) e.nivelPescador = 'Selecione um nível';
    return e;
  }

  async function handleSubmit(e) {
    e.preventDefault();
    const novosErros = validar();
    if (Object.keys(novosErros).length > 0) { setErros(novosErros); return; }

    setCarregando(true);
    setErro('');
    try {
      await publicClient.post('/Usuario/criar', {
        nome: form.nome,
        email: form.email,
        senha: form.senha,
        nivelPescador: form.nivelPescador,
      });
      navigate('/login', { state: { cadastrado: true } });
    } catch {
      setErro('Erro ao criar conta. O e-mail pode já estar em uso.');
    } finally {
      setCarregando(false);
    }
  }

  return (
    <div className={styles.page}>
      <div className={styles.card}>
        <div className={styles.logoBox}>
          <div className={styles.logoIcon}>🎣</div>
          <div>
            <div className={styles.logoText}>Fisgada Certa</div>
            <div className={styles.logoSub}>Crie sua conta gratuitamente</div>
          </div>
        </div>

        <form onSubmit={handleSubmit} noValidate className={styles.form}>
          {erro && <div className={styles.erro}>{erro}</div>}

          <div className={styles.campo}>
            <label className={styles.label}>Nome completo</label>
            <input className={styles.input} name="nome" type="text" value={form.nome} onChange={handleChange} placeholder="Seu nome" />
            {erros.nome && <span className={styles.errocampo}>{erros.nome}</span>}
          </div>

          <div className={styles.campo}>
            <label className={styles.label}>E-mail</label>
            <input className={styles.input} name="email" type="email" value={form.email} onChange={handleChange} placeholder="seu@email.com" />
            {erros.email && <span className={styles.errocampo}>{erros.email}</span>}
          </div>

          <div className={styles.campo}>
            <label className={styles.label}>Senha</label>
            <div className={styles.senhaWrapper}>
              <input className={styles.input} name="senha" type={mostrarSenha ? 'text' : 'password'} value={form.senha} onChange={handleChange} placeholder="Mínimo 6 caracteres" />
              <button type="button" className={styles.olho} onClick={() => setMostrarSenha(v => !v)} tabIndex={-1}>
                <IconeOlho aberto={mostrarSenha} />
              </button>
            </div>
            {form.senha && (
              <div className={styles.forca}>
                <div className={styles.forcaBarras}>
                  {[1, 2, 3].map(i => (
                    <div key={i} className={styles.barra} style={{ background: forca >= i ? forcaLabels[forca]?.cor : '#E5E7EB' }} />
                  ))}
                </div>
                {forcaLabels[forca] && (
                  <span style={{ fontSize: '0.78rem', fontWeight: 600, color: forcaLabels[forca].cor }}>
                    Senha {forcaLabels[forca].texto}
                  </span>
                )}
              </div>
            )}
            {erros.senha && <span className={styles.errocampo}>{erros.senha}</span>}
          </div>

          <div className={styles.campo}>
            <label className={styles.label}>Confirmar senha</label>
            <div className={styles.senhaWrapper}>
              <input className={styles.input} name="confirmarSenha" type={mostrarConfirmar ? 'text' : 'password'} value={form.confirmarSenha} onChange={handleChange} placeholder="Repita a senha" />
              <button type="button" className={styles.olho} onClick={() => setMostrarConfirmar(v => !v)} tabIndex={-1}>
                <IconeOlho aberto={mostrarConfirmar} />
              </button>
            </div>
            {erros.confirmarSenha && <span className={styles.errocampo}>{erros.confirmarSenha}</span>}
          </div>

          <div className={styles.campo}>
            <label className={styles.label}>Nível do pescador</label>
            <div className={styles.niveis}>
              {NIVEIS.map(({ valor, classe }) => (
                <label key={valor} className={`${styles.nivelCard} ${styles[classe]} ${form.nivelPescador === valor ? styles.selecionado : ''}`}>
                  <input type="radio" name="nivelPescador" value={valor} checked={form.nivelPescador === valor} onChange={handleChange} />
                  <span>{valor}</span>
                </label>
              ))}
            </div>
            {erros.nivelPescador && <span className={styles.errocampo}>{erros.nivelPescador}</span>}
          </div>

          <button className={styles.btn} type="submit" disabled={carregando}>
            {carregando ? 'Criando conta...' : 'Criar conta'}
          </button>

          <p className={styles.login}>
            Já tem conta? <Link to="/login">Fazer login</Link>
          </p>
        </form>
      </div>
    </div>
  );
}

export default Cadastro;
