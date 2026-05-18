import { useState } from 'react';
import { useNavigate, useLocation, Link } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import { fazerLogin } from '../../services/authAPI';
import logo from '../../assets/logo.png';
import styles from './Login.module.css';

function Login() {
  const [email, setEmail] = useState('');
  const [senha, setSenha] = useState('');
  const [erro, setErro] = useState('');
  const [carregando, setCarregando] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const cadastroSucesso = location.state?.cadastrado;

  async function handleSubmit(e) {
    e.preventDefault();
    setErro('');
    setCarregando(true);
    try {
      const res = await fazerLogin(email, senha);
      const userObj = login(res.data.token);
      navigate(userObj?.role === 'Admin' ? '/' : '/usuario', { replace: true });
    } catch {
      setErro('Email ou senha inválidos.');
    } finally {
      setCarregando(false);
    }
  }

  return (
    <div className={styles.page}>
      <div className={styles.card}>
        <div className={styles.logoBox}>
          <img src={logo} alt="Fisgada Certa" className={styles.logoImg} />
          <div className={styles.logoSub}>Faça login para continuar</div>
        </div>

        <form onSubmit={handleSubmit} className={styles.form}>
          {cadastroSucesso && (
            <div style={{ background: '#f0fdf4', color: '#16a34a', border: '1px solid #bbf7d0', borderRadius: 8, padding: '12px 16px', fontSize: '0.88rem', fontWeight: 500 }}>
              Conta criada com sucesso! Faça login para continuar.
            </div>
          )}
          {erro && <div className={styles.erro}>{erro}</div>}

          <div className={styles.campo}>
            <label className={styles.label}>Email</label>
            <input
              className={styles.input}
              type="email"
              value={email}
              onChange={e => setEmail(e.target.value)}
              placeholder="seu@email.com"
              required
            />
          </div>

          <div className={styles.campo}>
            <label className={styles.label}>Senha</label>
            <input
              className={styles.input}
              type="password"
              value={senha}
              onChange={e => setSenha(e.target.value)}
              placeholder="••••••••"
              required
            />
          </div>

          <button className={styles.btn} type="submit" disabled={carregando}>
            {carregando ? 'Entrando...' : 'Entrar'}
          </button>

          <p style={{ textAlign: 'center', fontSize: '0.88rem', color: '#6B7280', margin: 0 }}>
            Não tem conta? <Link to="/cadastrar" style={{ color: '#F05A28', fontWeight: 700, textDecoration: 'underline' }}>Cadastre-se</Link>
          </p>
        </form>
      </div>
    </div>
  );
}

export default Login;
