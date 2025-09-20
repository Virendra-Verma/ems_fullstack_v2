import React, { useState } from 'react';
import axios from 'axios';
import { useNavigate } from 'react-router-dom';

export default function Login(){
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const nav = useNavigate();

  async function submit(e: any){
    e.preventDefault();
    try{
      const res = await axios.post('/api/auth/login',{ username, password });
      const token = res.data.token;
      localStorage.setItem('token', token);
      alert('Logged in');
      nav('/employees');
    }catch(err){
      console.error(err);
      alert('Login failed');
    }
  }

  return (
    <div>
      <h3>Login</h3>
      <form onSubmit={submit}>
        <div><input placeholder='username' value={username} onChange={e => setUsername(e.target.value)} /></div>
        <div><input placeholder='password' type='password' value={password} onChange={e => setPassword(e.target.value)} /></div>
        <button type='submit'>Login</button>
      </form>
    </div>
  )
}
