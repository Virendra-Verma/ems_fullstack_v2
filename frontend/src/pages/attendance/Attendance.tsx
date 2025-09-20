import React, { useState } from 'react';
import axios from 'axios';

export default function Attendance(){
  const [employeeId, setEmployeeId] = useState<number | ''>('');
  const [date, setDate] = useState('');
  const [status, setStatus] = useState('Present');

  async function mark(e: any){
    e.preventDefault();
    try{
      await axios.post('/api/attendance/mark',{ employeeId: Number(employeeId), date: date, status }, { headers: { Authorization: localStorage.getItem('token') ? `Bearer ${localStorage.getItem('token')}` : '' } });
      alert('Marked');
    }catch(err){
      console.error(err);
      alert('Failed');
    }
  }

  return (
    <div>
      <h3>Mark Attendance</h3>
      <form onSubmit={mark}>
        <div><input placeholder='Employee ID' value={employeeId} onChange={e => setEmployeeId(e.target.value === '' ? '' : Number(e.target.value))} /></div>
        <div><input type='date' value={date} onChange={e => setDate(e.target.value)} /></div>
        <div>
          <select value={status} onChange={e => setStatus(e.target.value)}>
            <option>Present</option>
            <option>Absent</option>
            <option>Leave</option>
          </select>
        </div>
        <button type='submit'>Mark</button>
      </form>
    </div>
  )
}
