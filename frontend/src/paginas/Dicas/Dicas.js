import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { Modal, Button } from 'react-bootstrap';
import { MdAdd, MdEdit, MdDelete } from 'react-icons/md';
import Topbar from '../../componentes/Topbar/Topbar';
import { listarDicas, deletarDica } from '../../services/dicaAPI';
import styles from './Dicas.module.css';

const nivelCores = {
  Iniciante:     '#059669',
  Intermediario: '#D97706',
  Avancado:      '#DC2626',
};

function Dicas() {
  const [dicas, setDicas] = useState([]);
  const [showModal, setShowModal] = useState(false);
  const [idDeletar, setIdDeletar] = useState(null);
  const navigate = useNavigate();

  useEffect(() => { carregarDicas(); }, []);

  async function carregarDicas() {
    try {
      const res = await listarDicas();
      setDicas(res.data);
    } catch {
      alert('Erro ao carregar dicas.');
    }
  }

  function confirmarDeletar(id) { setIdDeletar(id); setShowModal(true); }

  async function handleDeletar() {
    try {
      await deletarDica(idDeletar);
      setShowModal(false);
      carregarDicas();
    } catch {
      alert('Erro ao deletar dica.');
    }
  }

  return (
    <div className={styles.container}>
      <Topbar titulo="Dicas de Pesca" />
      <div className={styles.conteudo}>
        <div className={styles.header}>
          <h5 className={styles.titulo}>Dicas de Pesca</h5>
          <button className={styles.btnNovo} onClick={() => navigate('/dica/nova')}>
            <MdAdd size={18} /> Nova Dica
          </button>
        </div>

        <div className={styles.tableWrapper}>
          <table className={styles.table}>
            <thead>
              <tr><th>#</th><th>Título</th><th>Nível</th><th>Ações</th></tr>
            </thead>
            <tbody>
              {dicas.map((d) => (
                <tr key={d.id}>
                  <td>{d.id}</td>
                  <td>{d.titulo}</td>
                  <td>
                    <span className={styles.badge} style={{ backgroundColor: nivelCores[d.nivel] || '#555' }}>
                      {d.nivel}
                    </span>
                  </td>
                  <td>
                    <button className={styles.btnEdit} onClick={() => navigate('/dica/editar', { state: d })}><MdEdit /></button>
                    <button className={styles.btnDelete} onClick={() => confirmarDeletar(d.id)}><MdDelete /></button>
                  </td>
                </tr>
              ))}
              {dicas.length === 0 && (
                <tr><td colSpan={4} className={styles.vazio}>Nenhuma dica cadastrada.</td></tr>
              )}
            </tbody>
          </table>
        </div>
      </div>

      <Modal show={showModal} onHide={() => setShowModal(false)} centered>
        <Modal.Header closeButton>
          <Modal.Title style={{ fontWeight: 700, color: '#1B3D5C' }}>Confirmar exclusão</Modal.Title>
        </Modal.Header>
        <Modal.Body>Deseja realmente excluir esta dica?</Modal.Body>
        <Modal.Footer>
          <Button variant="light" onClick={() => setShowModal(false)}>Cancelar</Button>
          <Button style={{ backgroundColor: '#F05A28', border: 'none' }} onClick={handleDeletar}>Excluir</Button>
        </Modal.Footer>
      </Modal>
    </div>
  );
}

export default Dicas;
