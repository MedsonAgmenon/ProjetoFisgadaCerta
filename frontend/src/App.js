/* C5: rotas aninhadas com Outlet — elimina repetição do wrapper admin */
import { BrowserRouter, Routes, Route, Outlet } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import RotaPrivada from './componentes/RotaPrivada/RotaPrivada';
import Sidebar from './componentes/sidebar/Sidebar';
import Login from './paginas/Login/Login';
import Home from './paginas/Home/Home';
import Usuarios from './paginas/Usuarios/Usuarios';
import NovoUsuario from './paginas/NovoUsuario/NovoUsuario';
import EditarUsuario from './paginas/EditarUsuario/EditarUsuario';
import PeixesNativos from './paginas/PeixesNativos/PeixesNativos';
import NovoPeixeNativo from './paginas/NovoPeixeNativo/NovoPeixeNativo';
import EditarPeixeNativo from './paginas/EditarPeixeNativo/EditarPeixeNativo';
import Clima from './paginas/Clima/Clima';
import Cadastro from './paginas/Cadastro/Cadastro';
import DashboardUsuario from './paginas/painel/DashboardUsuario/DashboardUsuario';
import PeixesUsuario from './paginas/painel/PeixesUsuario/PeixesUsuario';
import DicasUsuario from './paginas/painel/DicasUsuario/DicasUsuario';
import ClimaUsuario from './paginas/painel/ClimaUsuario/ClimaUsuario';
import './App.css';

function AdminLayout() {
  return (
    <div className="app-layout">
      <Sidebar />
      <main className="app-main">
        <Outlet />
      </main>
    </div>
  );
}

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login"     element={<Login />} />
          <Route path="/cadastrar" element={<Cadastro />} />

          {/* Rotas do Administrador — um único wrapper para todas */}
          <Route element={<RotaPrivada role="Admin"><AdminLayout /></RotaPrivada>}>
            <Route path="/"               element={<Home />} />
            <Route path="/usuarios"       element={<Usuarios />} />
            <Route path="/usuario/novo"   element={<NovoUsuario />} />
            <Route path="/usuario/editar" element={<EditarUsuario />} />
            <Route path="/peixes"         element={<PeixesNativos />} />
            <Route path="/peixe/novo"     element={<NovoPeixeNativo />} />
            <Route path="/peixe/editar"   element={<EditarPeixeNativo />} />
            <Route path="/clima"          element={<Clima />} />
          </Route>

          {/* Rotas do Usuário */}
          <Route element={<RotaPrivada role="Usuario"><Outlet /></RotaPrivada>}>
            <Route path="/usuario"        element={<DashboardUsuario />} />
            <Route path="/usuario/peixes" element={<PeixesUsuario />} />
            <Route path="/usuario/dicas"  element={<DicasUsuario />} />
            <Route path="/usuario/clima"  element={<ClimaUsuario />} />
          </Route>
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}

export default App;
