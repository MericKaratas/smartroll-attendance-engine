import { useEffect } from 'react';
import { useNavigate } from 'react-router-dom';

export default function Logout(){
  const nav = useNavigate();
  useEffect(()=>{
    localStorage.removeItem('sr_token');
    localStorage.removeItem('sr_role');
    localStorage.removeItem('sr_teacherId');
    localStorage.removeItem('sr_studentId');
    localStorage.removeItem('sr_display');
    nav('/login', { replace:true });
  }, [nav]);
  return null;
}
