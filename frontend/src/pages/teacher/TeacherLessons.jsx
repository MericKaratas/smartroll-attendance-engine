// src/pages/teacher/TeacherLessons.jsx
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { fetchTeacherLessonsWithRoster } from '../../api/lessons'

export default function TeacherLessons() {
  const nav = useNavigate()

  // Login olurken localStorage'a yazdığın teacher id
  const teacherId = useMemo(
    () => Number(localStorage.getItem('sr_teacherId') || 0),
    []
  )

  const [lessons, setLessons] = useState([])
  const [expandedId, setExpandedId] = useState(null)
  const [q, setQ] = useState('')
  const [onlyAbsent, setOnlyAbsent] = useState(false) // detayda sadece yokları göster
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    if (!teacherId) {
      nav('/login', { replace: true })
      return
    }

    ;(async () => {
      try {
        setLoading(true)
        setError('')
        const data = await fetchTeacherLessonsWithRoster(teacherId)
        setLessons(Array.isArray(data) ? data : [])
      } catch (e) {
        setError(e?.message || 'Dersler yüklenemedi')
      } finally {
        setLoading(false)
      }
    })()
  }, [teacherId, nav])

  const filtered = useMemo(() => {
    if (!q.trim()) return lessons
    return lessons.filter((l) =>
      (l.name || '').toLowerCase().includes(q.toLowerCase())
    )
  }, [q, lessons])

  const pct = (num, den) => (den ? Math.round((num / den) * 100) : 0)
  const toggle = (id) => setExpandedId((prev) => (prev === id ? null : id))

  if (loading) return <div className="card">Yükleniyor…</div>
  if (error)
    return (
      <div className="card">
        <div className="error">{error}</div>
      </div>
    )

  return (
    <div className="card">
      <h3 style={{ marginTop: 0 }}>Lessons (Öğretmen)</h3>

      {/* Arama & filtre */}
      <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap', marginBottom: 12 }}>
        <input
          className="input"
          placeholder="Derste ara (örn: Algorithms)"
          value={q}
          onChange={(e) => setQ(e.target.value)}
          aria-label="Ders Arama"
          style={{ minWidth: 260 }}
        />
        <label
          className="small muted"
          style={{ display: 'inline-flex', alignItems: 'center', gap: 8 }}
        >
          <input
            type="checkbox"
            checked={onlyAbsent}
            onChange={(e) => setOnlyAbsent(e.target.checked)}
          />
          Detayda sadece yokları göster
        </label>
      </div>

      {/* Ders listesi */}
      <table className="table" aria-label="Ders listesi">
        <thead>
          <tr>
            <th>Ders</th>
            <th>Toplam Oturum</th>
            <th>Katılan</th>
            <th>Kaçırılan</th>
            <th>Katılım %</th>
            <th>Detay</th>
          </tr>
        </thead>
        <tbody>
          {filtered.map((lesson) => {
            const attendancePct = pct(lesson.attended, lesson.totalSessions)
            return (
              <React.Fragment key={lesson.id}>
                <tr>
                  <td>
                    <button
                      className="linklike"
                      onClick={() => toggle(lesson.id)}
                      aria-expanded={expandedId === lesson.id}
                      aria-controls={`details-${lesson.id}`}
                    >
                      {lesson.name}
                    </button>
                  </td>
                  <td>{lesson.totalSessions}</td>
                  <td>
                    <span className="badge ok">{lesson.attended}</span>
                  </td>
                  <td>
                    <span className="badge danger">{lesson.missed}</span>
                  </td>
                  <td style={{ minWidth: 180 }}>
                    <div className="small muted">{attendancePct}%</div>
                    <div
                      style={{
                        height: 10,
                        background: '#fff',
                        border: '1px solid var(--border)',
                        borderRadius: 999,
                        overflow: 'hidden',
                      }}
                    >
                      <div
                        style={{
                          width: `${attendancePct}%`,
                          background: 'var(--red)',
                          height: '100%',
                        }}
                      ></div>
                    </div>
                  </td>
                  <td>
                    <button
                      className="btn secondary"
                      onClick={() => toggle(lesson.id)}
                    >
                      {expandedId === lesson.id ? 'Kapat' : 'Aç'}
                    </button>
                  </td>
                </tr>

                {/* Detay: öğrenci listesi */}
                {expandedId === lesson.id && (
                  <tr id={`details-${lesson.id}`}>
                    <td colSpan={6}>
                      <RosterTable
                        roster={lesson.roster}
                        onlyAbsent={onlyAbsent}
                        totalSessions={lesson.totalSessions}
                      />
                    </td>
                  </tr>
                )}
              </React.Fragment>
            )
          })}
        </tbody>
      </table>
    </div>
  )
}

function RosterTable({ roster, onlyAbsent, totalSessions }) {
  const rows = useMemo(() => {
    const base = roster || []
    return onlyAbsent ? base.filter((s) => s.status === 'Absent') : base
  }, [roster, onlyAbsent])

  if (!rows.length) {
    return (
      <div className="muted small" style={{ marginTop: 6 }}>
        {onlyAbsent ? 'Bu derste yok bulunmuyor.' : 'Öğrenci listesi boş.'}
      </div>
    )
  }

  // kısa özet sayacı
  const counts = rows.reduce((acc, s) => {
    acc[s.status] = (acc[s.status] || 0) + 1
    return acc
  }, {})

  return (
    <div style={{ marginTop: 6 }}>
      <div
        style={{
          display: 'flex',
          gap: 8,
          alignItems: 'center',
          marginBottom: 6,
        }}
      >
        <strong>Öğrenci Listesi</strong>
        <span className="badge ok">Present: {counts.Present || 0}</span>
        <span className="badge warn">Late: {counts.Late || 0}</span>
        <span className="badge danger">Absent: {counts.Absent || 0}</span>
      </div>
      <table className="table" aria-label="Öğrenci listesi">
        <thead>
          <tr>
            <th>Öğrenci No</th>
            <th>Ad Soyad</th>
            <th>Durum</th>
            <th>Özet</th>
          </tr>
        </thead>
        <tbody>
          {rows.map((s) => {
            const summary = `${s.attended ?? 0}/${totalSessions} oturuma katıldı`
            return (
              <tr key={s.id} title={summary}>
                <td>{s.id}</td>
                <td>{s.name}</td>
                <td>
                  {s.status === 'Present' ? (
                    <span className="badge ok">Present</span>
                  ) : s.status === 'Late' ? (
                    <span className="badge warn">Late</span>
                  ) : (
                    <span className="badge danger">Absent</span>
                  )}
                </td>
                <td className="small muted">{summary}</td>
              </tr>
            )
          })}
        </tbody>
      </table>
    </div>
  )
}
