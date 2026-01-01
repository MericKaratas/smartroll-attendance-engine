import React from 'react'
import { NavLink } from 'react-router-dom'

export default function Subnav({ items = [] }) {
  return (
    <div className="subnav">
      <div className="subnav-inner">
        {items.map(it => (
          <NavLink
            key={it.to}
            to={it.to}
            className={({isActive}) => isActive ? 'active' : undefined}
            end={it.end ?? false}
          >
            {it.label}
          </NavLink>
        ))}
      </div>
    </div>
  )
}
