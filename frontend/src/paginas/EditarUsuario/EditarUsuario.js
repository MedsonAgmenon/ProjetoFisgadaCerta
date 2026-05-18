import { useState, useEffect } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import Topbar from '../../componentes/Topbar/Topbar';
import { obterUsuario, atualizarUsuario } from '../../services/usuarioAPI';
import '../UsuarioForm.css';

const NIVEIS = [
  { valor: 'Iniciante',    classe: 'nivel-iniciante' },
  { valor: 'Amador',       classe: 'nivel-amador' },
  { valor: 'Profissional', classe: 'nivel-profissional' },
];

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

const forcaLabels = { 1: { texto: 'Fraca', classe: 'fraca' }, 2: { texto: 'Média', classe: 'media' }, 3: { texto: 'Forte', classe: 'forte' } };

function barraClasse(posicao, nivel) {
  if (nivel === 0) return 'uf-barra';
  if (nivel === 1 && posicao === 1) return 'uf-barra ativa-fraca';
  if (nivel === 2 && posicao <= 2) return 'uf-barra ativa-media';
  if (nivel === 3) return 'uf-barra ativa-forte';
  return 'uf-barra';
}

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

function EditarUsuario() {
  const navigate = useNavigate();
  const { state } = useLocation();
  const id = state?.id;

  const [form, setForm] = useState({ nome: '', email: '', nivelPescador: '', senha: '', confirmarSenha: '' });
  const [alterarSenha, setAlterarSenha] = useState(false);
  const [mostrarSenha, setMostrarSenha] = useState(false);
  const [mostrarConfirmar, setMostrarConfirmar] = useState(false);
  const [msg, setMsg] = useState(null);
  const [carregando, setCarregando] = useState(false);
  const [carregandoDados, setCarregandoDados] = useState(true);
  const [erros, setErros] = useState({});

  const forca = calcularForca(form.senha);

  useEffect(() => {
    if (!id) { navigate('/usuarios'); return; }
    obterUsuario(id)
      .then(res => {
        const u = res.data;
        setForm({ nome: u.nome || '', email: u.email || '', nivelPescador: u.nivelPescador || '', senha: '', confirmarSenha: '' });
      })
      .catch(() => setMsg({ tipo: 'erro', texto: 'Erro ao carregar dados do usuário.' }))
      .finally(() => setCarregandoDados(false));
  }, [id, navigate]);

  function handleChange(e) {
    const { name, value } = e.target;
    setForm(prev => ({ ...prev, [name]: value }));
    if (erros[name]) setErros(prev => ({ ...prev, [name]: null }));
  }

  function validar() {
    const e = {};
    if (!form.nome.trim()) e.nome = 'Nome é obrigatório';
    if (!form.email.trim()) {
      e.email = 'E-mail é obrigatório';
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) {
      e.email = 'E-mail inválido';
    }
    if (!form.nivelPescador) e.nivelPescador = 'Selecione um nível';
    if (alterarSenha) {
      if (!form.senha) {
        e.senha = 'Senha é obrigatória';
      } else if (form.senha.length < 6) {
        e.senha = 'Senha deve ter pelo menos 6 caracteres';
      }
      if (!form.confirmarSenha) {
        e.confirmarSenha = 'Confirme a senha';
      } else if (form.senha !== form.confirmarSenha) {
        e.confirmarSenha = 'As senhas não coincidem';
      }
    }
    return e;
  }

  async function handleSubmit(e) {
    e.preventDefault();
    const novosErros = validar();
    if (Object.keys(novosErros).length > 0) { setErros(novosErros); return; }

    setCarregando(true);
    setMsg(null);
    try {
      const payload = { nome: form.nome, email: form.email, nivelPescador: form.nivelPescador };
      if (alterarSenha) payload.senha = form.senha;
      await atualizarUsuario(id, payload);
      setMsg({ tipo: 'sucesso', texto: 'Usuário atualizado com sucesso!' });
      setTimeout(() => navigate('/usuarios'), 1500);
    } catch {
      setMsg({ tipo: 'erro', texto: 'Erro ao atualizar usuário. Tente novamente.' });
    } finally {
      setCarregando(false);
    }
  }

  if (carregandoDados) {
    return (
      <div className="uf-container">
        <Topbar titulo="Editar Usuário" />
        <div className="uf-conteudo">
          <p style={{ color: 'var(--text-muted)', fontSize: '0.9rem' }}>Carregando dados...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="uf-container">
      <Topbar titulo="Editar Usuário" />
      <div className="uf-conteudo">
        <div className="uf-card">
          <h5 className="uf-titulo">Editar Usuário</h5>
          {msg && <div className={`uf-msg ${msg.tipo}`}>{msg.texto}</div>}

          <form onSubmit={handleSubmit} noValidate>
            <div className="uf-campo">
              <label htmlFor="nome">Nome completo</label>
              <input id="nome" name="nome" type="text" value={form.nome} onChange={handleChange} />
              {erros.nome && <span className="uf-erro-campo">{erros.nome}</span>}
            </div>

            <div className="uf-campo">
              <label htmlFor="email">E-mail</label>
              <input id="email" name="email" type="email" value={form.email} onChange={handleChange} />
              {erros.email && <span className="uf-erro-campo">{erros.email}</span>}
            </div>

            <div className="uf-campo">
              <label>Nível do pescador</label>
              <div className="uf-niveis">
                {NIVEIS.map(({ valor, classe }) => (
                  <label key={valor} className={`uf-nivel-card ${classe}${form.nivelPescador === valor ? ' selecionado' : ''}`}>
                    <input type="radio" name="nivelPescador" value={valor} checked={form.nivelPescador === valor} onChange={handleChange} />
                    <span className="nivel-nome">{valor}</span>
                  </label>
                ))}
              </div>
              {erros.nivelPescador && <span className="uf-erro-campo">{erros.nivelPescador}</span>}
            </div>

            <div className="uf-check">
              <input
                type="checkbox"
                id="alterarSenha"
                checked={alterarSenha}
                onChange={e => {
                  setAlterarSenha(e.target.checked);
                  if (!e.target.checked) {
                    setForm(prev => ({ ...prev, senha: '', confirmarSenha: '' }));
                    setErros(prev => ({ ...prev, senha: null, confirmarSenha: null }));
                  }
                }}
              />
              <label htmlFor="alterarSenha">Alterar senha</label>
            </div>

            {alterarSenha && (
              <>
                <div className="uf-campo">
                  <label htmlFor="senha">Nova senha</label>
                  <div className="uf-senha-wrapper">
                    <input id="senha" name="senha" type={mostrarSenha ? 'text' : 'password'} value={form.senha} onChange={handleChange} placeholder="Mínimo 6 caracteres" />
                    <button type="button" className="uf-olho" onClick={() => setMostrarSenha(v => !v)} tabIndex={-1} aria-label={mostrarSenha ? 'Ocultar senha' : 'Mostrar senha'}>
                      <IconeOlho aberto={mostrarSenha} />
                    </button>
                  </div>
                  {form.senha && (
                    <div className="uf-forca">
                      <div className="uf-forca-barras">
                        <div className={barraClasse(1, forca)} />
                        <div className={barraClasse(2, forca)} />
                        <div className={barraClasse(3, forca)} />
                      </div>
                      {forcaLabels[forca] && (
                        <span className={`uf-forca-texto ${forcaLabels[forca].classe}`}>
                          Senha {forcaLabels[forca].texto}
                        </span>
                      )}
                    </div>
                  )}
                  {erros.senha && <span className="uf-erro-campo">{erros.senha}</span>}
                </div>

                <div className="uf-campo">
                  <label htmlFor="confirmarSenha">Confirmar nova senha</label>
                  <div className="uf-senha-wrapper">
                    <input id="confirmarSenha" name="confirmarSenha" type={mostrarConfirmar ? 'text' : 'password'} value={form.confirmarSenha} onChange={handleChange} placeholder="Repita a senha" />
                    <button type="button" className="uf-olho" onClick={() => setMostrarConfirmar(v => !v)} tabIndex={-1} aria-label={mostrarConfirmar ? 'Ocultar senha' : 'Mostrar senha'}>
                      <IconeOlho aberto={mostrarConfirmar} />
                    </button>
                  </div>
                  {erros.confirmarSenha && <span className="uf-erro-campo">{erros.confirmarSenha}</span>}
                </div>
              </>
            )}

            <div className="uf-botoes">
              <button type="button" className="uf-btn-cancelar" onClick={() => navigate('/usuarios')}>Cancelar</button>
              <button type="submit" className="uf-btn-salvar" disabled={carregando}>{carregando ? 'Salvando...' : 'Salvar'}</button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
}

export default EditarUsuario;
