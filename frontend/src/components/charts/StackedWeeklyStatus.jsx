// src/components/charts/StackedWeeklyStatus.jsx
import React from 'react'
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer } from 'recharts'

/**
 * props:
 *  data = [{ week:'W1', Present:4, Late:1, Absent:0 }, ...]  // varsayılan
 *  xKey = 'week'  // İSTEĞE GÖRE: 'lesson' da olabilir
 */
export default function StackedWeeklyStatus({ data = [], xKey = 'week' }) {
  if (!Array.isArray(data) || data.length === 0) {
    return <div className="muted small" style={{padding:12}}>Gösterilecek veri yok.</div>
  }
  return (
    <ResponsiveContainer width="100%" height="100%">
      <BarChart data={data} margin={{ top: 8, right: 12, left: 0, bottom: 8 }}>
        <CartesianGrid strokeDasharray="3 3" />
        <XAxis dataKey={xKey} />
        <YAxis />
        <Tooltip />
        <Legend />
        <Bar dataKey="Present" stackId="s" />
        <Bar dataKey="Late"    stackId="s" />
        <Bar dataKey="Absent"  stackId="s" />
      </BarChart>
    </ResponsiveContainer>
  )
}
