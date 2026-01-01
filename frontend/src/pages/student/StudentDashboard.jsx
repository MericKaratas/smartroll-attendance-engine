// src/pages/student/StudentDashboard.jsx
import React, { useEffect, useMemo, useState, useCallback } from 'react'
import { useNavigate } from 'react-router-dom'

// Grafik bileşenleri
import ChartCard from '../../components/charts/ChartCard'
import DonutStatus from '../../components/charts/DonutStatus'
import BarAttendanceByLesson from '../../components/charts/BarAttendanceByLesson'
import StackedWeeklyStatus from '../../components/charts/StackedWeeklyStatus'

// Rapor API'leri (reports.ts içinde olmalı)
import {
  getStudentSummary,       // GET /api/reports/student/summary?studentId=..&days=..
  getStudentByLessonPct,   // GET /api/reports/student/by-lesson?studentId=..&days=..
  getStudentWeekly         // GET /api/reports/student/weekly?studentId=..&weeks=..
} from '../../api/reports'

export default function StudentDashboard(){
  const nav = useNavigate()

  // Giriş yapan öğrencinin id’si
  const studentId = useMemo(
    () => Number(localStorage.getItem('sr_studentId') || 0),
    []
  )

  // Kimlik yoksa Login’e yönlendir
  useEffect(() => {
    if (!studentId) nav('/login', { replace: true })
  }, [studentId, nav])

  // State
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const [statusData, setStatusData] = useState([
    { name:'Present', value: 0 },
    { name:'Late',    value: 0 },
    { name:'Absent',  value: 0 },
  ])
  const [byLesson, setByLesson] = useState([]) // [{ lesson, pct }]
  const [weekly, setWeekly]     = useState([]) // [{ week, Present, Late, Absent }]

  // Veri yükleme
  const load = useCallback(async () => {
    if (!studentId) return
    setLoading(true); setError('')
    try {
      
      const s = await getStudentSummary(studentId, 365)
      const l = await getStudentByLessonPct(studentId, 365)
      const w = await getStudentWeekly(studentId, 6)

      setStatusData([
        { name:'Present', value: s?.present ?? 0 },
        { name:'Late',    value: s?.late ?? 0 },
        { name:'Absent',  value: s?.absent ?? 0 },
      ])

      setByLesson(
        (l ?? []).map(x => ({
          lesson: x.lessonCode,
          pct: Math.round(((x.pct ?? 0) * 100))
        }))
      )

      setWeekly(w ?? [])
    } catch (e) {
      setError(e?.message || 'Veriler yüklenemedi')
    } finally {
      setLoading(false)
    }
  }, [studentId])

  useEffect(() => { load() }, [load])

  // KPI’lar
  const total    = statusData.reduce((a,b)=>a+b.value,0)
  const attended = statusData.find(d=>d.name==='Present')?.value || 0
  const missed   = statusData.find(d=>d.name==='Absent')?.value || 0
  const pct      = total ? Math.round(attended/total*100) : 0

  return (
    <div className="grid">
      {/* Öğrenci seçimi kartı kaldırıldı */}

      <div className="card">
        <h3>Devamsızlık Durumu</h3>
        {loading && total === 0 && !error ? (
          <div className="small muted">Yükleniyor…</div>
        ) : (
          <>
            <div className="small muted">
              {pct >= 80 ? 'Hedef üstünde seyrediyor.' : 'Hedefin altında, dikkat!'}
            </div>
            <div style={{height:10, background:'#fff', border:'1px solid var(--border)', borderRadius:999, overflow:'hidden', marginTop:8}}>
              <div style={{width:`${pct}%`, background:'var(--red)', height:'100%'}} />
            </div>
            <div className="small muted" style={{marginTop:6}}>{pct}% attendance</div>
          </>
        )}
      </div>

      <div className="card">
        <h3>Kısa Bilgi</h3>
        {loading && total === 0 && !error ? (
          <div className="small muted">Yükleniyor…</div>
        ) : (
          <ul className="small">
            <li>Toplam oturum: {total}</li>
            <li>Katıldığı: {attended}</li>
            <li>Kaçırdığı: {missed}</li>
          </ul>
        )}
      </div>

      <ChartCard title="Genel Durum (Dönem)">
        {error ? <div className="error">{error}</div>
          : <DonutStatus data={statusData} />}
      </ChartCard>

      <div className="card" style={{display:'grid', gridTemplateColumns:'repeat(3,minmax(120px,1fr))', gap:12}}>
        <KPI label="Toplam Oturum" value={total} />
        <KPI label="Katılım %" value={`${pct}%`} />
        <KPI label="Toplam Kaçırılan" value={missed} danger />
      </div>

      <ChartCard title="Derse Göre Katılım %">
        {error ? <div className="error">{error}</div>
          : <BarAttendanceByLesson data={byLesson} threshold={80} />}
      </ChartCard>

      <ChartCard title="Haftalık Durum (Present/Late/Absent)">
        {error ? <div className="error">{error}</div>
          : <StackedWeeklyStatus data={weekly} />}
      </ChartCard>
    </div>
  )
}

function KPI({ label, value, danger }){
  return (
    <div style={{
      padding:'14px 16px',
      border:'1px solid var(--border)',
      borderRadius:14,
      background:'#fff',
      display:'flex', flexDirection:'column', gap:4
    }}>
      <div className="small muted">{label}</div>
      <div style={{fontSize:28, fontWeight:800, color: danger ? 'var(--red)' : 'inherit'}}>{value}</div>
    </div>
  )
}
