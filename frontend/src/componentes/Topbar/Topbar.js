import styles from './Topbar.module.css';

function Topbar({ titulo }) {
  return (
    <div className={styles.topbar}>
      <h5 className={styles.titulo}>{titulo}</h5>
      <span className={styles.badge}>Fisgada Certa</span>
    </div>
  );
}

export default Topbar;
