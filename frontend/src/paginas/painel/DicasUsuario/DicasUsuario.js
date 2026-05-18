import { useState, useEffect } from 'react';
import { MdLightbulb, MdAutoAwesome } from 'react-icons/md';
import NavbarUsuario from '../../../componentes/NavbarUsuario/NavbarUsuario';
import { useAuth } from '../../../context/AuthContext';
import { obterUsuario } from '../../../services/usuarioAPI';
import { gerarDicasPesca } from '../../../services/geminiAPI';
import { buscarVideo } from '../../../services/youtubeAPI';
import styles from './DicasUsuario.module.css';

function SecaoIA({ usuario }) {
  const [dicas, setDicas] = useState(null);
  const [videos, setVideos] = useState({});
  const [carregando, setCarregando] = useState(false);
  const [erro, setErro] = useState('');

  async function gerarDicas() {
    setCarregando(true);
    setErro('');
    setDicas(null);
    setVideos({});
    try {
      const nome = usuario?.nome || 'Pescador';
      const nivel = usuario?.nivelPescadorDescricao || usuario?.nivelPescador || 'Iniciante';
      const tips = await gerarDicasPesca(nome, nivel);
      setDicas(tips);

      const videoMap = {};
      await Promise.all(
        tips.map(async (tip, i) => {
          try {
            const v = await buscarVideo(tip.buscaYoutube);
            if (v) videoMap[i] = v;
          } catch {
            // YouTube indisponível ou sem chave — exibe a dica sem vídeo
          }
        })
      );
      setVideos(videoMap);
    } catch (err) {
      const detalhe = err?.response?.data?.error?.message || err?.message || 'Erro desconhecido';
      setErro(`Erro ao gerar dicas: ${detalhe}`);
    } finally {
      setCarregando(false);
    }
  }

  return (
    <div className={styles.iaSection}>
      <div className={styles.iaHeader}>
        <div className={styles.iaIconBox}><MdAutoAwesome /></div>
        <div className={styles.iaHeaderTexto}>
          <h3 className={styles.iaTitulo}>Dicas Personalizadas por IA</h3>
          <p className={styles.iaSub}>
            Geradas para <strong>{usuario?.nome || 'você'}</strong> — nível{' '}
            <span className={styles.iaNivel}>{usuario?.nivelPescador || usuario?.nivelPescadorDescricao || 'Iniciante'}</span>
          </p>
        </div>
        <button className={styles.iaBtn} onClick={gerarDicas} disabled={carregando}>
          {carregando ? (
            <span className={styles.spinner} />
          ) : (
            <><MdAutoAwesome /> {dicas ? 'Gerar novas' : 'Gerar dicas'}</>
          )}
        </button>
      </div>

      {erro && <p className={styles.iaErro}>{erro}</p>}

      {carregando && (
        <p className={styles.iaAguarde}>✨ A IA está analisando seu perfil e criando dicas personalizadas...</p>
      )}

      {dicas && !carregando && (
        <div className={styles.iaGrid}>
          {dicas.map((d, i) => (
            <div key={i} className={styles.iaCard}>
              <div className={styles.iaCardNumero}>{i + 1}</div>
              <h4 className={styles.iaCardTitulo}>{d.titulo}</h4>
              <p className={styles.iaCardDesc}>{d.descricao}</p>
              {videos[i] && (
                <div className={styles.iaVideo}>
                  <iframe
                    src={`https://www.youtube.com/embed/${videos[i].videoId}`}
                    title={videos[i].titulo}
                    allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
                    allowFullScreen
                  />
                  <p className={styles.iaVideoCanal}>📺 {videos[i].canal}</p>
                </div>
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

function DicasUsuario() {
  const { user } = useAuth();
  const [perfil, setPerfil] = useState(null);

  const userId =
    user?.nameid ||
    user?.['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ||
    user?.sub;

  useEffect(() => {
    if (userId) {
      obterUsuario(userId)
        .then(res => setPerfil(res.data))
        .catch(() => setPerfil({ nome: user?.nome, nivelPescador: 'Iniciante' }));
    } else {
      setPerfil({ nome: user?.nome, nivelPescador: 'Iniciante' });
    }
  }, [userId, user]);

  return (
    <div className={styles.container}>
      <NavbarUsuario />
      <div className={styles.conteudo}>
        <div className={styles.header}>
          <div className={styles.iconBox}><MdLightbulb /></div>
          <div>
            <h2 className={styles.titulo}>Dicas de Pesca</h2>
            <p className={styles.sub}>Guias e técnicas para todos os níveis</p>
          </div>
        </div>

        <SecaoIA usuario={perfil} />
      </div>
    </div>
  );
}

export default DicasUsuario;
