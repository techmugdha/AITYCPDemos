import { createRoot } from 'react-dom/client';
import Dashboard from './components/dashboard';
import { BrowserRouter } from 'react-router-dom';
import '../node_modules/bootstrap/dist/css/bootstrap.css';

createRoot(document.getElementById('root')).render(
  <BrowserRouter>
    <Dashboard />
  </BrowserRouter>,
);
