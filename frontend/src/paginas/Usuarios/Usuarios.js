import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { Modal, Button } from 'react-bootstrap';
import { MdAdd, MdEdit, MdDelete } from 'react-icons/md';
import Topbar from '../../componentes/Topbar/Topbar';
import { listarUsuarios, deletarUsuario } from '../../services/usuarioAPI';
import styles from './Usuarios.module.css';

function Usuarios() {
  const [usuarios, setUsuarios] = useState([]);
  const [showModal, setShowModal] = useState(false);
  const [usuarioDeletar, setUsuarioDeletar] = useState(null);
  const navigate = useNavigate();

  useEffect(() => { carregarUsuarios(); }, []);

  async function carregarUsuarios() {
    try {
      const res = await listarUsuarios();
      setUsuarios(res.data);
    } catch {
      alert('Erro ao carregar usuários.');
    }
  }

  function confirmarDeletar(usuario) {
    setUsuarioDeletar(usuario);
    setShowModal(true);
  }

  async function handleDeletar() {
    try {
      await deletarUsuario(usuarioDeletar.id);
      setShowModal(false);
      carregarUsuarios();
    } catch {
      alert('Erro ao deletar usuário.');
    }
  }

  return (
    <div className={styles.container}>
      <Topbar titulo="Usuários" />
      <div className={styles.conteudo}>
        <div className={styles.header}>
          <h5 className={styles.titulo}>Lista de Usuários</h5>
          <button className={styles.btnNovo} onClick={() => navigate('/usuario/novo')}>
            <MdAdd size={18} /> Novo Usuário
          </button>
        </div>

        <div className={styles.tableWrapper}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>#</th>
                <th>Nome</th>
                <th>Email</th>
                <th>Tipo</th>
                <th>Ativo</th>
                <th>Ações</th>
              </tr>
            </thead>
            <tbody>
              {usuarios.map((u) => (
                <tr key={u.id}>
                  <td>{u.id}</td>
                  <td>{u.nome}</td>
                  <td>{u.email}</td>
                  <td>{u.tipoUsuario}</td>
                  <td>
                    <span className={u.ativo ? styles.badgeSim : styles.badgeNao}>
                      {u.ativo ? 'Ativo' : 'Inativo'}
                    </span>
                  </td>
                  <td>
                    <button className={styles.btnEdit} onClick={() => navigate('/usuario/editar', { state: u })}>
                      <MdEdit />
                    </button>
                    <button className={styles.btnDelete} onClick={() => confirmarDeletar(u)}>
                      <MdDelete />
                    </button>
                  </td>
                </tr>
              ))}
              {usuarios.length === 0 && (
                <tr><td colSpan={6} className={styles.vazio}>Nenhum usuário cadastrado.</td></tr>
              )}
            </tbody>
          </table>
        </div>
      </div>

      <Modal show={showModal} onHide={() => setShowModal(false)} centered>
        <Modal.Header closeButton>
          <Modal.Title style={{ fontWeight: 700, color: '#1B3D5C' }}>Confirmar exclusão</Modal.Title>
        </Modal.Header>
        <Modal.Body style={{ textAlign: 'center', padding: '28px 24px' }}>
          <div style={{ fontSize: '2.5rem', marginBottom: 12 }}>⚠️</div>
          <p style={{ color: '#6B7280', fontSize: '0.92rem', marginBottom: 6 }}>
            Você está prestes a excluir o usuário:
          </p>
          <p style={{ fontWeight: 700, fontSize: '1.1rem', color: '#1B3D5C', marginBottom: 6 }}>
            {usuarioDeletar?.nome}
          </p>
          <p style={{ color: '#6B7280', fontSize: '0.85rem', marginBottom: 24 }}>
            Esta ação não poderá ser desfeita.
          </p>
          <div style={{ display: 'flex', gap: 10, justifyContent: 'center' }}>
            <Button variant="light" onClick={() => setShowModal(false)}>Cancelar</Button>
            <Button style={{ backgroundColor: '#F05A28', border: 'none' }} onClick={handleDeletar}>
              Excluir {usuarioDeletar?.nome}
            </Button>
          </div>
        </Modal.Body>
      </Modal>
    </div>
  );
}

export default Usuarios;
