import { useCallback, useEffect, useState } from 'react'
import { getMenu, getStats, listen, won } from './api.js'
import MenuTable from './MenuTable.jsx'
import SalesChart from './SalesChart.jsx'
import './App.css'

export default function App() {
  const [stats, setStats] = useState(null)
  const [menu, setMenu] = useState([])
  const [live, setLive] = useState(false)
  const [error, setError] = useState('')
  const [lastEvent, setLastEvent] = useState('')

  const load = useCallback(async () => {
    try {
      const [s, m] = await Promise.all([getStats(), getMenu()])
      setStats(s)
      setMenu(m)
      setError('')
    } catch (e) {
      setError(e.message)
    }
  }, [])

  // 처음 한 번 읽고, 그 뒤로는 알림이 올 때마다 다시 읽는다 (주기적으로 묻지 않음)
  useEffect(() => {
    load()
    return listen(
      (e) => {
        setLastEvent(describe(e))
        load()
      },
      (ok) => {
        setLive(ok)
        if (ok) load()
      },
    )
  }, [load])

  return (
    <main>
      <header>
        <h1>카페 관리자</h1>
        <span className={live ? 'live on' : 'live'}>{live ? '● 실시간 연결됨' : '● 연결 끊김 — 다시 연결하는 중'}</span>
        <span className="event">{lastEvent}</span>
      </header>
      {error && <p className="error">{error}</p>}

      {stats && (
        <>
          <section className="tiles">
            <Tile label="오늘 매출" value={won(stats.sales)} />
            <Tile label="주문 수" value={`${stats.count}건`} />
            <Tile label="평균 주문 금액" value={won(stats.avg)} />
          </section>

          <section className="row">
            <div className="card wide">
              <h2>시간대별 매출</h2>
              {stats.count === 0 ? <p className="empty">아직 주문이 없어요.</p> : <SalesChart byHour={stats.by_hour} />}
            </div>
            <div className="card">
              <h2>많이 팔린 메뉴</h2>
              <ol className="top">
                {stats.top.map((t) => (
                  <li key={t.name}><b>{t.name}</b><span>{t.qty}개 · {won(t.sales)}</span></li>
                ))}
              </ol>
              {stats.top.length === 0 && <p className="empty">아직 주문이 없어요.</p>}
              <h2>재고 부족 (5개 이하)</h2>
              <ul className="low-list">
                {stats.low_stock.map((m) => <li key={m.id}>{m.name} <b>{m.stock}개</b></li>)}
              </ul>
              {stats.low_stock.length === 0 && <p className="empty">모두 넉넉해요.</p>}
            </div>
          </section>
        </>
      )}

      <section className="card">
        <h2>메뉴 관리</h2>
        <MenuTable menu={menu} onError={setError} />
      </section>
    </main>
  )
}

function Tile({ label, value }) {
  return (
    <div className="tile">
      <span>{label}</span>
      <b>{value}</b>
    </div>
  )
}

function describe(e) {
  const time = new Date().toLocaleTimeString('ko-KR')
  if (e.type === 'order_new') return `${time} 새 주문 ${e.order_no}번`
  if (e.type === 'order_status') return `${time} ${e.order_no}번 → ${e.status}`
  return `${time} 메뉴가 바뀌었어요`
}
