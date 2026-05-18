import { Link, useNavigate } from 'react-router-dom';
import styles from './Sidebar.module.css';
import SidebarItem from '../SidebarItem/SidebarItem';
import { MdPeople, MdWater, MdCloud, MdLogout } from 'react-icons/md';
import { useAuth } from '../../context/AuthContext';
import logo from '../../assets/logo.png';

function Sidebar() {
  const { logout } = useAuth();
  const navigate = useNavigate();

  function handleLogout() {
    logout();
    navigate('/login');
  }

  return (
    <div className={styles.wrapper}>
      <div className={styles.sidebar}>
        <div className={styles.logoArea}>
          <Link to="/" className={styles.logoBox}>
            <img src={logo} alt="Fisgada Certa" className={styles.logoImg} />
            <div className={styles.logoSub}>Painel Admin</div>
          </Link>
        </div>

        <nav className={styles.nav}>
          <span className={styles.navLabel}>Menu</span>
          <SidebarItem to="/usuarios" icon={<MdPeople />} label="Usuários" />
          <SidebarItem to="/peixes" icon={<MdWater />} label="Peixes Nativos" />
          <SidebarItem to="/clima" icon={<MdCloud />} label="Clima" />

          <div className={styles.navDivider} />
          <button className={styles.logoutBtn} onClick={handleLogout}>
            <MdLogout className={styles.logoutIcon} />
            <span className={styles.logoutLabel}>Sair</span>
          </button>
        </nav>

        <div className={styles.footer}>© 2025 Fisgada Certa</div>
      </div>
    </div>
  );
}

export default Sidebar;
