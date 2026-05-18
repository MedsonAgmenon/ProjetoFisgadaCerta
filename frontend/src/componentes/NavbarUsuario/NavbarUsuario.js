import { NavLink, useNavigate } from 'react-router-dom';
import { MdWater, MdLightbulb, MdCloud, MdHome, MdLogout } from 'react-icons/md';
import { useAuth } from '../../context/AuthContext';
import logo from '../../assets/logo.png';
import styles from './NavbarUsuario.module.css';

function NavbarUsuario() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  function handleLogout() {
    logout();
    navigate('/login');
  }

  return (
    <nav className={styles.navbar}>
      <div className={styles.brand}>
        <img src={logo} alt="Fisgada Certa" className={styles.brandImg} />
      </div>

      <div className={styles.links}>
        <NavLink to="/usuario" end className={({ isActive }) => isActive ? `${styles.link} ${styles.active}` : styles.link}>
          <MdHome /> Dashboard
        </NavLink>
        <NavLink to="/usuario/peixes" className={({ isActive }) => isActive ? `${styles.link} ${styles.active}` : styles.link}>
          <MdWater /> Peixes
        </NavLink>
        <NavLink to="/usuario/dicas" className={({ isActive }) => isActive ? `${styles.link} ${styles.active}` : styles.link}>
          <MdLightbulb /> Dicas
        </NavLink>
        <NavLink to="/usuario/clima" className={({ isActive }) => isActive ? `${styles.link} ${styles.active}` : styles.link}>
          <MdCloud /> Clima
        </NavLink>
      </div>

      <div className={styles.userArea}>
        <span className={styles.userName}>{user?.nome || 'Usuário'}</span>
        <button className={styles.logoutBtn} onClick={handleLogout}>
          <MdLogout /> Sair
        </button>
      </div>
    </nav>
  );
}

export default NavbarUsuario;
