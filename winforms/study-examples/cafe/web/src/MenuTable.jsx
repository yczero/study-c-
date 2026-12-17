import { useState } from 'react'
import { patchMenu, won } from './api.js'

// 메뉴 표: 가격 · 재고를 고치고 저장, 품절은 체크하면 바로 저장.
// 저장하면 서버가 "menu_changed" 알림을 보내서 키오스크 버튼도 바로 바뀐다.
export default function MenuTable({ menu, onError }) {
  return (
    <table className="menu">
      <thead>
        <tr><th>분류</th><th>메뉴</th><th>가격</th><th>재고</th><th>품절</th><th></th></tr>
      </thead>
      <tbody>
        {menu.map((m) => <Row key={m.id} m={m} onError={onError} />)}
      </tbody>
    </table>
  )
}

function Row({ m, onError }) {
  // 입력 중인 값(draft). 서버 값(m)이 바뀌면 key가 같아도 draft는 남으니, 저장한 뒤엔 draft를 비운다.
  const [draft, setDraft] = useState({})
  const price = draft.price ?? m.price
  const stock = draft.stock ?? m.stock
  const changed = price !== m.price || stock !== m.stock

  const save = async (change) => {
    try {
      await patchMenu(m.id, change)
      setDraft({})
    } catch (e) {
      onError(`${m.name}: ${e.message}`)
    }
  }

  const num = (key) => (e) => setDraft({ ...draft, [key]: e.target.value === '' ? 0 : Number(e.target.value) })

  return (
    <tr className={m.available ? '' : 'off'}>
      <td>{m.category}</td>
      <td>{m.name}</td>
      <td><input type="number" min="0" step="100" value={price} onChange={num('price')} aria-label={`${m.name} 가격`} /></td>
      <td className={m.stock <= 5 ? 'low' : ''}>
        <input type="number" min="0" value={stock} onChange={num('stock')} aria-label={`${m.name} 재고`} />
      </td>
      <td><input type="checkbox" checked={m.sold_out} onChange={(e) => save({ sold_out: e.target.checked })} aria-label={`${m.name} 품절`} /></td>
      <td>
        <button disabled={!changed} onClick={() => save({ price, stock })}>저장</button>
        <span className="hint">{changed ? `원래 ${won(m.price)} · ${m.stock}개` : ''}</span>
      </td>
    </tr>
  )
}
