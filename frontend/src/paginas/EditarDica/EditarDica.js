import { useState } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import Topbar from '../../componentes/Topbar/Topbar';
import { atualizarDica } from '../../services/dicaAPI';
import styles from './EditarDica.module.css';

function EditarDica() {
  const navigate = useNavigate();
  const { state: dica } = useLocation();
  const [form, setForm] = useState({
    titulo: dica?.titulo || '',
    descricao: dica?.descricao || '',
    nivel: dica?.nivel || 'Iniciante',
    autor: dica?.autor || '',
    urlVideo: dica?.urlVideo || '',
  });

  function handleChange(e) {
    setForm({ ...form, [e.target.name]: e.target.value });
  }

  async function handleSubmit(e) {
    e.preventDefault();
    try {
      await atualizarDica(dica.id, form);
      navigate('/dicas');
    } catch {
      alert('Erro ao atualizar dica.');
    }
  }

  return (
    <div className={styles.container}>
      <Topbar titulo="Editar Dica" />
      <div className={styles.conteudo}>
        <div className={styles.card}>
          <h5 className={styles.titulo}>Editar Dica de Pesca</h5>
          <form onSubmit={handleSubmit}>
            <div className={styles.campo}>
              <label>Título</label>
              <input name="titulo" value={form.titulo} onChange={handleChange} required />
            </div>
            <div className={styles.campo}>
              <label>Descrição</label>
              <textarea name="descricao" value={form.descricao} onChange={handleChange} required rows={4} />
            </div>
            <div className={styles.campo}>
              <label>Nível</label>
              <select name="nivel" value={form.nivel} onChange={handleChange}>
                <option value="Iniciante">Iniciante</option>
                <option value="Intermediario">Intermediário</option>
                <option value="Avancado">Avançado</option>
              </select>
            </div>
            <div className={styles.campo}>
              <label>Autor</label>
              <input name="autor" value={form.autor} onChange={handleChange} />
            </div>
            <div className={styles.campo}>
              <label>Link do Vídeo</label>
              <input name="urlVideo" value={form.urlVideo} onChange={handleChange} />
            </div>
            <div className={styles.botoes}>
              <button type="button" className={styles.btnCancelar} onClick={() => navigate('/dicas')}>Cancelar</button>
              <button type="submit" className={styles.btnSalvar}>Salvar</button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
}

export default EditarDica;
