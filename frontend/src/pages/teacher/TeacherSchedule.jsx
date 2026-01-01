// src/pages/teacher/TeacherSchedule.jsx
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'

// StudentSchedule ile aynı component ismi ve path
import TimetableGrid from '../../components/TimetableGrid'

// Öğretmen programı için API
import { fetchTeacherSchedule } from '../../api/schedule'

export default function TeacherSchedule() {
  const nav = useNavigate()

  const teacherId = useMemo(
    () => Number(localStorage.getItem('sr_teacherId') || 0),
    []
  )

  const [items, setItems] = useState([])
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  useEffect(() => {
    if (!teacherId) {
      nav('/login', { replace: true })
      return
    }

    ;(async () => {
      try {
        setLoading(true)
        setError('')
        const rows = await fetchTeacherSchedule(teacherId)
        // API’den gelen diziyi direkt TimetableGrid’e geçiyoruz
        setItems(Array.isArray(rows) ? rows : [])
      } catch (e) {
        setError(e?.message || 'Program yüklenemedi')
      } finally {
        setLoading(false)
      }
    })()
  }, [teacherId, nav])

  if (loading) return <div className="card">Yükleniyor…</div>
  if (error)   return <div className="card"><div className="error">{error}</div></div>

  return (
    <div className="card">
      <TimetableGrid
        items={items}
        title="Haftalık Ders Programım (Öğretmen)"
      />
    </div>
  )
}
