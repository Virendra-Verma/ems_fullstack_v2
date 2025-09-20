import React from 'react';
import { Routes, Route, Link } from 'react-router-dom';
import EmployeeList from './employees/EmployeeList';
import Login from './auth/Login';
import Attendance from './attendance/Attendance';

export default function App(){
  return (
    <div style={{fontFamily:'sans-serif',padding:20}}>
      <header style={{display:'flex',gap:10,alignItems:'center',marginBottom:20}}>
        <h2>EMS Demo</h2>
        <nav>
          <Link to='/employees'>Employees</Link> | <Link to='/attendance'>Attendance</Link> | <Link to='/login'>Login</Link>
        </nav>
      </header>
      <Routes>
        <Route path='/' element={<EmployeeList />} />
        <Route path='/employees' element={<EmployeeList />} />
        <Route path='/attendance' element={<Attendance />} />
        <Route path='/login' element={<Login />} />
      </Routes>
    </div>
  )
}
