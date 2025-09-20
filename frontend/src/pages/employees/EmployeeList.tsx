import React, { useEffect, useState } from 'react';
import axios from 'axios';

type Employee = {
  id?: number;
  firstName: string;
  lastName?: string;
  email?: string;
  department?: string;
  dateOfJoining?: string;
  role?: string;
  salary?: number;
};

export default function EmployeeList(){
  const [emps, setEmps] = useState<Employee[]>([]);
  useEffect(() => { fetchAll() }, []);

  async function fetchAll(){
    try{
      const res = await axios.get('/api/employees', { headers: { Authorization: localStorage.getItem('token') ? `Bearer ${localStorage.getItem('token')}` : '' } });
      setEmps(res.data);
    }catch(e){
      console.error(e);
      setEmps([]);
    }
  }

  return (
    <div>
      <h3>Employees</h3>
      <table border={1} cellPadding={8} style={{borderCollapse:'collapse',width:'100%'}}>
        <thead><tr><th>ID</th><th>Name</th><th>Email</th><th>Dept</th><th>DOJ</th><th>Salary</th></tr></thead>
        <tbody>
          {emps.map(e => (
            <tr key={e.id}>
              <td>{e.id}</td>
              <td>{e.firstName} {e.lastName}</td>
              <td>{e.email}</td>
              <td>{e.department}</td>
              <td>{e.dateOfJoining?.split('T')[0]}</td>
              <td>{e.salary}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
