import React, { useEffect, useState, useCallback } from 'react'
import ChartCard from '../../components/charts/ChartCard'
import DonutStatus from '../../components/charts/DonutStatus'
import BarAttendanceByLesson from '../../components/charts/BarAttendanceByLesson'
import StackedWeeklyStatus from '../../components/charts/StackedWeeklyStatus'
import BarTopAbsentees from '../../components/charts/BarTopAbsentees'

import {
  fetchWeekStatusDonut,
  fetchLessonAttendance,
  fetchLessonStatusStacked,
  fetchTopAbsentees
} from '../../api/reports'

// TODO: giriş yapan hocadan al
const TEACHER_ID = 1

export default function TeacherDashboardDB() {
  const [donut, setDonut] = useState(null)
  const [byLessonPct, setByLessonPct] = useState([])
  const [stacked, setStacked] = useState([])
  const [topN, setTopN] = useState([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    setLoading(true); setError('')
    try {
      // 1) Donut raw: { total, present, late, absent }
      const w = await fetchWeekStatusDonut(TEACHER_ID)
      setDonut([
        { name: 'Present', value: w.present ?? 0 },
        { name: 'Late',    value: w.late ?? 0 },
        { name: 'Absent',  value: w.absent ?? 0 },
      ])

      // 2) By-lesson raw: [{ lessonCode, attendanceRate (0..1), present, late, absent }]
      const byL = await fetchLessonAttendance(TEACHER_ID)
      setByLessonPct(byL.map(x => ({
        lesson: x.lessonCode,
        pct: Math.round((x.attendanceRate ?? 0) * 100)
      })))

      // 3) Stacked raw: aynı liste kullanılabilir
      setStacked(byL.map(x => ({
        lesson:  x.lessonCode,
        Present: x.present ?? 0,
        Late:    x.late ?? 0,
        Absent:  x.absent ?? 0
      })))

      // 4) Top absentees raw: [{ studentFullName, missedCount }]
      const top = await fetchTopAbsentees(TEACHER_ID, 30, 5)
      setTopN(top.map(r => ({ student: r.studentFullName, missed: r.missedCount })))
    } catch (e) {
      setError(e?.message || 'Veriler yüklenemedi')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => { load() }, [load])

  return (
    <div className="grid">
      <ChartCard title="Bu Hafta Durum (Tüm Dersler)">
        {loading && !donut ? <div>Yükleniyor…</div> :
         error ? <div className="error">{error}</div> :
         <DonutStatus data={donut ?? []} />}
      </ChartCard>

      <ChartCard title="Derse Göre Katılım %">
        {loading && !byLessonPct.length ? <div>Yükleniyor…</div> :
         error ? <div className="error">{error}</div> :
         <BarAttendanceByLesson data={byLessonPct} threshold={80} />}
      </ChartCard>

      <ChartCard title="Derse Göre Present / Late / Absent">
        {loading && !stacked.length ? <div>Yükleniyor…</div> :
         error ? <div className="error">{error}</div> :
         <StackedWeeklyStatus data={stacked} xKey="lesson" />}
      </ChartCard>

      <ChartCard title="En Çok Kaçıran Öğrenciler (Top-N)">
        {loading && !topN.length ? <div>Yükleniyor…</div> :
         error ? <div className="error">{error}</div> :
         <BarTopAbsentees data={topN} onBarClick={(row)=>console.log('clicked', row)} />}
      </ChartCard>
    </div>
  )
}
