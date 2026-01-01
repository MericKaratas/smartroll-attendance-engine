import React, { useMemo } from "react";

/**
 * props:
 * items = [{ day:1..7, start:dk, end:dk, title, subtitle?, location? }]
 */
export default function TimeTableGrid({
  items = [],
  title = "Haftalık Ders Programım",
  startMinute = 8 * 60,
  endMinute = 19 * 60,
  rowStep = 60,
  maxWidth = 1800,
}) {
  // Sadece hafta içi (1–5) gösteriyorum, istersen 7 güne çıkarırız
  const DAYS_TR = ["Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma","Cumartesi","Pazar"];
  const clampDay = (d) => Math.max(1, Math.min(7, d | 0));

  const mm = (m) => {
    const H = String(Math.floor(m / 60)).padStart(2, "0");
    return `${H}:00`;
  };

  // Saat satırları
  const rows = useMemo(() => {
    const r = [];
    for (let m = startMinute; m < endMinute; m += rowStep) {
      r.push({ from: m, to: Math.min(m + rowStep, endMinute) });
    }
    return r;
  }, [startMinute, endMinute, rowStep]);

  // [gün][rowIndex] => ders listesi
  const eventsByCell = useMemo(() => {
    const map = {};
    for (let d = 1; d <= 7; d++) {
      map[d] = Array(rows.length)
        .fill(0)
        .map(() => []);
    }

    items.forEach((ev) => {
      const d = clampDay(ev.day);
      const rowIndex = Math.floor((ev.start - startMinute) / rowStep);
      if (rowIndex >= 0 && rowIndex < rows.length) {
        map[d][rowIndex].push(ev);
      }
    });

    return map;
  }, [items, rows.length, startMinute, rowStep]);

  return (
    <div
    className="tt-wrap"
    style={{ width: "100%", maxWidth: "1800", margin: "0 auto" }}
  >
      <div className="tt-title">{title}</div>

      <div className="tt-table-wrapper">
        <table className="tt-table">
          <thead>
            <tr>
              <th className="tt-time-head" />
              {DAYS_TR.map((d) => (
                <th key={d} className="tt-day-head">
                  {d}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {rows.map((r, rowIdx) => (
              <tr key={r.from}>
                {/* Saat sütunu – solda dikey */}
                <td className="tt-time-cell">{mm(r.from)}</td>

                {/* Gün hücreleri */}
                {DAYS_TR.map((_, colIdx) => {
                  const dayIndex = colIdx + 1; 
                  const cellEvents = eventsByCell[dayIndex][rowIdx] || [];
                  return (
                    <td key={colIdx} className="tt-slot-cell">
                      {cellEvents.map((ev, i) => (
                        <div key={i} className="tt-event">
                          <div className="tt-event-time">
                            {mm(ev.start)} – {mm(ev.end)}
                          </div>
                          <div className="tt-event-title">{ev.title}</div>
                          {ev.location && (
                            <div className="tt-event-room">{ev.location}</div>
                          )}
                        </div>
                      ))}
                    </td>
                  );
                })}
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* STYLES */}
      <style>{`
        .tt-wrap {
          width: 100%;              /* 🔴 eklenecek */
          max-width: 1800px;   
          border-radius: 14px;
          border: 1px solid #dde2eb;
          background: #ffffff;
          box-shadow: 0 0 0 1px rgba(0,0,0,0.02);
        }

        .tt-title {
          text-align: center;
          font-weight: 800;
          padding: 12px 0;
          font-size: 18px;
          border-bottom: 1px solid #e3e7f0;
        }

        .tt-table-wrapper {
          padding: 4px 10px 10px;
        }

        .tt-table {
          width: 100%;
          border-collapse: collapse;
          table-layout: fixed;
          font-size: 13px;
        }

        .tt-table th,
        .tt-table td {
          border: 1px solid #e3e7f0;
        }

        .tt-time-head {
          width: 70px;
          background: #f7f8fb;
        }

        .tt-day-head {
          height: 40px;
          text-align: center;
          font-weight: 700;
          background: #f9fafc;
        }

        .tt-time-cell {
          text-align: center;
          background: #f9fafc;
          color: #6b7280;
          font-weight: 600;
          height: 55px;
        }

        .tt-slot-cell {
          position: relative;
          height: 55px;
          background: #ffffff;
        }

        .tt-event {
          display: inline-flex;
          flex-direction: column;
          gap: 2px;
          padding: 6px 8px;
          border-radius: 6px;
          background: #e5edf7;
          border: 1px solid #d3deee;
          font-size: 11px;
          color: #1f2933;
          max-width: 90%;
        }

        .tt-event-time {
          font-weight: 600;
        }

        .tt-event-title {
          font-weight: 700;
        }

        .tt-event-room {
          font-size: 10px;
          font-weight: 700;
          color: #3856a8;
        }
      `}</style>
    </div>
  );
}
