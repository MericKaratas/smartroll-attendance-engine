// src/pages/teacher/TeacherStartSession.jsx
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import {
  startSession,
  getActive,
  closeSession,
  getSummary,
  getRoster,
  markAttendance,
} from '../../api/attendance'
import { fetchTeacherLessonsWithRoster } from '../../api/lessons'

export default function TeacherStartSession() {
  const nav = useNavigate()
  const teacherId = useMemo(
    () => Number(localStorage.getItem('sr_teacherId') || 0),
    []
  )

  const [sections, setSections] = useState([])      // { id, name, ... } -> her biri 1 şube
  const [sectionId, setSectionId] = useState('')    // string tutuyoruz, Number() ile çeviririz
  const [active, setActive] = useState(null)
  const [summary, setSummary] = useState(null)
  const [roster, setRoster] = useState([])
  const [onlyAbsent, setOnlyAbsent] = useState(false)
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState('')

  // 1) Öğretmenin sahip olduğu ders+şubeleri çek
  useEffect(() => {
    if (!teacherId) {
      nav('/login', { replace: true })
      return
    }

    ;(async () => {
      try {
        setMsg('')
        const data = await fetchTeacherLessonsWithRoster(teacherId)
        const list = Array.isArray(data) ? data : []
        setSections(list)
        if (list.length && !sectionId) {
          setSectionId(String(list[0].id))
        }
      } catch (e) {
        console.error(e)
        setMsg('Ders/şube listesi yüklenemedi.')
      }
    })()
  }, [teacherId, nav, sectionId])

  const refresh = async () => {
    if (!sectionId) return
    const currentSectionId = Number(sectionId)

    setMsg('')
    try {
      const a = await getActive(currentSectionId) // aktif oturumu çek
      const activeSession = a || null
      setActive(activeSession)

      if (activeSession && activeSession.sessionId) {
        const [s, r] = await Promise.all([
          getSummary(activeSession.sessionId),
          getRoster(activeSession.sessionId),
        ])
        setSummary(s || null)
        setRoster(Array.isArray(r) ? r : [])
      } else {
        setSummary(null)
        setRoster([])
      }
    } catch (e) {
      console.error(e)
      setMsg('Durum okunamadı')
      setActive(null)
      setSummary(null)
      setRoster([])
    }
  }

  // 2) Seçilen şube değiştikçe aktif oturumu & listeyi yenile
  useEffect(() => {
    if (sectionId) {
      refresh()
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [sectionId])

  const onStart = async () => {
    if (!sectionId) return
    setLoading(true)
    setMsg('')
    try {
      await startSession(Number(sectionId)) // oturumu başlat
      await refresh()
    } catch (e) {
      console.error(e)
      setMsg(e?.message || 'Oturum başlatılamadı')
    } finally {
      setLoading(false)
    }
  }

  const onClose = async () => {
    if (!active || !active.sessionId) return
    setLoading(true)
    setMsg('')
    try {
      await closeSession(active.sessionId) // oturumu kapat
      await refresh()
    } catch (e) {
      console.error(e)
      setMsg('Oturum kapatılamadı')
    } finally {
      setLoading(false)
    }
  }

  const onChangeStatus = async (studentNo, status) => {
    if (!active || !active.sessionId) return
    setLoading(true)
    setMsg('')
    try {
      await markAttendance(active.sessionId, studentNo, status)
      const [s, r] = await Promise.all([
        getSummary(active.sessionId),
        getRoster(active.sessionId),
      ])
      setSummary(s || null)
      setRoster(Array.isArray(r) ? r : [])
    } catch (e) {
      console.error(e)
      setMsg('Öğrenci durumu güncellenemedi')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="card">
      <h3>Yoklama Oturumu</h3>

      {/* Ders + Şube seçimi */}
      <div style={{ display: 'flex', gap: 8, marginBottom: 12, flexWrap: 'wrap' }}>
        <select
          className="input"
          value={sectionId}
          onChange={(e) => setSectionId(e.target.value)}
        >
          {sections.length === 0 && <option value="">Ders/şube bulunamadı</option>}
          {sections.map((sec) => (
            <option key={sec.id} value={String(sec.id)}>
              {sec.name}
            </option>
          ))}
        </select>
        <button className="btn secondary" onClick={refresh} disabled={!sectionId || loading}>
          Yenile
        </button>
        <label
          className="small muted"
          style={{ display: 'inline-flex', alignItems: 'center', gap: 6 }}
        >
          <input
            type="checkbox"
            checked={onlyAbsent}
            onChange={(e) => setOnlyAbsent(e.target.checked)}
          />
          Listede sadece yokları göster
        </label>
      </div>

      {/* Aktif oturum bilgisi */}
      {active ? (
        <div className="pill" style={{ marginBottom: 12 }}>
          Aktif Oturum • ID: {active.sessionId} • Başlangıç:{' '}
          {new Date(active.startTime).toLocaleTimeString()}
        </div>
      ) : (
        <div className="small muted" style={{ marginBottom: 12 }}>
          Seçili şube için aktif oturum yok.
        </div>
      )}

      {/* Başlat / Kapat */}
      <div style={{ display: 'flex', gap: 8, marginBottom: 12 }}>
        <button
          className="btn primary"
          onClick={onStart}
          disabled={!sectionId || !!active || loading}
        >
          Oturum Başlat
        </button>
        <button
          className="btn secondary"
          onClick={onClose}
          disabled={!active || loading}
        >
          Kapat
        </button>
      </div>

      {/* Özet kartları */}
      {summary && (
        <div className="grid" style={{ marginTop: 12 }}>
          <div className="card">
            <b>Toplam:</b> {summary.total}
          </div>
          <div className="card">
            <b>Present:</b> {summary.present}
          </div>
          <div className="card">
            <b>Late:</b> {summary.late}
          </div>
          <div className="card">
            <b>Absent:</b> {summary.absent}
          </div>
        </div>
      )}

      {/* Öğrenci listesi */}
      <div style={{ marginTop: 16 }}>
        <h4>Öğrenci Listesi</h4>
        {!active || !active.sessionId ? (
          <div className="small muted">
            Öğrenci durumlarını görmek için önce bu şube için oturum başlatın.
          </div>
        ) : roster.length === 0 ? (
          <div className="small muted">Bu oturum için henüz kayıt yok.</div>
        ) : (
          <RosterTable
            roster={roster}
            onlyAbsent={onlyAbsent}
            onChangeStatus={onChangeStatus}
          />
        )}
      </div>

      {msg && (
        <div className="error" style={{ marginTop: 10 }}>
          {msg}
        </div>
      )}
    </div>
  )
}

function RosterTable({ roster, onlyAbsent, onChangeStatus }) {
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

  const counts = rows.reduce((acc, s) => {
    acc[s.status] = (acc[s.status] || 0) + 1
    return acc
  }, {})

  const renderBadge = (status) => {
    if (status === 'Present') return <span className="badge ok">Present</span>
    if (status === 'Late') return <span className="badge warn">Late</span>
    return <span className="badge danger">Absent</span>
  }

  return (
    <div style={{ marginTop: 6 }}>
      <div
        style={{
          display: 'flex',
          gap: 8,
          alignItems: 'center',
          marginBottom: 6,
          flexWrap: 'wrap',
        }}
      >
        <strong>Bu Oturumun Listesi</strong>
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
            <th>Güncelle</th>
          </tr>
        </thead>
        <tbody>
          {rows.map((s) => (
            <tr key={s.id}>
              <td>{s.id}</td>
              <td>{s.name}</td>
              <td>{renderBadge(s.status)}</td>
              <td>
                <select
                  className="input small"
                  value={s.status}
                  onChange={(e) =>
                    onChangeStatus(s.id, e.target.value)
                  }
                >
                  <option value="Present">Present</option>
                  <option value="Late">Late</option>
                  <option value="Absent">Absent</option>
                </select>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
