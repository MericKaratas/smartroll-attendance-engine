// src/components/Navbar.jsx
import React from 'react';
import { useLocation, useNavigate } from 'react-router-dom';

export default function Navbar() {
  const nav = useNavigate();
  const { pathname } = useLocation();

  // Login sayfasında navbar gösterme
  if (pathname.toLowerCase().startsWith('/login')) return null;

  const name = localStorage.getItem('sr_display')
            || localStorage.getItem('sr_name')
            || '';
  const role = localStorage.getItem('sr_role'); // 'teacher' | 'student'

  const onLogout = () => {
    localStorage.removeItem('sr_token');
    localStorage.removeItem('sr_role');
    localStorage.removeItem('sr_teacherId');
    localStorage.removeItem('sr_studentId');
    localStorage.removeItem('sr_display');
    localStorage.removeItem('sr_name');
    nav('/login', { replace: true });
  };

  return (
    <header style={styles.bar}>
      <div /> {/* sol boşluk */}
      <div style={styles.user}>
        <span style={styles.hello}>
          Hi{ name ? `, ${name}` : ''}{ role ? ` (${role})` : '' }
        </span>
        <button className="btn" onClick={onLogout}>Logout</button>
      </div>
    </header>
  );
}

const styles = {
  bar: {
    position: 'sticky', top: 0, zIndex: 20,
    display: 'flex', justifyContent: 'space-between', alignItems: 'center',
    height: 56, padding: '0 16px',
    background: '#fff', borderBottom: '1px solid var(--border)',
  },
  user: { display: 'flex', alignItems: 'center', gap: 12 },
  hello: { fontSize: 14, color: 'var(--text)' },
};
