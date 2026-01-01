// src/pages/student/StudentLessons.jsx
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { fetchStudentLessons } from '../../api/lessons'

export default function StudentLessons() {
  const nav = useNavigate()
  const studentId = useMemo(
    () => Number(localStorage.getItem('sr_studentId') || 0),
    []
  )

  const [lessons, setLessons] = useState([])
  const [expandedId, setExpandedId] = useState(null)
  const [q, setQ] = useState('')
  const [onlyMissed, setOnlyMissed] = useState(false)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    if (!studentId) {
      nav('/login', { replace: true })
      return
    }

    ;(async () => {
      try {
        setLoading(true)
        setError('')
        const data = await fetchStudentLessons(studentId)
        setLessons(Array.isArray(data) ? data : [])
      } catch (e) {
        setError(e?.message || 'Dersler yüklenemedi')
      } finally {
        setLoading(false)
      }
    })()
  }, [studentId, nav])

  const filtered = useMemo(() => {
    if (!q.trim()) return lessons
    return lessons.filter((l) =>
      l.name.toLowerCase().includes(q.toLowerCase())
    )
  }, [q, lessons])

  const toggle = (id) => {
    setExpandedId((prev) => (prev === id ? null : id))
  }

  const pct = (num, den) => {
    if (!den) return 0
    return Math.round((num / den) * 100)
  }

  if (loading) return <div className="card">Yükleniyor…</div>
  if (error)
    return (
      <div className="card">
        <div className="error">{error}</div>
      </div>
    )

  return (
    <div className="card">
      <h3 style={{ marginTop: 0 }}>Lessons</h3>

      {/* Filtre/Arama */}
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
            checked={onlyMissed}
            onChange={(e) => setOnlyMissed(e.target.checked)}
          />
          Detayda sadece kaçırdıklarımı göster
        </label>
      </div>

      {/* Ders listesi */}
      <table className="table" aria-label="Ders listesi">
        <thead>
          <tr>
            <th>Ders</th>
            <th>Toplam Oturum</th>
            <th>Gittiğim</th>
            <th>Kaçırdığım</th>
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

                {expandedId === lesson.id && (
                  <tr id={`details-${lesson.id}`}>
                    <td colSpan={6}>
                      <LessonDetails
                        weeks={lesson.weeks}
                        onlyMissed={onlyMissed}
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

function LessonDetails({ weeks, onlyMissed }) {
  const rows = useMemo(() => {
    const base = weeks || []
    return onlyMissed ? base.filter((w) => w.status === 'Absent') : base
  }, [weeks, onlyMissed])

  if (!rows.length) {
    return (
      <div className="muted small">
        {onlyMissed
          ? 'Bu derste kaçırdığın oturum yok.'
          : 'Haftalık kayıt bulunamadı.'}
      </div>
    )
  }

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
        <strong>Haftalık Detay</strong>
        {onlyMissed && <span className="badge danger">Sadece kaçırılanlar</span>}
      </div>
      <table className="table" aria-label="Haftalık detay">
        <thead>
          <tr>
            <th>Hafta</th>
            <th>Durum</th>
          </tr>
        </thead>
        <tbody>
          {rows.map((w, i) => (
            <tr key={i}>
              <td>Hafta {w.week}</td>
              <td>
                {w.status === 'Present' ? (
                  <span className="badge ok">Present</span>
                ) : w.status === 'Late' ? (
                  <span className="badge warn">Late</span>
                ) : (
                  <span className="badge danger">Absent</span>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
