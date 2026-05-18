import { Link } from 'react-router-dom';
import { MdLightbulb, MdCloud } from 'react-icons/md';
import { FaFish } from 'react-icons/fa';
import NavbarUsuario from '../../../componentes/NavbarUsuario/NavbarUsuario';
import { useAuth } from '../../../context/AuthContext';
import styles from './DashboardUsuario.module.css';

const recursos = [
  { to: '/usuario/peixes', icon: <FaFish />, label: 'Peixes Nativos', desc: 'Consulte o catálogo de espécies de peixes nativos', cor: '#0077b6' },
  { to: '/usuario/dicas', icon: <MdLightbulb />, label: 'Dicas de Pesca', desc: 'Guias e técnicas para diferentes níveis', cor: '#d97706' },
  { to: '/usuario/clima', icon: <MdCloud />, label: 'Clima', desc: 'Condições climáticas e informações lunares', cor: '#7c3aed' },
];

function DashboardUsuario() {
  const { user } = useAuth();

  return (
    <div className={styles.container}>
      <NavbarUsuario />

      <div className={styles.hero}>
        <h1 className={styles.heroTitle}>Olá, {user?.nome || 'Pescador'}!</h1>
        <p className={styles.heroSub}>Bem-vindo ao Fisgada Certa. O que você quer explorar hoje?</p>
      </div>

      <div className={styles.secao}>
        <h2 className={styles.secaoTitulo}>Explorar</h2>
        <p className={styles.secaoSub}>Acesse informações de pesca em tempo real</p>

        <div className={styles.grid}>
          {recursos.map((r) => (
            <Link to={r.to} key={r.to} className={styles.card} style={{ borderTop: `4px solid ${r.cor}` }}>
              <div className={styles.cardIconBox} style={{ background: r.cor }}>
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

export default DashboardUsuario;
