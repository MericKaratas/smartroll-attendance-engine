// src/pages/student/StudentSchedule.jsx
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'

// Ortak zaman çizelgesi bileşeni (bir önceki mesajda verdiğim)
import TimetableGrid from '../../components/TimetableGrid'

// Senin kullandığın API adıyla bıraktım
import { fetchStudentSchedule } from '../../api/schedule'

export default function StudentSchedule() {
  const nav = useNavigate()
  const studentId = useMemo(() => Number(localStorage.getItem('sr_studentId') || 0), [])
  const [items, setItems] = useState([])
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  useEffect(() => {
    if (!studentId) { nav('/login', { replace: true }); return }
    (async () => {
      try {
        setLoading(true); setError('')
        const rows = await fetchStudentSchedule(studentId)
        // API zaten { day, start, end, lessonCode, section, location } döndürüyor
        setItems(Array.isArray(rows) ? rows : [])
      } catch (e) {
        setError(e?.message || 'Program yüklenemedi')
      } finally {
        setLoading(false)
      }
    })()
  }, [studentId, nav])

  if (loading) return <div className="card">Yükleniyor…</div>
  if (error)   return <div className="card"><div className="error">{error}</div></div>

  return (
    <div className="card">
      <TimetableGrid items={items} title="Haftalık Ders Programım" />
    </div>
  )
}
