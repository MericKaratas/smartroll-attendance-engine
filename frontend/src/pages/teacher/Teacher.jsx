// src/pages/teacher/Teacher.jsx
import React from 'react'
import { Routes, Route, Navigate } from 'react-router-dom'
import Subnav from '../../components/Subnav'

import TeacherDashboard from './TeacherDashboard'
import TeacherSchedule from './TeacherSchedule'
import TeacherStartSession from './TeacherStartSession'
import TeacherRoster from './TeacherRoster'
import TeacherLessons from './TeacherLessons'

export default function Teacher(){
  return (
    <div className="container">
      {/* Yatay alt menü */}
      <Subnav
        items={[
          { to: 'dashboard',     label: 'Dashboard' },
          { to: 'schedule',      label: 'Schedule' },
          { to: 'start-session', label: 'Start Session' },
          { to: 'roster',        label: 'Roster' },
          { to: 'lessons',       label: 'Lessons' },
        ]}
      />

      {/* Alt rotalar */}
      <Routes>
        <Route index element={<Navigate to="dashboard" replace />} />
        <Route path="dashboard"     element={<TeacherDashboard />} />
        <Route path="schedule"      element={<TeacherSchedule />} />
        <Route path="start-session" element={<TeacherStartSession />} />
        <Route path="roster"        element={<TeacherRoster />} />
        <Route path="lessons"       element={<TeacherLessons />} />
        <Route path="*"             element={<Navigate to="dashboard" replace />} />
      </Routes>
    </div>
  )
}
