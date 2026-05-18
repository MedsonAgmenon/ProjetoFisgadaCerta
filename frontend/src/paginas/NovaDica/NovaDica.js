import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import Topbar from '../../componentes/Topbar/Topbar';
import { criarDica } from '../../services/dicaAPI';
import styles from './NovaDica.module.css';

function NovaDica() {
  const navigate = useNavigate();
  const [form, setForm] = useState({ titulo: '', descricao: '', nivel: 'Iniciante', urlVideo: '', autor: '' });

  function handleChange(e) {
    setForm({ ...form, [e.target.name]: e.target.value });
  }

  async function handleSubmit(e) {
    e.preventDefault();
    try {
      await criarDica(form);
      navigate('/dicas');
    } catch {
      alert('Erro ao cadastrar dica.');
    }
  }

  return (
    <div className={styles.container}>
      <Topbar titulo="Nova Dica" />
      <div className={styles.conteudo}>
        <div className={styles.card}>
          <h5 className={styles.titulo}>Cadastrar Dica de Pesca</h5>
          <form onSubmit={handleSubmit}>
            <div className={styles.campo}>
              <label>Título</label>
              <input name="titulo" value={form.titulo} onChange={handleChange} required placeholder="Título da dica" />
            </div>
            <div className={styles.campo}>
              <label>Descrição</label>
              <textarea name="descricao" value={form.descricao} onChange={handleChange} required rows={4} placeholder="Descreva a dica..." />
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
              <input name="autor" value={form.autor} onChange={handleChange} placeholder="Nome do autor" />
            </div>
            <div className={styles.campo}>
              <label>Link do Vídeo (opcional)</label>
              <input name="urlVideo" value={form.urlVideo} onChange={handleChange} placeholder="URL do vídeo" />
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

export default NovaDica;
