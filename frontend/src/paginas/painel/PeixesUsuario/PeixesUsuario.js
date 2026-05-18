import { useState, useEffect } from 'react';
import { MdWater, MdSearch, MdClose } from 'react-icons/md';
import NavbarUsuario from '../../../componentes/NavbarUsuario/NavbarUsuario';
import { listarPeixes } from '../../../services/peixeNativoAPI';
import styles from './PeixesUsuario.module.css';

async function buscarImagem(nomeCientifico, nomeComum) {
  // 1ª tentativa: Wikipedia EN pelo nome científico
  try {
    const res = await fetch(
      `https://en.wikipedia.org/api/rest_v1/page/summary/${encodeURIComponent(nomeCientifico)}`
    );
    const data = await res.json();
    if (data.thumbnail?.source) return data.thumbnail.source;
  } catch {}

  // 2ª tentativa: Wikipedia PT pelo nome comum
  try {
    const res = await fetch(
      `https://pt.wikipedia.org/api/rest_v1/page/summary/${encodeURIComponent(nomeComum)}`
    );
    const data = await res.json();
    if (data.thumbnail?.source) return data.thumbnail.source;
  } catch {}

  // 3ª tentativa: iNaturalist (banco de fotos de espécies)
  try {
    const res = await fetch(
      `https://api.inaturalist.org/v1/taxa?q=${encodeURIComponent(nomeCientifico)}&per_page=1&rank=species`
    );
    const data = await res.json();
    const foto = data.results?.[0]?.default_photo?.medium_url;
    if (foto) return foto;
  } catch {}

  return null;
}

function CardPeixe({ peixe, imagem, carregando, onClick }) {
  return (
    <div className={styles.card} onClick={() => onClick(peixe, imagem)}>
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
      <div className={styles.cardHover}>Ver detalhes</div>
    </div>
  );
}

function ModalPeixe({ peixe, imagem, onClose }) {
  if (!peixe) return null;
  return (
    <div className={styles.overlay} onClick={onClose}>
      <div className={styles.modal} onClick={e => e.stopPropagation()}>
        <button className={styles.modalClose} onClick={onClose}><MdClose /></button>

        <div className={styles.modalTopo}>
          {imagem ? (
            <img src={imagem} alt={peixe.nome} className={styles.modalImg} />
          ) : (
            <div className={styles.modalImgPlaceholder}>🐟</div>
          )}
          <div className={styles.modalTitulos}>
            <h2 className={styles.modalNome}>{peixe.nome}</h2>
            <p className={styles.modalCientifico}>{peixe.nomeCientifico}</p>
            <p className={styles.modalDesc}>{peixe.descricao}</p>
          </div>
        </div>

        <div className={styles.modalGrid}>
          <div className={styles.modalItem}>
            <span className={styles.modalLabel}>🏠 Habitat</span>
            <span className={styles.modalValor}>{peixe.habitatDescricao}</span>
          </div>
          <div className={styles.modalItem}>
            <span className={styles.modalLabel}>🎣 Isca recomendada</span>
            <span className={styles.modalValor}>{peixe.isca}</span>
          </div>
          <div className={styles.modalItem}>
            <span className={styles.modalLabel}>⏰ Melhor horário</span>
            <span className={styles.modalValor}>{peixe.melhorHorario}</span>
          </div>
          <div className={styles.modalItem}>
            <span className={styles.modalLabel}>🌿 Melhor estação</span>
            <span className={styles.modalValor}>{peixe.melhorEstacao}</span>
          </div>
          <div className={styles.modalItem}>
            <span className={styles.modalLabel}>⚖️ Peso médio</span>
            <span className={styles.modalValor}>{peixe.pesoMedioKg} kg</span>
          </div>
          <div className={styles.modalItem}>
            <span className={styles.modalLabel}>📏 Comprimento médio</span>
            <span className={styles.modalValor}>{peixe.comprimentoMedioCm} cm</span>
          </div>
        </div>
      </div>
    </div>
  );
}

function PeixesUsuario() {
  const [peixes, setPeixes] = useState([]);
  const [imagens, setImagens] = useState({});
  const [carregandoImagens, setCarregandoImagens] = useState(true);
  const [busca, setBusca] = useState('');
  const [selecionado, setSelecionado] = useState(null);
  const [imgSelecionada, setImgSelecionada] = useState(null);

  useEffect(() => {
    listarPeixes()
      .then(async res => {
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
      })
      .catch(() => {
        alert('Erro ao carregar peixes.');
        setCarregandoImagens(false);
      });
  }, []);

  const filtrados = peixes.filter(p =>
    p.nome.toLowerCase().includes(busca.toLowerCase()) ||
    p.nomeCientifico.toLowerCase().includes(busca.toLowerCase())
  );

  function abrirModal(peixe, imagem) {
    setSelecionado(peixe);
    setImgSelecionada(imagem || null);
  }

  return (
    <div className={styles.container}>
      <NavbarUsuario />
      <div className={styles.conteudo}>
        <div className={styles.header}>
          <div className={styles.iconBox}><MdWater /></div>
          <div>
            <h2 className={styles.titulo}>Peixes Nativos</h2>
            <p className={styles.sub}>Catálogo de espécies do Lago de Furnas — clique para ver detalhes</p>
          </div>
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
              onClick={abrirModal}
            />
          ))}
          {!carregandoImagens && filtrados.length === 0 && (
            <p className={styles.vazio}>Nenhum peixe encontrado.</p>
          )}
        </div>
      </div>

      <ModalPeixe
        peixe={selecionado}
        imagem={imgSelecionada}
        onClose={() => { setSelecionado(null); setImgSelecionada(null); }}
      />
    </div>
  );
}

export default PeixesUsuario;
