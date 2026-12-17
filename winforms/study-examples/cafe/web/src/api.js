// 서버와 이야기하는 곳은 이 파일뿐 (C#의 CafeApi.cs와 같은 역할)
async function send(method, url, body) {
  const res = await fetch(url, {
    method,
    headers: body ? { 'Content-Type': 'application/json' } : undefined,
    body: body ? JSON.stringify(body) : undefined,
  })
  const data = await res.json().catch(() => ({}))
  if (!res.ok) throw new Error(typeof data.detail === 'string' ? data.detail : `요청 실패 (${res.status})`)
  return data
}

export const getStats = () => send('GET', '/api/stats/today')
export const getMenu = () => send('GET', '/api/menu')
export const patchMenu = (id, change) => send('PATCH', `/api/menu/${id}`, change)

// 실시간 알림. 브라우저의 EventSource는 끊기면 알아서 다시 연결한다.
export function listen(onEvent, onConnection) {
  const source = new EventSource('/api/events')
  source.onopen = () => onConnection(true)
  source.onerror = () => onConnection(false)
  source.onmessage = (e) => onEvent(JSON.parse(e.data))
  return () => source.close()   // 화면이 사라질 때 연결 닫기
}

export const won = (n) => `${n.toLocaleString('ko-KR')}원`
