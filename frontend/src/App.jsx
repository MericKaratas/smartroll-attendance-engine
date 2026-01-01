import React from 'react'
import { Routes, Route, NavLink, Navigate } from 'react-router-dom'
import Navbar from './components/Navbar'
import Teacher from './pages/teacher/Teacher'
import Student from './pages/student/Student'
import Login from './pages/Login'
import Logout from './pages/Logout'
import ForgotPassword from './pages/ForgotPassword' 
import ProtectedRoute from './components/ProtectedRoute'   



function Home(){
  return (
    <div className="container">
      <section style={{padding:'16px 0 8px'}}>
        <h1>SmartRoll • Red & White UI</h1>
        <p className="muted small">Minimal, beyaz ağırlıklı; menü kırmızı. Kod var, ama DB/API yok.</p>
      </section>
      <div className="grid">
        <div className="card">
          <h3>Teacher</h3>
          <p className="muted small">Dashboard, Schedule, Start Session (boş), Import Students, Roster</p>
          <NavLink className="btn primary" to="/teacher">Go to Teacher</NavLink>
        </div>
        <div className="card">
          <h3>Student</h3>
          <p className="muted small">Dashboard, Schedule, Attendance (ders materyali yok)</p>
          <NavLink className="btn primary" to="/student">Go to Student</NavLink>
        </div>
      </div>
      <div className="footer">© SmartRoll</div>
    </div>
  )
}

export default function App(){
  return (
    <>
      <Navbar />
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/login" element={<Login />} />
        <Route path="/forgot-password" element={<ForgotPassword />} />

        {/* Teacher alanı sadece teacher rolüne açık */}
        <Route element={<ProtectedRoute allow={['teacher']} />}>
          <Route path="/teacher/*" element={<Teacher />} />
        </Route>

        {/* Student alanı sadece student rolüne açık */}
        <Route element={<ProtectedRoute allow={['student']} />}>
          <Route path="/student/*" element={<Student />} />
        </Route>

        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </>
  )
}
