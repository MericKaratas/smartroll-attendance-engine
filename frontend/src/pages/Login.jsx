// src/pages/Login.jsx
import React, { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'

export default function Login() {
  const [role, setRole] = useState('teacher')        // 'teacher' | 'student'
  const [usernameOrNo, setUsernameOrNo] = useState('') // ahoca | 1001
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  const nav = useNavigate()

  // Eğer zaten giriş yapılmışsa login ekranında tutma
  useEffect(() => {
  const token = localStorage.getItem('sr_token')
  const r = localStorage.getItem('sr_role')
  const force = new URL(window.location.href).searchParams.get('force')
  if (token && r && !force) {
    nav(r === 'teacher' ? '/teacher/dashboard' : '/student/dashboard', { replace: true })
  }
}, [nav])


  async function httpLogin(body) {
    const res = await fetch('/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
      body: JSON.stringify(body),
    })
    const text = await res.text()
    const data = text ? (() => { try { return JSON.parse(text) } catch { return text } })() : null
    if (!res.ok) {
      const msg = typeof data === 'string' ? data : (data?.message || data?.title || 'Giriş başarısız')
      throw new Error(msg)
    }
    return data
  }

  async function onSubmit(e) {
    e.preventDefault()
    setError('')
    if (!usernameOrNo.trim() || !password) {
      setError('Kullanıcı/Öğrenci no ve şifre zorunludur.')
      return
    }
    setLoading(true)
    try {
      const payload = { role, usernameOrNo: usernameOrNo.trim(), password }
      const resp = await httpLogin(payload)

      // oturum bilgisini kaydet
      localStorage.setItem('sr_token', resp.token)
      localStorage.setItem('sr_role', resp.role)
      if (resp.teacherId) localStorage.setItem('sr_teacherId', String(resp.teacherId))
      if (resp.studentId) localStorage.setItem('sr_studentId', String(resp.studentId))
      if (resp.displayName) localStorage.setItem('sr_display', resp.displayName)

      // role'a göre yönlendir
      nav(resp.role === 'teacher' ? '/teacher/dashboard' : '/student/dashboard', { replace: true })
    } catch (err) {
      setError(err?.message || 'Giriş başarısız')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="card" style={{ maxWidth: 420, margin: '60px auto' }}>
      <h2>Giriş</h2>

      <div style={{ display: 'flex', gap: 8, margin: '10px 0 14px' }}>
        <button
          type="button"
          className={`btn ${role === 'teacher' ? 'primary' : ''}`}
          onClick={() => setRole('teacher')}
        >
          Öğretmen
        </button>
        <button
          type="button"
          className={`btn ${role === 'student' ? 'primary' : ''}`}
          onClick={() => setRole('student')}
        >
          Öğrenci
        </button>
      </div>

      <form onSubmit={onSubmit} className="form">
        <input
          className="input"
          placeholder={role === 'teacher' ? 'Kullanıcı adı (ör. ahoca)' : 'Öğrenci No (ör. 1001)'}
          value={usernameOrNo}
          onChange={(e) => setUsernameOrNo(e.target.value)}
          autoFocus
        />

        <input
          className="input"
          type="password"
          placeholder="Şifre"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />

        <button className="btn primary" type="submit" disabled={loading}>
          {loading ? 'Giriş yapılıyor…' : 'Giriş Yap'}
        </button>
      </form>

      {error && <div className="error" style={{ marginTop: 10 }}>{error}</div>}
    </div>
  )
}
