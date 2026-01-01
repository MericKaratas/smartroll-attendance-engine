import React from 'react'
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, ReferenceLine } from 'recharts'

/**
 * props:
 *  data = [{ lesson:'Algorithms', pct: 86 }, ...]
 *  threshold = 80 (opsiyonel)
 */
export default function BarAttendanceByLesson({ data, threshold=80 }) {
  return (
    <ResponsiveContainer width="100%" height={300}>
      <BarChart data={data} margin={{ top: 8, right: 12, left: 0, bottom: 24 }}>
        <CartesianGrid strokeDasharray="3 3" />
        <XAxis dataKey="lesson" angle={-15} textAnchor="end" interval={0} height={50} />
        <YAxis unit="%" domain={[0,100]} />
        <Tooltip />
        <ReferenceLine y={threshold} stroke="var(--red)" strokeDasharray="6 4" />
        <Bar dataKey="pct" name="% Attendance" radius={[8,8,0,0]} fill="var(--red)"/>
      </BarChart>
    </ResponsiveContainer>
  )
}
