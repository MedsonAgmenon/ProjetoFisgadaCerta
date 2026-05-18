import { Navigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';

function RotaPrivada({ children, role }) {
  const { token, user } = useAuth();

  if (!token) return <Navigate to="/login" replace />;

  if (role && user?.role !== role) {
    return <Navigate to={user?.role === 'Admin' ? '/' : '/usuario'} replace />;
  }

  return children;
}

export default RotaPrivada;
