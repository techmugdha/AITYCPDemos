import axios from 'axios';
import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';

function DisplayProducts() {
  const { CategoryId } = useParams();

  console.log(typeof CategoryId);

  const [products, setProducts] = useState([]);

  var urlForProducts = `https://localhost:44380/api/Productsdata/products/`;

  const getProductByCategory = () => {
    axios
      .get(urlForProducts + CategoryId)
      .then((response) => {
        console.log(response.data);
        setProducts(response.data);
      })
      .catch((error) => {
        console.log(error);
      });
  };

  useEffect(() => {
    getProductByCategory();
  }, []);

  return (
    <div className='container'>
      <h1 className='text-info'>List Of Products</h1>
      <hr></hr>
      <div className='row'>
        {products.map((p) => {
          // console.log(p.ProductImage);
          return (
            <div className='row' key={p.ProductId}>
              <section className='card' style={{ maxWidth: '320px' }}>
                <img
                  src={'https://localhost:44380/' + p.ProductImage}
                  className='card-img-top'
                  alt='products'
                />
                <div className='card-body'>
                  <h4 className='card-title'>{p.ProductName}</h4>
                  <p className='card-text'>{p.Description}</p>
                  <p className='card-text'>Price: Rs.{p.Price}</p>
                  <p className='card-text'>{p.Deals}</p>
                  {/* <p className='card-text'>{p.IsInStock}</p> */}
                  <a href='#' className='btn-solid theme-warning'>
                    Add To Cart
                  </a>
                </div>
              </section>
            </div>
          );
        })}
      </div>
    </div>
  );
}

export default DisplayProducts;
