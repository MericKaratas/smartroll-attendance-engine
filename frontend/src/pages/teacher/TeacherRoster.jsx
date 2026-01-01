// src/pages/teacher/TeacherRoster.jsx
import React, { useEffect, useState, useMemo, useRef } from 'react'
import { fetchRoster, addToRoster, removeFromRoster, importRoster } from '../../api/roster'
import { fetchTeacherLessons, fetchSections } from '../../api/lessons'

export default function TeacherRoster(){
  // 🔹 Login olan öğretmen id'si (Auth login'de localStorage'a yazıyoruz)
  const teacherId = useMemo(
    () => Number(localStorage.getItem('sr_teacherId') || 0),
    []
  )

  // dropdown verileri
  const [lessons, setLessons]   = useState([])
  const [sections, setSections] = useState([])

  // seçimler
  const [lessonId, setLessonId]   = useState(0)
  const [sectionId, setSectionId] = useState(0)

  // tablo/veri
  const [rows, setRows]       = useState([])
  const [loading, setLoading] = useState(false)
  const [error, setError]     = useState('')

  // arama ve ekleme
  const [q, setQ] = useState('')
  const [newStudentNo, setNewStudentNo] = useState('')

  // CSV import durumu
  const [importing, setImporting]   = useState(false)
  const [importMsg, setImportMsg]   = useState('')
  const fileInputRef = useRef(null)

  // 1) sayfa açılınca öğretmenin derslerini çek
  useEffect(() => {
    if (!teacherId) {
      setError('Öğretmen bilgisi bulunamadı (teacherId yok).')
      return
    }
    ;(async () => {
      try {
        setError('')
        const ls = await fetchTeacherLessons(teacherId)
        setLessons(ls)
        if (ls.length) setLessonId(ls[0].id)
        else {
          setLessonId(0)
          setSections([])
          setSectionId(0)
        }
      } catch (e) {
        console.error(e)
        setError('Ders listesi alınamadı.')
      }
    })()
  }, [teacherId])

  // 2) ders değişince o derse ait şubeleri çek
  useEffect(() => {
    if (!lessonId){
      setSections([])
      setSectionId(0)
      return
    }
    ;(async () => {
      try {
        setError('')
        const ss = await fetchSections(lessonId)
        setSections(ss)
        setSectionId(ss.length ? ss[0].id : 0)
      } catch (e) {
        console.error(e)
        setError('Şube listesi alınamadı.')
      }
    })()
  }, [lessonId])

  // 3) şube / arama değişince roster’ı yükle
  const load = async () => {
    if (!sectionId){
      setRows([])
      return
    }
    setLoading(true); setError('')
    try{
      const data = await fetchRoster({ sectionId, q })
      setRows(Array.isArray(data) ? data : [])
    }catch(e){
      console.error(e)
      setError('Liste alınamadı.')
    }finally{
      setLoading(false)
    }
  }
  useEffect(()=>{ load() }, [sectionId, q])

  // tek tek ekle
  const onAdd = async (e) => {
    e.preventDefault()
    if (!newStudentNo.trim() || !sectionId) return
    try{
      await addToRoster(sectionId, newStudentNo.trim())
      setNewStudentNo('')
      await load()
    }catch(e){
      alert('Ekleme başarısız (öğrenci bulunamadı ya da zaten kayıtlı).')
      console.error(e)
    }
  }

  // sil
  const onDelete = async (studentId) => {
    try{
      await removeFromRoster(sectionId, studentId)
      await load()
    }catch(e){
      alert('Silme başarısız')
      console.error(e)
    }
  }

  // 🔹 CSV import: seçilen dosyayı ilgili şubeye yükle
  const onFileChange = async (e) => {
    const file = e.target.files && e.target.files[0]
    if (!file || !sectionId) {
      if (e.target) e.target.value = ''
      return
    }
    setImportMsg('')
    setImporting(true)
    try {
      const res = await importRoster(sectionId, file)
      setImportMsg(
        `Eklendi: ${res.added}, Bulunamadı: ${res.skippedNotFound}, Zaten kayıtlı: ${res.skippedDuplicate}`
      )
      await load()
    } catch (err) {
      console.error(err)
      setImportMsg(err && err.message ? err.message : 'CSV import başarısız.')
    } finally {
      setImporting(false)
      if (e.target) e.target.value = '' // aynı dosyayı tekrar seçebilesin diye
    }
  }

  return (
    <div className="card">
      <h3>Roster</h3>

      {/* Üst filtreler */}
      <div style={{display:'flex', gap:8, flexWrap:'wrap', marginBottom:12}}>
        <input
          className="input"
          placeholder="Ara"
          value={q}
          onChange={e=>setQ(e.target.value)}
          style={{minWidth:220}}
        />

        <select
          className="input"
          value={lessonId}
          onChange={e=>setLessonId(Number(e.target.value))}
        >
          {lessons.map(l => (
            <option key={l.id} value={l.id}>
              {l.lessonCode} — {l.lessonName}
            </option>
          ))}
          {!lessons.length && <option value={0}>Ders yok</option>}
        </select>

        <select
          className="input"
          value={sectionId}
          onChange={e=>setSectionId(Number(e.target.value))}
        >
          {sections.map(s => (
            <option key={s.id} value={s.id}>
              Section {s.sectionCode}{s.location ? ` (${s.location})` : ''}
            </option>
          ))}
          {!sections.length && <option value={0}>Şube yok</option>}
        </select>
      </div>

      {/* Tek tek ekle */}
      <form onSubmit={onAdd} style={{display:'flex', gap:8, marginBottom:12}}>
        <input
          className="input"
          placeholder="Öğrenci No"
          value={newStudentNo}
          onChange={e=>setNewStudentNo(e.target.value)}
        />
        <button className="btn primary" type="submit" disabled={!sectionId}>
          Ekle
        </button>
      </form>

      {/* CSV import alanı – daha şık kart */}
      <div
        style={{
          marginBottom: 16,
          padding: 12,
          border: '1px dashed var(--border)',
          borderRadius: 12,
          background: '#fff',
          display: 'flex',
          flexWrap: 'wrap',
          alignItems: 'center',
          gap: 12,
        }}
      >
        <div style={{flex: '1 1 220px', minWidth: 220}}>
          <div style={{fontWeight: 600, marginBottom: 4}}>
            📂 CSV ile toplu ekle
          </div>
          <div className="small muted">
            İlk sütunda <b>öğrenci numarası</b> olacak şekilde .csv dosyanı seç.
          </div>
          {importing && (
            <div className="small muted" style={{marginTop:4}}>
              Yükleniyor…
            </div>
          )}
          {importMsg && !importing && (
            <div className="small muted" style={{marginTop:4}}>
              {importMsg}
            </div>
          )}
        </div>

        <div>
          <button
            type="button"
            className="btn secondary"
            onClick={() => fileInputRef.current && fileInputRef.current.click()}
            disabled={!sectionId || importing}
          >
            CSV Dosyası Seç
          </button>
          <input
            ref={fileInputRef}
            type="file"
            accept=".csv,text/csv"
            onChange={onFileChange}
            disabled={!sectionId || importing}
            style={{display:'none'}}
          />
        </div>
      </div>

      {error && <div className="error" style={{marginBottom:8}}>{error}</div>}

      {loading ? (
        <div>Yükleniyor…</div>
      ) : !rows.length ? (
        <div className="muted">Kayıt yok.</div>
      ) : (
        <table className="table">
          <thead>
            <tr>
              <th>Ad Soyad</th>
              <th>Öğrenci No</th>
              <th>E-posta</th>
              <th>Ders</th>
              <th>Şube</th>
              <th>Sil</th>
            </tr>
          </thead>
          <tbody>
            {rows.map(r=>(
              <tr key={r.studentId}>
                <td>{r.fullName}</td>
                <td>{r.studentNo}</td>
                <td>{r.email || '-'}</td>
                <td>{r.lessonCode}</td>
                <td>{r.sectionCode}</td>
                <td>
                  <button
                    className="btn secondary"
                    type="button"
                    onClick={()=>onDelete(r.studentId)}
                  >
                    Sil
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  )
}
