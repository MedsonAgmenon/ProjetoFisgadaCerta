import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { Modal, Button } from 'react-bootstrap';
import { MdWater, MdSearch, MdAdd, MdEdit, MdDelete } from 'react-icons/md';
import Topbar from '../../componentes/Topbar/Topbar';
import { listarPeixes, deletarPeixe } from '../../services/peixeNativoAPI';
import styles from './PeixesNativos.module.css';

async function buscarImagem(nomeCientifico, nomeComum) {
  try {
    const res = await fetch(`https://en.wikipedia.org/api/rest_v1/page/summary/${encodeURIComponent(nomeCientifico)}`);
    const data = await res.json();
    if (data.thumbnail?.source) return data.thumbnail.source;
  } catch {}

  try {
    const res = await fetch(`https://pt.wikipedia.org/api/rest_v1/page/summary/${encodeURIComponent(nomeComum)}`);
    const data = await res.json();
    if (data.thumbnail?.source) return data.thumbnail.source;
  } catch {}

  try {
    const res = await fetch(`https://api.inaturalist.org/v1/taxa?q=${encodeURIComponent(nomeCientifico)}&per_page=1&rank=species`);
    const data = await res.json();
    const foto = data.results?.[0]?.default_photo?.medium_url;
    if (foto) return foto;
  } catch {}

  return null;
}

function CardPeixe({ peixe, imagem, carregando, onEditar, onDeletar }) {
  return (
    <div className={styles.card}>
      <div className={styles.cardImg}>
        {carregando ? (
          <div className={styles.imgSkeleton} />
        ) : imagem ? (
          <img src={imagem} alt={peixe.nome} />
        ) : (
          <div className={styles.imgPlaceholder}>🐟</div>
        )}
      </div>
      <div className={styles.cardBody}>
        <h3 className={styles.cardNome}>{peixe.nome}</h3>
        <p className={styles.cardCientifico}>{peixe.nomeCientifico}</p>
        <div className={styles.cardStats}>
          <span className={styles.stat}>⚖️ {peixe.pesoMedioKg} kg</span>
          <span className={styles.stat}>📏 {peixe.comprimentoMedioCm} cm</span>
        </div>
        <p className={styles.cardHorario}>⏰ {peixe.melhorHorario}</p>
      </div>
      <div className={styles.cardAcoes}>
        <button className={styles.btnEditar} onClick={() => onEditar(peixe)}>
          <MdEdit /> Editar
        </button>
        <button className={styles.btnDeletar} onClick={() => onDeletar(peixe)}>
          <MdDelete />
        </button>
      </div>
    </div>
  );
}

function PeixesNativos() {
  const [peixes, setPeixes] = useState([]);
  const [imagens, setImagens] = useState({});
  const [carregandoImagens, setCarregandoImagens] = useState(true);
  const [busca, setBusca] = useState('');
  const [peixeDeletar, setPeixeDeletar] = useState(null);
  const navigate = useNavigate();

  useEffect(() => { carregarPeixes(); }, []);

  async function carregarPeixes() {
    try {
      const res = await listarPeixes();
      const lista = res.data;
      setPeixes(lista);
      const imgMap = {};
      await Promise.all(
        lista.map(async p => {
          const img = await buscarImagem(p.nomeCientifico, p.nome);
          if (img) imgMap[p.id] = img;
        })
      );
      setImagens(imgMap);
      setCarregandoImagens(false);
    } catch {
      alert('Erro ao carregar peixes.');
      setCarregandoImagens(false);
    }
  }

  async function handleDeletar() {
    try {
      await deletarPeixe(peixeDeletar.id);
      setPeixeDeletar(null);
      carregarPeixes();
    } catch {
      alert('Erro ao deletar peixe.');
    }
  }

  const filtrados = peixes.filter(p =>
    p.nome.toLowerCase().includes(busca.toLowerCase()) ||
    p.nomeCientifico.toLowerCase().includes(busca.toLowerCase())
  );

  return (
    <div className={styles.container}>
      <Topbar titulo="Peixes Nativos" />
      <div className={styles.conteudo}>
        <div className={styles.header}>
          <div>
            <h2 className={styles.titulo}>Catálogo de Peixes Nativos</h2>
            <p className={styles.sub}>Gerencie as espécies do Lago de Furnas</p>
          </div>
          <button className={styles.btnNovo} onClick={() => navigate('/peixe/novo')}>
            <MdAdd size={18} /> Novo Peixe
          </button>
        </div>

        <div className={styles.buscaWrapper}>
          <MdSearch className={styles.buscaIcon} />
          <input
            className={styles.busca}
            placeholder="Buscar por nome ou nome científico..."
            value={busca}
            onChange={e => setBusca(e.target.value)}
          />
        </div>

        <div className={styles.grid}>
          {filtrados.map(p => (
            <CardPeixe
              key={p.id}
              peixe={p}
              imagem={imagens[p.id]}
              carregando={carregandoImagens}
              onEditar={peixe => navigate('/peixe/editar', { state: peixe })}
              onDeletar={setPeixeDeletar}
            />
          ))}
          {!carregandoImagens && filtrados.length === 0 && (
            <p className={styles.vazio}>Nenhum peixe encontrado.</p>
          )}
        </div>
      </div>

      <Modal show={!!peixeDeletar} onHide={() => setPeixeDeletar(null)} centered>
        <Modal.Body style={{ textAlign: 'center', padding: '32px 28px' }}>
          <div style={{ fontSize: '2.5rem', marginBottom: 12 }}>⚠️</div>
          <p style={{ color: '#6B7280', fontSize: '0.92rem', marginBottom: 6 }}>
            Você está prestes a excluir o peixe:
          </p>
          <p style={{ fontWeight: 700, fontSize: '1.1rem', color: '#1B3D5C', marginBottom: 4 }}>
            {peixeDeletar?.nome}
          </p>
          <p style={{ color: '#6B7280', fontSize: '0.82rem', fontStyle: 'italic', marginBottom: 24 }}>
            {peixeDeletar?.nomeCientifico}
          </p>
          <p style={{ color: '#6B7280', fontSize: '0.85rem', marginBottom: 24 }}>
            Esta ação não poderá ser desfeita.
          </p>
          <div style={{ display: 'flex', gap: 10, justifyContent: 'center' }}>
            <Button variant="light" onClick={() => setPeixeDeletar(null)}>Cancelar</Button>
            <Button style={{ backgroundColor: '#F05A28', border: 'none' }} onClick={handleDeletar}>
              Excluir {peixeDeletar?.nome}
            </Button>
          </div>
        </Modal.Body>
      </Modal>
    </div>
  );
}

export default PeixesNativos;
