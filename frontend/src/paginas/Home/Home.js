import styles from './Home.module.css';
import { MdPeople, MdWater, MdCloud } from 'react-icons/md';
import { Link } from 'react-router-dom';

const recursos = [
  { to: '/usuarios', icon: <MdPeople />, label: 'Usuários', desc: 'Gerencie e exclua os usuários cadastrados no sistema' },
  { to: '/peixes', icon: <MdWater />, label: 'Peixes Nativos', desc: 'Adicione, edite e exclua espécies do catálogo' },
  { to: '/clima', icon: <MdCloud />, label: 'Clima', desc: 'Previsão em tempo real — Lago de Furnas via Open-Meteo' },
];

function Home() {
  return (
    <div className={styles.container}>

      <div className={styles.hero}>
        <h1 className={styles.heroTitle}>Fisgada Certa</h1>
        <p className={styles.heroSub}>Técnicas, locais e equipamentos para pescadores</p>
        <Link to="/peixes" className={styles.heroCta}>Começar</Link>
      </div>

      <div className={styles.secao}>
        <h2 className={styles.secaoTitulo}>Recursos</h2>
        <p className={styles.secaoSub}>Ferramentas para gerenciar sua plataforma de pesca</p>

        <div className={styles.grid}>
          {recursos.map((r) => (
            <Link to={r.to} key={r.to} className={styles.card}>
              <div className={styles.cardIconBox}>
                <span className={styles.cardIcon}>{r.icon}</span>
              </div>
              <h6 className={styles.cardLabel}>{r.label}</h6>
              <p className={styles.cardDesc}>{r.desc}</p>
            </Link>
          ))}
        </div>
      </div>
    </div>
  );
}

export default Home;
