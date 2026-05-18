import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import Topbar from '../../componentes/Topbar/Topbar';
import { criarPeixe } from '../../services/peixeNativoAPI';
import styles from './NovoPeixeNativo.module.css';

function NovoPeixeNativo() {
  const navigate = useNavigate();
  const [form, setForm] = useState({ nome: '', nomeCientifico: '' });

  function handleChange(e) {
    setForm({ ...form, [e.target.name]: e.target.value });
  }

  async function handleSubmit(e) {
    e.preventDefault();
    try {
      await criarPeixe(form);
      navigate('/peixes');
    } catch {
      alert('Erro ao cadastrar peixe.');
    }
  }

  return (
    <div className={styles.container}>
      <Topbar titulo="Novo Peixe Nativo" />
      <div className={styles.conteudo}>
        <div className={styles.card}>
          <h5 className={styles.titulo}>Cadastrar Peixe Nativo</h5>
          <form onSubmit={handleSubmit}>
            <div className={styles.campo}>
              <label>Nome</label>
              <input name="nome" value={form.nome} onChange={handleChange} required placeholder="Ex: Tucunaré" />
            </div>
            <div className={styles.campo}>
              <label>Nome Científico</label>
              <input name="nomeCientifico" value={form.nomeCientifico} onChange={handleChange} required placeholder="Ex: Cichla ocellaris" />
            </div>
            <div className={styles.botoes}>
              <button type="button" className={styles.btnCancelar} onClick={() => navigate('/peixes')}>Cancelar</button>
              <button type="submit" className={styles.btnSalvar}>Salvar</button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
}

export default NovoPeixeNativo;
