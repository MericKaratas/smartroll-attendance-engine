import React from 'react'
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from 'recharts'

/**
 * props:
 *  data = [{ student:'Ada Lovelace', missed: 5 }, ...]  // en çok kaçıranlar
 *  onBarClick?: (row) => void  // opsiyonel: tıklayınca öğrenci detayı
 */
export default function BarTopAbsentees({ data = [], onBarClick }){
  if (!Array.isArray(data) || data.length === 0){
    return <div className="muted small" style={{padding:12}}>Gösterilecek veri yok.</div>
  }
  return (
    <ResponsiveContainer width="100%" height="100%">
      <BarChart data={data} margin={{ top: 8, right: 12, left: 0, bottom: 24 }}>
        <CartesianGrid strokeDasharray="3 3" />
        <XAxis dataKey="student" angle={-15} textAnchor="end" interval={0} height={50} />
        <YAxis />
        <Tooltip />
        <Bar
          dataKey="missed"
          name="Missed"
          radius={[8,8,0,0]}
          fill="var(--red)"
          onClick={(d)=> onBarClick && onBarClick(d?.payload)}
        />
      </BarChart>
    </ResponsiveContainer>
  )
}
