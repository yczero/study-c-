import { won } from './api.js'

// 시간대별 매출 막대 차트. 라이브러리 없이 SVG로 직접 그린다.
// 주문이 있는 시간 앞뒤만 보여 주고(밤 시간 빈 막대가 길게 늘어서지 않게), 없으면 9~18시.
export default function SalesChart({ byHour }) {
  const hours = byHour.map((v, h) => (v > 0 ? h : null)).filter((h) => h !== null)
  const from = hours.length ? Math.max(0, Math.min(...hours) - 1) : 9
  const to = hours.length ? Math.min(23, Math.max(...hours) + 1) : 18
  const shown = byHour.slice(from, to + 1)
  const max = Math.max(...shown, 1)            // 모두 0이어도 0으로 나누지 않게
  const W = 640, H = 220, pad = { l: 56, r: 8, t: 12, b: 28 }
  const bw = (W - pad.l - pad.r) / shown.length
  const y = (v) => pad.t + (H - pad.t - pad.b) * (1 - v / max)

  return (
    <svg viewBox={`0 0 ${W} ${H}`} className="chart" role="img" aria-label="시간대별 매출">
      {[0, 0.5, 1].map((f) => (
        <g key={f}>
          <line x1={pad.l} x2={W - pad.r} y1={y(max * f)} y2={y(max * f)} className="grid" />
          <text x={pad.l - 6} y={y(max * f) + 4} className="axis" textAnchor="end">
            {Math.round((max * f) / 1000)}천
          </text>
        </g>
      ))}
      {shown.map((v, i) => (
        <g key={i}>
          <rect x={pad.l + i * bw + bw * 0.18} y={y(v)} width={bw * 0.64} height={H - pad.b - y(v)} rx="3" className="bar">
            <title>{`${from + i}시 ${won(v)}`}</title>
          </rect>
          <text x={pad.l + i * bw + bw / 2} y={H - 8} className="axis" textAnchor="middle">{from + i}시</text>
        </g>
      ))}
    </svg>
  )
}
