import React from 'react'

// ChartCard.jsx
export default function ChartCard({ title, children, right }) {
  return (
    <div className="card" style={{display:'flex', flexDirection:'column', gap:10}}>
      <div style={{display:'flex', alignItems:'center', justifyContent:'space-between'}}>
        <h3 style={{margin:0}}>{title}</h3>
        {right}
      </div>
      {/* ↓ Grafiğin tutunacağı net bir yükseklik veriyoruz */}
      <div style={{width:'100%', height:300}}>
        {children}
      </div>
    </div>
  )
}

