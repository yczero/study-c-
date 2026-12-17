import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react()],
  // /api 로 시작하는 요청은 파이썬 카페 서버(8100번)로 넘긴다 → CORS 설정이 필요 없다
  server: { port: 5174, proxy: { '/api': 'http://127.0.0.1:8100' } },
})
