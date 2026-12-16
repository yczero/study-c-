"""21 칸반 보드 화면 그림들: 메인, 카드 확대, 끄는 중, 우클릭 메뉴, 검색, 카드 수정 창."""
import sys, math
import cairocffi as cairo
from winui import Win, rgb, KR, SYM, OX, OY

CW, CH = 1100, 680
TS_H, ST_H = 38, 24
COL_X = [12, 375, 738]
COL_W = 350
PANEL_Y, PANEL_H = 50, 594
HEAD_H = 40
CARD_W, CARD_H, STEP = 330, 100, 108
HEAD_BG = ["#DBE4F2", "#FFECCC", "#D6F0DC"]
NAMES = ["할 일", "하는 중", "완료"]
TAG_COLORS = [(219, 234, 254), (220, 252, 231), (254, 243, 199), (252, 231, 243), (237, 233, 254), (224, 242, 241)]
PRIO = {"High": (220, 38, 38), "Normal": (245, 158, 11), "Low": (148, 163, 184)}

ITEMS = [
    # (칸, 제목, 중요도, 정보(아이콘, 글자, 색), 태그, 체크(완료, 전체), 끝남)
    (0, "WinForms 21번 README 쓰기", "High", [("cal", "12월 17일 · 내일")], "orange", ["공부", "깃허브"], (1, 3), False),
    (0, "C# LINQ 복습", "Normal", [("cal", "12월 21일 · D-5")], "gray", ["공부"], None, False),
    (0, "운동 30분", "Low", [], "gray", ["생활"], None, False),
    (1, "드래그 앤 드롭 이해하기", "High", [("cal", "12월 15일 · 1일 지남")], "red", ["공부"], (2, 3), False),
    (1, "장보기", "Normal", [("cal", "12월 16일 · 오늘"), ("note", "메모")], "orange", ["생활"], None, False),
    (2, "지뢰찾기 만들기", "Normal", [("check", "12/16 완료")], "gray", ["공부", "깃허브"], None, True),
    (2, "미니 그림판 만들기", "Normal", [("check", "12/16 완료")], "gray", ["공부", "깃허브"], None, True),
]
INFO_COLORS = {"red": rgb("#DC143C"), "orange": rgb("#FF8C00"), "gray": rgb("#696969")}


def c255(t): return tuple(v/255 for v in t)


def tag_color(tag): return c255(TAG_COLORS[sum(ord(ch) for ch in tag.lower()) % len(TAG_COLORS)])


def icon(w, kind, x, y, col):
    """GDI가 그리는 흑백 이모지 비슷하게: 달력, 메모, 체크, 알람."""
    cr = w.cr
    cr.set_source_rgb(*col); cr.set_line_width(1.1)
    if kind == "cal":
        cr.rectangle(x+0.5, y+2.5, 11, 10); cr.stroke(); cr.rectangle(x+0.5, y+2.5, 11, 3); cr.fill()
        for i in range(3):
            for j in range(2): cr.rectangle(x+2.5+i*3, y+7+j*2.6, 1.6, 1.6); cr.fill()
    elif kind == "note":
        cr.rectangle(x+1.5, y+1.5, 9, 11); cr.stroke()
        for i in range(3): cr.move_to(x+3.5, y+5+i*2.5); cr.line_to(x+8.5, y+5+i*2.5); cr.stroke()
    elif kind == "check":
        cr.set_line_width(1.8); cr.move_to(x+1, y+7.5); cr.line_to(x+4.5, y+11); cr.line_to(x+11, y+3); cr.stroke()
    elif kind == "alarm":
        cr.arc(x+6, y+8, 5, 0, 2*math.pi); cr.stroke()
        cr.move_to(x+6, y+8); cr.line_to(x+6, y+5); cr.move_to(x+6, y+8); cr.line_to(x+8, y+9); cr.stroke()
        cr.move_to(x+1, y+3.5); cr.line_to(x+3, y+1.5); cr.move_to(x+11, y+3.5); cr.line_to(x+9, y+1.5); cr.stroke()


def draw_card(w, x, y, item, selected=False, width=CARD_W, ghost=False):
    col, title, prio, info, info_col, tags, check, done = item
    cr = w.cr
    if ghost: cr.push_group()
    w.rect(x, y, width, CARD_H, fill=rgb("#E8F2FF") if selected else (1, 1, 1))
    w.rect(x, y, 6, CARD_H, fill=c255(PRIO[prio]))
    # 제목
    tcol = (0.5, 0.5, 0.5) if done else (0, 0, 0)
    end = w.text(title, x+14, y+8, 14, color=tcol, bold=True, h=22)
    if done: w.line(x+14, y+19.5, end, y+19.5, tcol, 1.2)
    # 정보 줄
    ic = INFO_COLORS[info_col]
    ix = x + 14
    if not info:
        w.text("마감일 없음", ix, y+32, 12, color=ic, h=18)
    for kind, s in info:
        icon(w, kind, ix, y+34, ic)
        ix = w.text(s, ix+16, y+32, 12, color=ic, h=18) + 16
    # 태그 칩
    tx = x + 12
    for t in tags:
        tw = w.tw("#" + t, 11.3) + 8
        w.rect(tx, y+54, tw, 19, fill=tag_color(t))
        w.text("#" + t, tx+4, y+54, 11.3, h=19)
        tx += tw + 4
    # 체크리스트
    if check:
        d, n = check
        w.rect(x+14, y+82, 140, 10, fill=rgb("#E6E6E6"), stroke=rgb("#BCBCBC"))
        w.rect(x+15, y+83, 138*d/n, 8, fill=rgb("#06B025"))
        w.text(f"☑ {d}/{n}", x+160, y+77, 11.3, color=rgb("#696969"), font=SYM, h=18)
    # 테두리
    if selected:
        cr.set_source_rgb(*rgb("#1E90FF")); cr.set_line_width(2); cr.rectangle(x+1, y+1, width-2, CARD_H-2); cr.stroke()
    else:
        w.rect(x, y, width, CARD_H, stroke=c255((210, 214, 220)))
    if ghost:
        cr.pop_group_to_source(); cr.paint_with_alpha(0.55)
    return (x, y, width, CARD_H)


def board(w, items, selected_title=None, counts=None, skip=None):
    """세 칸을 그리고 카드 위치를 돌려준다."""
    w.rect(0, TS_H, CW, CH-TS_H-ST_H, fill=rgb("#F0F0F0"))
    pos = {}
    for i in range(3):
        px = COL_X[i]
        w.rect(px, PANEL_Y, COL_W, PANEL_H, fill=rgb("#ECEFF4"))
        w.rect(px, PANEL_Y, COL_W, HEAD_H, fill=rgb(HEAD_BG[i]))
        col_items = [it for it in items if it[0] == i]
        label = counts[i] if counts else f"{NAMES[i]}  ·  {len(col_items)}"
        w.text(label, px+10, PANEL_Y, 14.6, bold=True, h=HEAD_H)
        y = PANEL_Y + HEAD_H + 6
        for it in col_items:
            pos[it[1]] = (px+10, y)
            if it[1] != skip:
                draw_card(w, px+10, y, it, selected=(it[1] == selected_title))
            y += STEP
        pos[f"end{i}"] = (px+10, y)
    return pos


def toolbar(w, search="", tag="모든 태그", overdue=False):
    w.gradient_bar(0, TS_H)
    boxes = {}
    x = 8
    def btn(key, sym, label, bold=False, checked=False, sym_font=SYM):
        nonlocal x
        bw = int((w.tw(sym, 13.3, sym_font) + 5 if sym else 0) + w.tw(label, 13.3, bold=bold) + 14)
        b = (x, 6, bw, 27)
        if checked: w.rect(*b, fill=rgb("#CCE8FF"), stroke=rgb("#99D1FF"))
        nx = x + 7
        if sym == "alarm":
            icon(w, "alarm", nx, 13, (0, 0, 0)); nx += 17
        elif sym:
            nx = w.text(sym, nx, 6, 13.3, font=sym_font, bold=bold, h=27) + 5
        w.text(label, nx, 6, 13.3, bold=bold, h=27)
        boxes[key] = b; x += bw
    def sep():
        nonlocal x
        w.rect(x+2, 9, 1, 21, fill=rgb("#C8C8C8")); w.rect(x+3, 9, 1, 21, fill=(1, 1, 1)); x += 8
    btn("new", "＋", "새 카드", bold=True, sym_font=KR)
    btn("edit", "✎", "수정"); btn("delete", "✕", "삭제")
    sep()
    w.text("검색", x+4, 6, 13.3, h=27); x += 42
    boxes["search"] = (x, 6, 200, 26)
    w.rect(x, 6, 200, 26, fill=(1, 1, 1), stroke=rgb("#7A7A7A"))
    if search:
        end = w.text(search, x+4, 6, 13.3, h=26); w.line(end+1, 11, end+1, 27)
    x += 206
    cb = (x, 6, 130, 26); boxes["tag"] = cb
    g = cairo.LinearGradient(0, 6, 0, 32); g.add_color_stop_rgb(0, .94, .94, .94); g.add_color_stop_rgb(1, .898, .898, .898)
    w.cr.set_source(g); w.cr.rectangle(*cb); w.cr.fill(); w.rect(*cb, stroke=rgb("#ACACAC"))
    w.text(tag, x+6, 6, 13.3, h=26)
    ax, ay = x+130-14, 19
    w.cr.set_source_rgb(*rgb("#404040")); w.cr.set_line_width(1.2)
    w.cr.move_to(ax-4, ay-2); w.cr.line_to(ax, ay+2); w.cr.line_to(ax+4, ay-2); w.cr.stroke()
    x += 136
    btn("overdue", "alarm", "마감 지난 것만", checked=overdue)
    sep()
    btn("export", "↓", "마크다운으로 내보내기")
    return boxes


def statusbar(w, status, undo=None, summary="전체 7 · 완료 2 · 마감 지남 1", percent=28):
    SY = CH - ST_H
    w.rect(0, SY, CW, ST_H, fill=rgb("#F0F0F0"))
    w.text(summary, 6, SY, 12, h=ST_H)
    PB = (214, SY+4, 120, 16)
    w.rect(*PB, fill=rgb("#E6E6E6"), stroke=rgb("#BCBCBC"))
    w.rect(PB[0]+1, PB[1]+1, 118*percent/100, 14, fill=rgb("#06B025"))
    w.text(f"{percent}%", 340, SY, 12, h=ST_H)
    w.rect(374, SY+4, 1, ST_H-8, fill=rgb("#A0A0A0"))
    w.text(status, 380, SY, 12, h=ST_H)
    boxes = {"summary": (2, SY+1, 206, ST_H-2), "prg": (PB[0]-2, SY+1, 154, ST_H-2), "status": (376, SY+1, 560, ST_H-2)}
    if undo:
        uw = w.tw(undo, 12)
        ux = CW - 12 - uw
        end = w.text(undo, ux, SY, 12, color=rgb("#0066CC"), h=ST_H)
        w.line(ux, SY+18.5, end, SY+18.5, rgb("#0066CC"))
        boxes["undo"] = (ux-4, SY+1, uw+10, ST_H-2)
    return boxes


def cursor_arrow(w, x, y):
    cr = w.cr
    pts = [(0, 0), (0, 17), (4, 13), (7, 20), (9.5, 19), (6.5, 12), (12, 12)]
    cr.move_to(x, y)
    for px, py in pts[1:]: cr.line_to(x+px, y+py)
    cr.close_path(); cr.set_source_rgb(1, 1, 1); cr.fill_preserve(); cr.set_source_rgb(0, 0, 0); cr.set_line_width(1); cr.stroke()
    # 옮기기 표시 (작은 네모)
    w.rect(x+10, y+20, 14, 11, fill=(1, 1, 1), stroke=(0, 0, 0))
    w.rect(x+13, y+23, 8, 5, stroke=rgb("#808080"))


def main_scene(path):
    w = Win(CW, CH, "21 칸반 보드")
    tb = toolbar(w)
    pos = board(w, ITEMS, selected_title="드래그 앤 드롭 이해하기")
    sb = statusbar(w, "카드를 끌어서 옮기거나, 빈 곳을 두 번 눌러 카드를 만드세요.")
    sel = pos["드래그 앤 드롭 이해하기"]
    ed = (tb["edit"][0], 6, tb["delete"][0]+tb["delete"][2]-tb["edit"][0], 27)
    for n, b in [(1, tb["new"]), (2, ed), (3, tb["search"]), (4, tb["tag"]), (5, tb["overdue"]), (6, tb["export"]),
                 (7, (COL_X[0], PANEL_Y, COL_W, HEAD_H)), (8, (sel[0]-3, sel[1]-3, CARD_W+6, CARD_H+6)),
                 (9, (COL_X[2], PANEL_Y+HEAD_H, COL_W, PANEL_H-HEAD_H)),
                 (10, sb["summary"]), (11, sb["prg"]), (12, sb["status"])]:
        w.label(n, b)
    w.save(path)


def card_scene(path):
    """카드 한 장을 1.5배로."""
    S = 1.5
    pad, right = 18, 46
    surf = cairo.ImageSurface(cairo.FORMAT_ARGB32, int((CARD_W+pad+right)*S), int((CARD_H+2*pad)*S))
    w = Win.__new__(Win)
    w.surf, w.cr, w.labels = surf, cairo.Context(surf), []
    w.cw = CARD_W+pad+right
    w.cr.scale(S, S)
    w.rect(0, 0, CARD_W+pad+right, CARD_H+2*pad, fill=rgb("#ECEFF4"))
    item = ITEMS[0]
    x, y = pad, pad
    draw_card(w, x, y, item)
    end = x + 14 + w.tw(item[1], 14, bold=True)
    info_end = x + 30 + w.tw(item[3][0][1], 12)
    chips_end = x + 12 + sum(w.tw("#"+t, 11.3) + 12 for t in item[5]) - 4
    w.label(1, (x-2, y-2, 10, CARD_H+4))
    for n, b in [(2, (x+11, y+7, end-x-6, 24)), (3, (x+11, y+31, info_end-x-6, 21)),
                 (4, (x+9, y+52, chips_end-x-6, 23)), (6, (x+157, y+77, 46, 19))]:
        w.label(n, b, anchor="right")
    w.label(5, (x+11, y+79, 146, 16))
    w.save(path)


def drag_scene(path):
    w = Win(CW, CH, "21 칸반 보드")
    toolbar(w)
    dragged = ITEMS[1]   # C# LINQ 복습 → 하는 중의 두 카드 사이로
    pos = board(w, ITEMS, selected_title=dragged[1])
    # 하는 중 칸: 첫 카드와 둘째 카드 사이에 파란 줄 → 둘째 카드부터 아래로 밀림
    px = COL_X[1] + 10
    y0 = PANEL_Y + HEAD_H + 6
    w.rect(COL_X[1], y0, COL_W, PANEL_H-HEAD_H-6, fill=rgb("#ECEFF4"))
    draw_card(w, px, y0, ITEMS[3])
    marker = (px, y0 + STEP, CARD_W, 4)
    w.rect(*marker, fill=rgb("#1E90FF"))
    draw_card(w, px, y0 + STEP + 12, ITEMS[4])
    mx, my = px + 150, y0 + STEP - 30
    cursor_arrow(w, mx, my)
    sb = statusbar(w, "카드를 끌어서 옮기거나, 빈 곳을 두 번 눌러 카드를 만드세요.")
    src = pos[dragged[1]]
    w.label(1, (src[0]-3, src[1]-3, CARD_W+6, CARD_H+6))
    w.label(2, (marker[0]-3, marker[1]-5, CARD_W+6, 14))
    w.label(3, (mx-6, my-6, 36, 44))
    w.label(4, (COL_X[1], PANEL_Y+HEAD_H, COL_W, PANEL_H-HEAD_H))
    w.save(path)


def menu_scene(path):
    w = Win(CW, CH, "21 칸반 보드")
    toolbar(w)
    target = "WinForms 21번 README 쓰기"
    pos = board(w, ITEMS, selected_title=target)
    statusbar(w, "카드를 끌어서 옮기거나, 빈 곳을 두 번 눌러 카드를 만드세요.")
    cx, cy = pos[target][0] + 180, pos[target][1] + 40
    items = [("수정", "Enter", True), ("복제", "Ctrl+D", False), None, ("옮기기", "▶", False), None, ("삭제", "Delete", False)]
    mw = 200
    mh = sum(6 if it is None else 26 for it in items) + 6
    w.shadow(cx, cy, mw, mh)
    w.rect(cx, cy, mw, mh, fill=rgb("#F2F2F2"), stroke=rgb("#CCCCCC"))
    iy = cy + 3; boxes = []
    for it in items:
        if it is None:
            w.rect(cx+30, iy+2, mw-34, 1, fill=rgb("#D7D7D7")); iy += 6; boxes.append(None); continue
        label, key, bold = it
        b = (cx+3, iy, mw-6, 26)
        if label == "옮기기": w.rect(*b, fill=rgb("#CCE8FF"), stroke=rgb("#99D1FF"))
        col = rgb("#DC143C") if label == "삭제" else (0, 0, 0)
        w.text(label, cx+32, iy, 13.3, color=col, bold=bold, h=26)
        if key == "▶": w.text("▶", cx, iy, 9, font=SYM, align="right", w=mw-12, h=26)
        else: w.text(key, cx, iy, 12, color=col, align="right", w=mw-22, h=26)
        boxes.append(b); iy += 26
    # 하위 메뉴
    sx, sy = cx + mw - 4, boxes[3][1] - 3
    sub = [("할 일", True), ("하는 중", False), ("완료", False)]
    sh = len(sub)*26 + 6
    w.shadow(sx, sy, 150, sh)
    w.rect(sx, sy, 150, sh, fill=rgb("#F2F2F2"), stroke=rgb("#CCCCCC"))
    sub_boxes = []
    for i, (label, checked) in enumerate(sub):
        b = (sx+3, sy+3+i*26, 144, 26)
        if label == "하는 중": w.rect(*b, fill=rgb("#CCE8FF"), stroke=rgb("#99D1FF"))
        if checked:
            w.rect(sx+5, b[1]+3, 20, 20, fill=rgb("#CCE8FF"), stroke=rgb("#99D1FF"))
            icon(w, "check", sx+9, b[1]+6, rgb("#A0A0A0"))
        w.text(label, sx+32, b[1], 13.3, color=rgb("#A0A0A0") if checked else (0, 0, 0), h=26)
        sub_boxes.append(b)
    for n, b in [(1, boxes[0]), (2, boxes[1]), (3, boxes[3]), (4, boxes[5]), (5, sub_boxes[0])]:
        w.label(n, b)
    w.save(path)


def filter_scene(path):
    w = Win(CW, CH, "21 칸반 보드")
    tb = toolbar(w, search="공부")
    full = [it for it in ITEMS if it[1] != "운동 30분"]   # 방금 지운 카드
    shown = [it for it in full if "공부" in it[5]]
    counts = [f"{NAMES[i]}  ·  {sum(1 for it in shown if it[0] == i)} / {sum(1 for it in full if it[0] == i)}" for i in range(3)]
    board(w, shown, counts=counts)
    sb = statusbar(w, "카드를 지웠어요. 오른쪽 아래 링크나 Ctrl+Z로 되돌릴 수 있어요.", undo="↶ '운동 30분' 되돌리기",
                   summary="전체 6 · 완료 2 · 마감 지남 1", percent=33)
    for n, b in [(1, tb["search"]), (2, (COL_X[0], PANEL_Y, COL_W, HEAD_H)), (3, (COL_X[1], PANEL_Y, COL_W, HEAD_H)), (4, sb["undo"])]:
        w.label(n, b)
    w.save(path)


def dialog_scene(path):
    w = Win(448, 530, "카드 수정", caption="close")
    def caption(t, y): w.text(t, 18, y, 13.3, h=19)
    def textbox(x, y, ww, h, text="", placeholder=""):
        w.rect(x, y, ww, h, fill=(1, 1, 1), stroke=rgb("#7A7A7A"))
        if text: w.text(text, x+4, y+3, 13.3, h=19)
        elif placeholder: w.text(placeholder, x+4, y+3, 13.3, color=rgb("#8C8C8C"), h=19)
        return (x, y, ww, h)
    def combo(x, y, ww, text):
        g = cairo.LinearGradient(0, y, 0, y+25); g.add_color_stop_rgb(0, .94, .94, .94); g.add_color_stop_rgb(1, .898, .898, .898)
        w.cr.set_source(g); w.cr.rectangle(x, y, ww, 25); w.cr.fill(); w.rect(x, y, ww, 25, stroke=rgb("#ACACAC"))
        w.text(text, x+6, y, 13.3, h=25)
        ax, ay = x+ww-13, y+12.5
        w.cr.set_source_rgb(*rgb("#404040")); w.cr.set_line_width(1.2)
        w.cr.move_to(ax-4, ay-2); w.cr.line_to(ax, ay+2); w.cr.line_to(ax+4, ay-2); w.cr.stroke()
        return (x, y, ww, 25)
    def checkbox(x, y, checked):
        w.rect(x, y, 13, 13, fill=(1, 1, 1), stroke=rgb("#333333"))
        if checked:
            w.cr.set_source_rgb(0, 0, 0); w.cr.set_line_width(1.6)
            w.cr.move_to(x+3, y+6.5); w.cr.line_to(x+5.5, y+9.5); w.cr.line_to(x+10, y+3.5); w.cr.stroke()
    caption("제목", 20); t1 = textbox(100, 16, 330, 25, "WinForms 21번 README 쓰기")
    caption("메모", 56); t2 = textbox(100, 52, 330, 70, "화면 그림은 기존 캡처와 같은 모양으로")
    caption("중요도", 138); c1 = combo(100, 134, 110, "높음")
    w.text("칸", 236, 138, 13.3, h=19); c2 = combo(270, 134, 160, "할 일")
    checkbox(19, 179, True); w.text("마감일", 38, 174, 13.3, h=23)
    d = (100, 172, 220, 25)
    w.rect(*d, fill=(1, 1, 1), stroke=rgb("#7A7A7A")); w.text("2026년 12월 17일 목요일", 104, 172, 13.3, h=25)
    w.rect(d[0]+d[2]-22, d[1]+1, 21, 23, fill=(1, 1, 1))
    w.cr.set_source_rgb(*rgb("#404040")); w.cr.set_line_width(1.2)
    w.cr.move_to(d[0]+d[2]-15, 183); w.cr.line_to(d[0]+d[2]-11, 187); w.cr.line_to(d[0]+d[2]-7, 183); w.cr.stroke()
    caption("태그", 214); t3 = textbox(100, 210, 330, 25, "공부, 깃허브")
    w.groupbox(18, 250, 412, 220, "체크리스트")
    clb = (30, 278, 286, 140)
    w.rect(*clb, fill=(1, 1, 1), stroke=rgb("#828790"))
    rows = [("화면 그림", True), ("번호 표", False), ("기능 흐름", False)]
    for i, (t, chk) in enumerate(rows):
        ry = clb[1] + 2 + i*21
        if i == 1: w.rect(clb[0]+1, ry, clb[2]-2, 21, fill=rgb("#0078D7"))
        checkbox(clb[0]+4, ry+4, chk)
        w.text(t, clb[0]+22, ry, 13.3, color=(1, 1, 1) if i == 1 else (0, 0, 0), h=21)
    b_up = w.button(324, 278, 94, 30, "▲ 위로"); b_dn = w.button(324, 314, 94, 30, "▼ 아래로"); b_rm = w.button(324, 350, 94, 30, "삭제")
    t4 = textbox(30, 428, 286, 25, placeholder="할 일을 적고 Enter"); b_add = w.button(324, 425, 94, 30, "추가")
    ok = w.button(238, 484, 94, 32, "저장"); cancel = w.button(336, 484, 94, 32, "취소")
    for n, b in [(1, t1), (2, t2), (3, c1), (4, c2), (5, (16, 170, 306, 29)), (6, t3), (7, clb),
                 (8, (b_up[0], b_up[1], 94, b_rm[1]+30-b_up[1])), (9, (t4[0], b_add[1], b_add[0]+94-t4[0], 30)), (10, ok), (11, cancel)]:
        w.label(n, b)
    w.save(path)


if __name__ == "__main__":
    out = sys.argv[1]
    main_scene(f"{out}/21-kanban.png")
    card_scene(f"{out}/21-card.png")
    drag_scene(f"{out}/21-kanban-drag.png")
    menu_scene(f"{out}/21-kanban-menu.png")
    filter_scene(f"{out}/21-kanban-filter.png")
    dialog_scene(f"{out}/21-edit-dialog.png")
