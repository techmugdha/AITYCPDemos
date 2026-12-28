import electronicsImg from '../assets/images/electronics.webp';
import clothesImg from '../assets/images/clothes.jpg';
import { useEffect, useState } from 'react';
import axios from 'axios';
import { useNavigate } from 'react-router-dom';

function ECart() {
  const [allCategories, setAllCategories] = useState([]);

  const navigate = useNavigate();
  // to deploy react on Netlify use command - npm run build. it will create dis folder
  // var urlForCategories = `https://localhost:44380/api/ProductsData/categories`;
  // var urlForCategories = `https://localhost:44380/api/ProductsData/categories1`;
  var urlForCategories = `https://ycp-axhuhacnchhdfhcn.canadacentral-01.azurewebsites.net/api/ProductsData/categories1`;

  const getAllCategories = () => {
    axios.get(urlForCategories).then((result) => setAllCategories(result.data));
  };

  useEffect(() => {
    getAllCategories();
  }, []);

  return (
    <div className='container-fluid'>
      <h1 className='text-waring'>Shopping Cart</h1>
      <hr></hr>
      <h3 className='text-success'>Select Category to View Products</h3>
      <div className='row mt-4'>
        <div className='col-md-6'>
          <div className='card shadow'>
            {allCategories.map((c) => {
              return (
                <div key={c.CategoryId} className='mb-3'>
                  <img
                    src={'https://localhost:44380/' + c.CategoryImage}
                    alt='categoryies'
                    className='card-img-top'
                    height='250'
                  />
                  <div className='card-body text-center'>
                    <h4>{c.CategoryName}</h4>
                    <button
                      className='btn btn-primary'
                      onClick={() => {
                        console.log(
                          '/api/ProductsData/products/' + c.CategoryId,
                        );
                        // navigate('/api/ProductsData/products/' + c.CategoryId);
                        navigate('/displayproducts/' + c.CategoryId);
                      }}
                    >
                      View Products
                    </button>
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      </div>
    </div>
  );
}

export default ECart;
