import { useState } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import Topbar from '../../componentes/Topbar/Topbar';
import { atualizarPeixe } from '../../services/peixeNativoAPI';
import styles from './EditarPeixeNativo.module.css';

function EditarPeixeNativo() {
  const navigate = useNavigate();
  const { state: peixe } = useLocation();
  const [form, setForm] = useState({ nome: peixe?.nome || '', nomeCientifico: peixe?.nomeCientifico || '' });

  function handleChange(e) {
    setForm({ ...form, [e.target.name]: e.target.value });
  }

  async function handleSubmit(e) {
    e.preventDefault();
    try {
      await atualizarPeixe(peixe.id, form);
      navigate('/peixes');
    } catch {
      alert('Erro ao atualizar peixe.');
    }
  }

  return (
    <div className={styles.container}>
      <Topbar titulo="Editar Peixe Nativo" />
      <div className={styles.conteudo}>
        <div className={styles.card}>
          <h5 className={styles.titulo}>Editar Peixe Nativo</h5>
          <form onSubmit={handleSubmit}>
            <div className={styles.campo}>
              <label>Nome</label>
              <input name="nome" value={form.nome} onChange={handleChange} required />
            </div>
            <div className={styles.campo}>
              <label>Nome Científico</label>
              <input name="nomeCientifico" value={form.nomeCientifico} onChange={handleChange} required />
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

export default EditarPeixeNativo;
