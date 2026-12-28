import axios from 'axios';
import { useEffect, useState } from 'react';
import '../node_modules/bootstrap/dist/css/bootstrap.css';

function Dashboard() {
  const [emps, setEmps] = useState([]);
  const [emp, setEmp] = useState({ Id: 0, Name: '', Address: '' });

  var url = `https://localhost:44355/api/Emps`;

  const getEmps = () => {
    axios.get(url).then((result) => {
      setEmps(result.data);
    });
  };

  useEffect(() => {
    getEmps();
  }, []);

  const OnTextChange = (args) => {
    const copyOfEmp = { ...emp };
    copyOfEmp[args.target.name] = args.target.value;
    setEmp(copyOfEmp);
  };

  const AddRecords = () => {
    debugger;
    axios.post(url, emp).then((result) => {
      if (result.status == 201) {
        alert('Add');
        setEmp({ Id: 0, Name: '', Address: '' });
        getEmps();
      }
    });
  };

  const UpdateRecords = () => {
    debugger;
    axios.put(url + '/' + emp.Id, emp).then((result) => {
      if (result.status == 204) {
        setEmp({ Id: 0, Name: '', Address: '' });
        getEmps();
      }
    });
  };

  const RemoveRecord = (id) => {
    axios.delete(url + '/' + id).then((result) => {
      if (result.status == 204) {
        getEmps();
      }
    });
  };

  return (
    <>
      <h1>Dashboard</h1>
      <hr></hr>
      <div className='container table-responsive'>
        <table className='table table-bordered'>
          <tbody>
            <tr>
              <td>Name</td>
              <td>
                <input
                  type='text'
                  name='Name'
                  value={emp.Name}
                  onChange={OnTextChange}
                />
              </td>
            </tr>
            <tr>
              <td>Address</td>
              <td>
                <input
                  type='text'
                  name='Address'
                  value={emp.Address}
                  onChange={OnTextChange}
                />
              </td>
            </tr>
            <tr>
              <td colSpan={2}>
                <button
                  className='btn btn-primary'
                  onClick={() => {
                    AddRecords();
                  }}
                >
                  Add Record
                </button>{' '}
                {'   '}
                <button className='btn btn-success' onClick={UpdateRecords}>
                  Update Record
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
      <hr></hr>
      <div className='container table-responsive'>
        <div className='row'>
          <table className='table table-bordered'>
            <thead>
              <tr>
                <th>Id</th>
                <th>Name</th>
                <th>Address</th>
              </tr>
            </thead>
            <tbody>
              {emps.map((e) => {
                return (
                  <tr key={e.Id}>
                    <td>{e.Id}</td>
                    <td>{e.Name}</td>
                    <td>{e.Address}</td>
                    <td>
                      <button
                        onClick={() => {
                          setEmp(e);
                        }}
                        className='btn btn-warning'
                      >
                        Edit
                      </button>
                    </td>
                    <td>
                      <button
                        onClick={() => {
                          RemoveRecord(e.Id);
                        }}
                        className='btn btn-danger'
                      >
                        Delete
                      </button>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </div>
    </>
  );
}

export default Dashboard;
