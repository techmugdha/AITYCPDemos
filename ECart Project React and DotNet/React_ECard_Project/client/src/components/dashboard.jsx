import { Link, Route, Routes } from 'react-router-dom';
import Home from './home';
import About from './about';
import Contact from './contact';
import ECart from './ecart';
import DisplayProducts from './displayproduts';

function Dashboard() {
  return (
    <div className='container'>
      {/* Logo */}
      <div className='d-flex align-items-centre'>
        <img
          src='/flower.jpg'
          alt='logo'
          height={100}
          width={100}
          className='img-fluid rounded-circle me-3'
        />
        <h1 className='text-primary mb-0'>Dashboard Component</h1>
      </div>
      <hr></hr>
      {/* Navbar */}
      <nav className='navbar navbar-expand-lg navbar-light bg-light rounded'>
        <div className='container-fluid'>
          <ul className='navbar-nav mx-auto'>
            <li className='nave-item'>
              <Link to='/home' className='nav-link'>
                Home
              </Link>
            </li>
            <li className='nave-item'>
              <Link to='/about' className='nav-link'>
                About Us
              </Link>
            </li>
            <li className='nav-item'>
              <Link to='/contact' className='nav-link'>
                Contact
              </Link>
            </li>

            <li className='nav-item'>
              <Link to='/ecart' className='nav-link'>
                ECart
              </Link>
            </li>
          </ul>
        </div>
      </nav>
      <hr></hr>
      <Routes>
        <Route path='/' element={<Home />} />
        <Route path='/home' element={<Home />} />
        <Route path='/about' element={<About />} />
        <Route path='/contact' element={<Contact />} />
        <Route path='/ecart' element={<ECart />} />
        <Route
          path='displayproducts/:CategoryId'
          element={<DisplayProducts />}
        />
        {/* /api/ProductsData/products */}
        <Route
          path='*'
          element={<h1 className='text-danger'>404 Not Found</h1>}
        />
      </Routes>
    </div>
  );
}

export default Dashboard;
