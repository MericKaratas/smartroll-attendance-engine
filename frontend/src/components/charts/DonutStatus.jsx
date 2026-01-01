import React from 'react'
import { PieChart, Pie, Cell, Tooltip, Legend, ResponsiveContainer } from 'recharts'

/**
 * props:
 *  data = [{ name:'Present', value: 12 }, { name:'Late', value: 3 }, { name:'Absent', value: 4 }]
 *  colors = ['#2E7D32', '#F9C74F', 'var(--red)']  // opsiyonel
 */
export default function DonutStatus({ data, colors }) {
  const palette = colors || ['#2E7D32', '#F9C74F', 'var(--red)']
  const total = data.reduce((a,b)=>a+(b.value||0),0)
  return (
    <ResponsiveContainer width="100%" height={260}>
      <PieChart>
        <Pie
          data={data}
          innerRadius={60}
          outerRadius={100}
          paddingAngle={2}
          dataKey="value"
          nameKey="name"
        >
          {data.map((_, i) => <Cell key={i} fill={palette[i % palette.length]} />)}
        </Pie>
        <Tooltip />
        <Legend />
        {/* merkez toplam */}
        <text x="50%" y="50%" textAnchor="middle" dominantBaseline="middle" style={{fontWeight:700}}>
          {total}
        </text>
      </PieChart>
    </ResponsiveContainer>
  )
}
