// src/pages/student/StudentAttendance.jsx
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { getActive, joinSession } from '../../api/attendance'
import { fetchStudentLessons } from '../../api/lessons'

export default function StudentAttendance() {
  const nav = useNavigate()
  const studentId = useMemo(
    () => Number(localStorage.getItem('sr_studentId') || 0),
    []
  )

  const [studentNo, setStudentNo] = useState('')
  const [lessons, setLessons] = useState([])      // { id, name, ... }  -> id = SectionId
  const [statusMap, setStatusMap] = useState({})  // sectionId -> { open, sessionId }
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState('')
  const [ok, setOk] = useState('')

  // Öğrencinin kayıtlı olduğu dersleri ve her biri için oturum durumunu yükle
  useEffect(() => {
    if (!studentId) {
      nav('/login', { replace: true })
      return
    }

    const load = async () => {
      setLoading(true)
      setMsg('')
      try {
        const data = await fetchStudentLessons(studentId)
        const list = Array.isArray(data) ? data : []
        setLessons(list)

        const map = {}
        // her ders/section için açık oturum var mı kontrol et
        for (const l of list) {
          try {
            const a = await getActive(l.id)
            if (a && a.sessionId) {
              map[l.id] = { open: true, sessionId: a.sessionId }
            } else {
              map[l.id] = { open: false, sessionId: null }
            }
          } catch (e) {
            map[l.id] = { open: false, sessionId: null }
          }
        }
        setStatusMap(map)
      } catch (e) {
        console.error(e)
        setMsg('Ders listeniz yüklenemedi.')
      } finally {
        setLoading(false)
      }
    }

    load()
  }, [studentId, nav])

  // Tek bir ders için oturum durumunu tazele
  const refreshStatusFor = async (sectionId) => {
    try {
      const a = await getActive(sectionId)
      setStatusMap((prev) => ({
        ...prev,
        [sectionId]:
          a && a.sessionId
            ? { open: true, sessionId: a.sessionId }
            : { open: false, sessionId: null },
      }))
      return a
    } catch (e) {
      setStatusMap((prev) => ({
        ...prev,
        [sectionId]: { open: false, sessionId: null },
      }))
      return null
    }
  }

  const onJoin = async (sectionId) => {
    setMsg('')
    setOk('')

    if (!studentNo.trim()) {
      setMsg('Lütfen öğrenci numaranızı girin.')
      return
    }

    try {
      // en güncel durumu tekrar kontrol et
      const active = await refreshStatusFor(sectionId)
      if (!active || !active.sessionId) {
        setMsg('Bu ders için şu anda açık bir oturum yok.')
        return
      }

      await joinSession(active.sessionId, studentNo.trim())
      setOk('Katılım alındı ✅')
    } catch (err) {
      console.error(err)
      setMsg(err?.message || 'Katılım başarısız')
    }
  }

  return (
    <div className="card">
      <h3>Derse Katıl</h3>

      {/* Öğrenci No alanı (istersen sonra login’den otomatik doldururuz) */}
      <div style={{ marginBottom: 12, maxWidth: 260 }}>
        <label className="small muted">Öğrenci No</label>
        <input
          className="input"
          placeholder="Öğrenci No"
          value={studentNo}
          onChange={(e) => setStudentNo(e.target.value)}
        />
      </div>

      {loading ? (
        <div className="small muted">Dersler yükleniyor…</div>
      ) : lessons.length === 0 ? (
        <div className="small muted">Kayıtlı olduğun ders bulunamadı.</div>
      ) : (
        <table className="table" aria-label="Ders katılım listesi">
          <thead>
            <tr>
              <th>Ders</th>
              <th>Oturum Durumu</th>
              <th>Aksiyon</th>
            </tr>
          </thead>
          <tbody>
            {lessons.map((l) => {
              const s = statusMap[l.id] || { open: false, sessionId: null }
              return (
                <tr key={l.id}>
                  <td>{l.name}</td>
                  <td>
                    {s.open ? (
                      <span className="badge ok">Açık</span>
                    ) : (
                      <span className="badge danger">Kapalı</span>
                    )}
                  </td>
                  <td>
                    <button
                      className="btn primary"
                      disabled={!s.open || !studentNo}
                      onClick={() => onJoin(l.id)}
                    >
                      Derse Katıl
                    </button>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      )}

      {ok && (
        <div className="small" style={{ color: 'var(--green)', marginTop: 8 }}>
          {ok}
        </div>
      )}
      {msg && (
        <div className="error" style={{ marginTop: 8 }}>
          {msg}
        </div>
      )}
    </div>
  )
}
