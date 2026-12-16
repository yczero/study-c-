"""22 뽀모도로 화면 그림들: 메인(집중 중), 휴식 일시정지, 트레이 메뉴 + 알림, 설정 창."""
import sys, math
import cairocffi as cairo
from winui import Win, rgb, KR, SYM, OX, OY

CW, CH = 820, 540
TS_H, ST_H, LEFT_W = 38, 24, 400
FOCUS, SHORT, LONG = rgb("#E74C3C"), rgb("#27AE60"), rgb("#2980B9")
HISTORY = [("09:40", "10:05", "C# LINQ 복습", 25), ("09:10", "09:35", "C# LINQ 복습", 25)]
WEEK = [("목", 75), ("금", 50), ("토", 0), ("일", 100), ("월", 125), ("화", 75), ("오늘", 50)]


def ring(w, x, y, size_box, progress, color, center, sub, sub_color):
    cr = w.cr
    th = max(8, size_box // 14)
    size = size_box - th - 2
    rx, ry = x + (size_box - size)/2, y + (size_box - size)/2
    cx, cy, r = rx + size/2, ry + size/2, size/2
    cr.new_path(); cr.set_line_width(th)
    cr.set_source_rgb(*rgb("#E6E6E6")); cr.arc(cx, cy, r, 0, 2*math.pi); cr.stroke()
    if progress > 0:
        cr.set_line_cap(cairo.LINE_CAP_ROUND)
        cr.set_source_rgb(*color); cr.arc(cx, cy, r, -math.pi/2, -math.pi/2 + 2*math.pi*progress); cr.stroke()
        cr.set_line_cap(cairo.LINE_CAP_BUTT)
    w.text(center, rx, ry - size*0.04, size/5.5, color=rgb("#282828"), bold=True, align="center", w=size, h=size)
    w.text(sub, rx, ry + size*0.2, size/13, color=sub_color, align="center", w=size, h=size)
    return (x, y, size_box, size_box)


def flat_button(w, box, label, color, size=16):
    """label = "⏸ 일시정지" 또는 "▶ 계속". 기호는 직접 그림 (그림용 글꼴에 없어서)."""
    w.rect(*box, fill=color)
    sym, text = label.split(" ", 1)
    tw = w.tw(text, size, bold=True)
    x = box[0] + (box[2] - (tw + 20)) / 2
    cy = box[1] + box[3] / 2
    cr = w.cr; cr.set_source_rgb(1, 1, 1)
    if sym == "⏸":
        cr.rectangle(x+1, cy-7, 4, 14); cr.rectangle(x+8, cy-7, 4, 14); cr.fill()
    else:
        cr.move_to(x+1, cy-7); cr.line_to(x+12, cy); cr.line_to(x+1, cy+7); cr.close_path(); cr.fill()
    w.text(text, x+20, box[1], size, color=(1, 1, 1), bold=True, h=box[3])


def main_window(path, state):
    focus = state == "focus"
    color = FOCUS if focus else SHORT
    mode = "집중" if focus else "짧은 휴식"
    time = "14:32" if focus else "03:12"
    total = 25*60 if focus else 5*60
    left = 14*60+32 if focus else 3*60+12
    title = f"{time} {mode} - 22 뽀모도로" if focus else "22 뽀모도로 타이머"
    w = Win(CW, CH, title)
    # 도구 막대
    w.gradient_bar(0, TS_H)
    bset = (8, 6, 66, 27)
    w.text("⚙", 15, 6, 13.3, font=SYM, h=27); w.text("설정", 33, 6, 13.3, h=27)
    w.rect(78, 9, 1, 21, fill=rgb("#C8C8C8")); w.rect(79, 9, 1, 21, fill=(1, 1, 1))
    btop = (84, 6, 92, 27)
    # 📌 (흑백 압정)
    cr = w.cr
    px, py = 92, 13
    cr.set_source_rgb(0, 0, 0); cr.set_line_width(1.2)
    cr.arc(px+6, py+4, 3.5, 0, 2*math.pi); cr.stroke()
    cr.move_to(px+3, py+8); cr.line_to(px+9, py+8); cr.stroke(); cr.move_to(px+6, py+8); cr.line_to(px+6, py+14); cr.stroke()
    w.text("항상 위", 110, 6, 13.3, h=27)
    # 왼쪽 패널
    w.rect(0, TS_H, LEFT_W, CH-TS_H-ST_H, fill=(1, 1, 1))
    Y = TS_H
    lm = (145, Y+16, 110, 28)
    w.rect(*lm, fill=color); w.text(mode, lm[0], lm[1], 13.3, color=(1, 1, 1), bold=True, align="center", w=lm[2], h=lm[3])
    rv = ring(w, 70, Y+52, 260, 1 - left/total, color, time, mode if focus else "일시정지", color)
    bs = (60, Y+326, 140, 44); flat_button(w, bs, "⏸ 일시정지" if focus else "▶ 계속", color)
    br = (208, Y+326, 62, 44)
    w.rect(*br, fill=rgb("#E1E1E1"), stroke=rgb("#ADADAD"))
    w.text("↺", br[0], br[1], 20, font=SYM, align="center", w=br[2], h=br[3]); bk = (278, Y+326, 62, 44)
    w.rect(*bk, fill=rgb("#E1E1E1"), stroke=rgb("#ADADAD"))
    # ⏭ 직접
    cr.set_source_rgb(0, 0, 0)
    bx, by = bk[0]+22, bk[1]+16
    for dx in (0, 7):
        cr.move_to(bx+dx, by); cr.line_to(bx+dx+8, by+6); cr.line_to(bx+dx, by+12); cr.close_path(); cr.fill()
    w.rect(bx+15, by, 2, 12, fill=(0, 0, 0))
    tt = (60, Y+386, 280, 25)
    w.rect(*tt, fill=(1, 1, 1), stroke=rgb("#7A7A7A"))
    w.text("WinForms 22번 README 쓰기" if focus else "", tt[0]+4, tt[1]+3, 13.3, h=19)
    done = 2 if focus else 3
    cyc = (60, Y+422, 280, 24)
    w.text("●"*done + "○"*(4-done) + f"   이번 묶음 {done}/4", cyc[0], cyc[1], 13.3, color=rgb("#404040"), align="center", w=cyc[2], h=cyc[3])
    nx = (60, Y+448, 280, 22)
    w.text("다음: 짧은 휴식 5분" if focus else "다음: 집중 25분", nx[0], nx[1], 13.3, color=rgb("#808080"), align="center", w=nx[2], h=nx[3])
    # 오른쪽 패널
    RX = LEFT_W
    w.text("오늘", RX+14, Y+12, 14.6, bold=True, h=20)
    history = HISTORY if focus else [("10:10", "10:35", "WinForms 22번 README 쓰기", 25)] + HISTORY
    minutes = sum(h[3] for h in history)
    lt = (RX+12, Y+34, 390, 34)
    w.text(f"집중 {minutes}분 · {len(history)}번" if minutes < 60 else f"집중 {minutes//60}시간 {minutes%60}분 · {len(history)}번", lt[0], lt[1], 20, color=FOCUS, bold=True, h=lt[3])
    lv = (RX+14, Y+74, 392, 190)
    w.rect(*lv, fill=(1, 1, 1), stroke=rgb("#828790"))
    cols = [("시작", 64), ("끝", 64), ("할 일", 200), ("분", 50)]
    hx = lv[0]+1
    w.rect(lv[0]+1, lv[1]+1, lv[2]-2, 24, fill=(1, 1, 1))
    for name, cw in cols:
        if name == "분": w.text(name, hx, lv[1]+1, 12, align="right", w=cw-6, h=24)
        else: w.text(name, hx+6, lv[1]+1, 12, h=24)
        hx += cw; w.rect(hx-1, lv[1]+4, 1, 18, fill=rgb("#E5E5E5"))
    w.rect(lv[0]+1, lv[1]+25, lv[2]-2, 1, fill=rgb("#E5E5E5"))
    for i, row in enumerate(history):
        ry = lv[1]+26 + i*22
        hx = lv[0]+1
        for (name, cw), val in zip(cols, row):
            if name == "분": w.text(str(val), hx, ry, 12, align="right", w=cw-6, h=22)
            else: w.text(val, hx+6, ry, 12, h=22)
            hx += cw
        w.rect(lv[0]+1, ry+21, lv[2]-2, 1, fill=rgb("#F0F0F0"))
    hx = lv[0]+1
    for _, cw in cols:
        hx += cw; w.rect(hx-1, lv[1]+26, 1, lv[3]-27, fill=rgb("#F0F0F0"))
    w.text("최근 7일", RX+14, Y+278, 14.6, bold=True, h=20)
    wc = (RX+14, Y+304, 392, 164)
    week = list(WEEK); week[-1] = ("오늘", minutes)
    top, bottom = 22, 24
    chart_h = wc[3] - top - bottom
    mx = max(30, max(m for _, m in week))
    slot = wc[2] / 7
    bw = min(36, slot*0.55)
    w.rect(wc[0], wc[1]+top+chart_h, wc[2], 1, fill=rgb("#D2D2D2"))
    for i, (lab, m) in enumerate(week):
        cx = wc[0] + slot*i + slot/2
        h = chart_h * m / mx
        today = lab == "오늘"
        if m > 0:
            x0, y0 = cx - bw/2, wc[1]+top+chart_h-h
            rad = min(6, bw/2)
            cr.new_path()
            cr.arc(x0+rad, y0+rad, rad, math.pi, 1.5*math.pi); cr.arc(x0+bw-rad, y0+rad, rad, 1.5*math.pi, 2*math.pi)
            cr.line_to(x0+bw, y0+h); cr.line_to(x0, y0+h); cr.close_path()
            cr.set_source_rgb(*(FOCUS if today else rgb("#FCA5A5"))); cr.fill()
            w.text(f"{m}분", cx-30, y0-17, 11.3, color=rgb("#696969"), align="center", w=60, h=15)
        w.text(lab, cx-30, wc[1]+top+chart_h+4, 11.3, color=(0, 0, 0) if today else rgb("#696969"), bold=today, align="center", w=60, h=15)
    # 상태 표시줄
    SY = CH - ST_H
    w.rect(0, SY, CW, ST_H, fill=rgb("#F0F0F0"))
    w.text("집중 시작!" if focus else "일시정지. 다시 누르면 이어서 해요.", 6, SY, 12, h=ST_H)
    if focus:
        for n, b in [(1, bset), (2, btop), (3, lm), (4, rv), (5, bs), (6, br), (7, bk), (8, tt), (9, cyc), (10, nx),
                     (11, lt), (12, lv), (13, wc), (14, (2, SY+1, 300, ST_H-2))]:
            w.label(n, b)
    else:
        for n, b in [(1, lm), (2, (rv[0]+70, rv[1]+163, 120, 30)), (3, bs), (4, cyc), (5, lt)]:
            w.label(n, b)
    w.save(path)


def tray_icon(cr, x, y, size, minutes, color):
    cr.set_source_rgb(*color); cr.arc(x+size/2, y+size/2, size/2-0.5, 0, 2*math.pi); cr.fill()
    cr.select_font_face("DejaVu Sans", cairo.FONT_SLANT_NORMAL, cairo.FONT_WEIGHT_BOLD)
    cr.set_font_size(size*0.5 if minutes > 9 else size*0.6)
    s = str(minutes); ext = cr.text_extents(s)
    cr.set_source_rgb(1, 1, 1); cr.move_to(x+size/2-ext[4]/2, y+size/2+ext[3]/2-0.5); cr.show_text(s)


def tray_scene(path):
    """작업 표시줄 오른쪽 끝: 트레이 아이콘, 우클릭 메뉴, 알림."""
    W, H = 560, 330
    surf = cairo.ImageSurface(cairo.FORMAT_ARGB32, W, H)
    w = Win.__new__(Win); w.surf, w.cr, w.labels, w.cw = surf, cairo.Context(surf), [], W
    cr = w.cr
    g = cairo.LinearGradient(0, 0, W, H); g.add_color_stop_rgb(0, .20, .28, .42); g.add_color_stop_rgb(1, .12, .16, .26)
    cr.set_source(g); cr.paint()
    # 작업 표시줄
    TB = H - 48
    w.rect(0, TB, W, 48, fill=rgb("#F3F3F3")); w.rect(0, TB, W, 1, fill=rgb("#DADADA"))
    w.text("^", 300, TB, 14, color=rgb("#404040"), font=SYM, h=48)
    icon_box = (322, TB+12, 24, 24)
    w.rect(icon_box[0]-4, icon_box[1]-4, 32, 32, fill=rgb("#E5E5E5"))
    tray_icon(cr, icon_box[0]+2, icon_box[1]+2, 20, 15, FOCUS)
    # 와이파이 · 소리 (단순)
    cr.set_source_rgb(*rgb("#303030")); cr.set_line_width(1.6)
    for r in (4, 8, 12): cr.new_path(); cr.arc(378, TB+31, r, -2.36, -0.78); cr.stroke()
    cr.move_to(404, TB+20); cr.line_to(409, TB+20); cr.line_to(414, TB+15); cr.line_to(414, TB+33); cr.line_to(409, TB+28); cr.line_to(404, TB+28); cr.close_path(); cr.fill()
    w.text("오후 3:27", 440, TB+5, 12, align="center", w=100, h=18)
    w.text("2026-12-16", 440, TB+24, 12, align="center", w=100, h=18)
    # 우클릭 메뉴
    items = [("⏸ 일시정지", True), ("창 열기", False), None, ("끝내기", False)]
    mx, mw = 250, 150
    mh = sum(6 if it is None else 26 for it in items) + 6
    my = TB - mh - 4
    w.shadow(mx, my, mw, mh)
    w.rect(mx, my, mw, mh, fill=rgb("#F2F2F2"), stroke=rgb("#CCCCCC"))
    iy = my + 3
    for it in items:
        if it is None:
            w.rect(mx+28, iy+2, mw-32, 1, fill=rgb("#D7D7D7")); iy += 6; continue
        label, bold = it
        if bold:
            w.rect(mx+3, iy, mw-6, 26, fill=rgb("#CCE8FF"), stroke=rgb("#99D1FF"))
            w.rect(mx+30, iy+8, 3, 10, fill=(0, 0, 0)); w.rect(mx+36, iy+8, 3, 10, fill=(0, 0, 0))   # ⏸
            label = label.split(" ", 1)[1]
            w.text(label, mx+44, iy, 12, bold=True, h=26)
        else:
            w.text(label, mx+30, iy, 12, h=26)
        iy += 26
    menu_box = (mx, my, mw, mh)
    # 마우스 올렸을 때 글자
    # 알림 (윈도우 11 토스트)
    tw_, th_ = 250, 96
    tx, ty = W - tw_ - 12, 16
    w.shadow(tx, ty, tw_, th_, 8)
    w.rect(tx, ty, tw_, th_, fill=rgb("#FAFAFA"), stroke=rgb("#E0E0E0"))
    tray_icon(cr, tx+14, ty+12, 16, 5, SHORT)
    w.text("WinFormsStudy", tx+38, ty+10, 11.3, color=rgb("#505050"), h=20)
    w.text("✕", tx+tw_-28, ty+8, 11, color=rgb("#707070"), font=SYM, h=20)
    w.text("뽀모도로", tx+14, ty+38, 13.3, bold=True, h=20)
    w.text("집중 끝! 이제 짧은 휴식 5분", tx+14, ty+62, 12.6, color=rgb("#303030"), h=20)
    toast_box = (tx, ty, tw_, th_)
    # 마우스 커서
    cx, cy = 352, TB+30
    pts = [(0, 0), (0, 17), (4, 13), (7, 20), (9.5, 19), (6.5, 12), (12, 12)]
    cr.move_to(cx, cy)
    for px, py in pts[1:]: cr.line_to(cx+px, cy+py)
    cr.close_path(); cr.set_source_rgb(1, 1, 1); cr.fill_preserve(); cr.set_source_rgb(0, 0, 0); cr.set_line_width(1); cr.stroke()
    w.label(1, (icon_box[0]-10, icon_box[1]-10, 44, 44))
    w.label(2, menu_box)
    w.label(3, toast_box)
    w.save(path)


def settings_scene(path):
    w = Win(346, 324, "설정", caption="close")
    rows = [("집중", "25", "분", 22), ("짧은 휴식", "5", "분", 58), ("긴 휴식", "15", "분", 94), ("긴 휴식 간격", "4", "번마다", 130)]
    boxes = []
    for cap, val, unit, y in rows:
        w.text(cap, 20, y+2, 13.3, h=19)
        b = (150, y, 70, 25)
        w.rect(*b, fill=(1, 1, 1), stroke=rgb("#7A7A7A"))
        w.text(val, b[0], b[1], 13.3, align="right", w=b[2]-24, h=25)
        w.rect(b[0]+b[2]-18, b[1]+1, 17, 23, fill=rgb("#F0F0F0"))
        cr = w.cr; cr.set_source_rgb(*rgb("#404040"))
        ax = b[0]+b[2]-9.5
        cr.move_to(ax-3, b[1]+10); cr.line_to(ax, b[1]+6); cr.line_to(ax+3, b[1]+10); cr.close_path(); cr.fill()
        cr.move_to(ax-3, b[1]+15); cr.line_to(ax, b[1]+19); cr.line_to(ax+3, b[1]+15); cr.close_path(); cr.fill()
        w.text(unit, 226, y+2, 13.3, h=19)
        boxes.append(b)
    def checkbox(x, y, label, checked):
        w.rect(x, y+5, 13, 13, fill=(1, 1, 1), stroke=rgb("#333333"))
        if checked:
            cr = w.cr; cr.set_source_rgb(0, 0, 0); cr.set_line_width(1.6)
            cr.move_to(x+3, y+11.5); cr.line_to(x+5.5, y+14.5); cr.line_to(x+10, y+8.5); cr.stroke()
        end = w.text(label, x+19, y, 13.3, h=23)
        return (x-2, y, end-x+6, 23)
    c1 = checkbox(22, 170, "끝나면 다음 것 바로 시작", False)
    c2 = checkbox(22, 200, "끝날 때 소리 내기", True)
    c3 = checkbox(22, 230, "최소화하면 트레이로 숨기기", True)
    bd = w.button(20, 276, 100, 32, "기본값")
    ok = w.button(140, 276, 90, 32, "저장", default=True)
    cancel = w.button(236, 276, 90, 32, "취소")
    for n, b in [(1, boxes[0]), (2, boxes[1]), (3, boxes[2]), (4, boxes[3]), (5, c1), (6, c2), (7, c3), (8, bd), (9, ok)]:
        w.label(n, b)
    w.save(path)


if __name__ == "__main__":
    out = sys.argv[1]
    main_window(f"{out}/22-pomodoro.png", "focus")
    main_window(f"{out}/22-pomodoro-break.png", "break")
    tray_scene(f"{out}/22-tray.png")
    settings_scene(f"{out}/22-settings.png")
