"""20 미니 그림판 화면 그림들: 메인, 파일 메뉴, 도형 미리 보기, 저장 확인 창."""
import sys, math
import cairocffi as cairo
from winui import Win, rgb, KR, SYM, message_box

CW, CH = 1020, 620
MENU_H, TS_H, ST_H, SIDE_W = 28, 36, 24, 190
SY0 = MENU_H + TS_H
PALETTE = ["#000000", "#696969", "#C0C0C0", "#FFFFFF", "#ED1C24", "#FF7F27", "#FFC90E", "#22B14C",
           "#00A2E8", "#3F48CC", "#A349A4", "#B97A57", "#FFAEC9", "#B5E61D", "#99D9EA", "#C8BFE7"]
CX, CY = SIDE_W + 12, SY0 + 12


def picture(w, with_pen_stroke):
    cr = w.cr
    w.rect(CX, CY, 800, 500, fill=(1, 1, 1))
    cr.save(); cr.rectangle(CX, CY, 800, 500); cr.clip(); cr.translate(CX, CY)
    def pen(col, lw):
        cr.set_source_rgb(*rgb(col)); cr.set_line_width(lw); cr.set_line_cap(cairo.LINE_CAP_ROUND); cr.set_line_join(cairo.LINE_JOIN_ROUND)
    cr.arc(670, 95, 48, 0, 2*math.pi); cr.set_source_rgb(*rgb("#FFC90E")); cr.fill()
    pen("#FF7F27", 5)
    for k in range(10):
        a = k*math.pi/5
        cr.move_to(670+math.cos(a)*62, 95+math.sin(a)*62); cr.line_to(670+math.cos(a)*82, 95+math.sin(a)*82)
    cr.stroke()
    pen("#99D9EA", 6)
    cr.move_to(110, 120)
    for cx_, r_ in ((135, 25), (180, 35), (228, 28), (262, 20)):
        cr.arc(cx_, 118, r_, math.pi, 2*math.pi)
    cr.line_to(110, 120); cr.stroke()
    cr.move_to(0, 400); cr.curve_to(200, 370, 450, 420, 800, 385); cr.line_to(800, 500); cr.line_to(0, 500); cr.close_path()
    cr.set_source_rgb(*rgb("#B5E61D")); cr.fill()
    pen("#22B14C", 4); cr.move_to(0, 400); cr.curve_to(200, 370, 450, 420, 800, 385); cr.stroke()
    cr.rectangle(300, 250, 170, 140); cr.set_source_rgb(*rgb("#FFAEC9")); cr.fill()
    pen("#000000", 4); cr.rectangle(300, 250, 170, 140); cr.stroke()
    pen("#ED1C24", 5); cr.move_to(285, 255); cr.line_to(385, 175); cr.line_to(485, 255); cr.stroke()
    pen("#000000", 4); cr.rectangle(365, 320, 40, 70); cr.stroke()
    cr.rectangle(320, 280, 34, 30); cr.set_source_rgb(*rgb("#99D9EA")); cr.fill(); pen("#000000", 3); cr.rectangle(320, 280, 34, 30); cr.stroke()
    cr.rectangle(585, 300, 26, 95); cr.set_source_rgb(*rgb("#B97A57")); cr.fill()
    cr.arc(598, 265, 55, 0, 2*math.pi); cr.set_source_rgb(*rgb("#22B14C")); cr.fill()
    if with_pen_stroke:
        pen("#ED1C24", 6)
        cr.move_to(120, 300); cr.curve_to(150, 250, 190, 340, 220, 290); cr.curve_to(240, 260, 250, 300, 262, 310); cr.stroke()
    cr.restore()


def cursor(w, mx, my):
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        w.line(mx+dx*3, my+dy*3, mx+dx*10, my+dy*10, (0, 0, 0), 1.2)


def scene(state, path):
    tool = "사각형" if state == "shape" else "펜"
    color = "#3F48CC" if state == "shape" else "#ED1C24"
    size = 6
    w = Win(CW, CH, "20 미니 그림판 - 제목 없음 *")
    cr = w.cr

    # menuStrip1
    w.gradient_bar(0, MENU_H, (.98, .98, .98), (.95, .95, .95))
    MF = (4, 2, 68, 24); ME = (72, 2, 68, 24)
    if state == "menu":
        w.rect(*MF, fill=rgb("#CCE8FF"), stroke=rgb("#99D1FF"))
    w.text("파일(F)", MF[0], MF[1], 13.3, align="center", w=MF[2], h=MF[3])
    w.text("편집(E)", ME[0], ME[1], 13.3, align="center", w=ME[2], h=ME[3])

    # toolStrip1
    TY = MENU_H
    w.gradient_bar(TY, TS_H)
    buttons = [("✏", "펜"), ("╱", "직선"), ("▭", "사각형"), ("◯", "원"), ("⌫", "지우개"), ("◪", "채우기"), None, ("↶", "실행 취소"), ("↷", "다시 실행")]
    x = 8; boxes = []
    for b in buttons:
        if b is None:
            w.rect(x+2, TY+8, 1, 20, fill=rgb("#C8C8C8")); w.rect(x+3, TY+8, 1, 20, fill=(1, 1, 1)); x += 6; boxes.append(None); continue
        sym, lab = b
        bw = int(w.tw(sym, 13.3, SYM) + 5 + w.tw(lab, 13.3) + 14)
        bb = (x, TY+5, bw, 26)
        if lab == tool:
            w.rect(*bb, fill=rgb("#CCE8FF"), stroke=rgb("#99D1FF"))
        nx = w.text(sym, x+7, bb[1], 13.3, font=SYM, h=bb[3])
        w.text(lab, nx+5, bb[1], 13.3, h=bb[3])
        boxes.append(bb); x += bw
    tools_box = (boxes[0][0], boxes[0][1], boxes[5][0]+boxes[5][2]-boxes[0][0], 26)
    undo_box = (boxes[7][0], boxes[7][1], boxes[8][0]+boxes[8][2]-boxes[7][0], 26)
    rect_btn = boxes[2]

    # pnlSide
    GC = (10, SY0+8, 170, 232)
    w.groupbox(*GC, "색")
    FP = (GC[0]+10, GC[1]+26, 150, 136)
    for i, c in enumerate(PALETTE):
        px, py = FP[0] + (i % 4)*34 + 2, FP[1] + (i // 4)*34 + 2
        w.rect(px, py, 30, 30, fill=rgb(c), stroke=rgb("#646464"))
    PC = (GC[0]+12, GC[1]+172, 46, 46)
    w.rect(*PC, fill=rgb(color), stroke=rgb("#646464"))
    BM = w.button(GC[0]+68, GC[1]+179, 90, 32, "다른 색…")
    GS = (10, SY0+250, 170, 84)
    w.groupbox(*GS, "굵기")
    TB = (GS[0]+6, GS[1]+26, 110, 45)
    ty = TB[1]+10
    w.rect(TB[0]+8, ty-2, TB[2]-16, 4, fill=rgb("#E7EAEA"), stroke=rgb("#D6D6D6"))
    for v in range(1, 41, 5):
        w.rect(round(TB[0]+12 + (v-1)/39*(TB[2]-24)), ty+14, 1, 4, fill=rgb("#C4C4C4"))
    thx = TB[0]+12 + (size-1)/39*(TB[2]-24)
    cr.set_source_rgb(*rgb("#007ACC"))
    cr.move_to(thx-5, ty-9); cr.line_to(thx+5, ty-9); cr.line_to(thx+5, ty+6); cr.line_to(thx, ty+11); cr.line_to(thx-5, ty+6); cr.close_path(); cr.fill()
    w.text(f"{size} px", GS[0]+116, GS[1]+32, 13.3, h=20)
    CF = (16, SY0+346, 121, 23)
    enabled = state == "shape"
    w.rect(CF[0]+1, CF[1]+5, 13, 13, fill=(1, 1, 1) if enabled else rgb("#F0F0F0"), stroke=rgb("#333333") if enabled else rgb("#BCBCBC"))
    w.text("도형 속 채우기", CF[0]+20, CF[1], 13.3, color=(0, 0, 0) if enabled else rgb("#A0A0A0"), h=CF[3])

    # pnlHost + picCanvas
    w.rect(SIDE_W, SY0, CW-SIDE_W, CH-SY0-ST_H, fill=rgb("#CDD2DC"))
    picture(w, with_pen_stroke=(state != "shape"))
    if state == "shape":
        # 미리 보기 사각형 (Paint 이벤트에서만 그림)
        sx, sy, ex, ey = 90, 150, 250, 330
        cr.set_source_rgb(*rgb(color)); cr.set_line_width(size); cr.set_line_join(cairo.LINE_JOIN_ROUND)
        cr.rectangle(CX+sx, CY+sy, ex-sx, ey-sy); cr.stroke()
        cursor(w, CX+ex, CY+ey)
        pos = f"{ex}, {ey}"
        preview_box = (CX+sx-8, CY+sy-8, ex-sx+16, ey-sy+16)
    else:
        cursor(w, CX+262, CY+310)
        pos = "262, 310"

    # statusStrip1
    SY = CH - ST_H
    w.rect(0, SY, CW, ST_H, fill=rgb("#F0F0F0"))
    w.text(pos, 6, SY, 12, h=ST_H)
    w.rect(96, SY+4, 1, ST_H-8, fill=rgb("#A0A0A0"))
    w.text("800 × 500", 102, SY, 12, h=ST_H)
    w.rect(196, SY+4, 1, ST_H-8, fill=rgb("#A0A0A0"))
    w.text("84,512개 점을 칠했어요.", 202, SY, 12, h=ST_H)
    POS = (2, SY+1, 92, ST_H-2)

    if state == "menu":
        items = [("새로 만들기(N)", "Ctrl+N"), ("열기(O)…", "Ctrl+O"), ("저장(S)", "Ctrl+S"),
                 ("다른 이름으로 저장(A)…", "Ctrl+Shift+S"), None, ("끝내기(X)", "")]
        mx, my, mw = MF[0], MENU_H - 2, 300
        mh = sum(6 if it is None else 28 for it in items) + 6
        w.shadow(mx, my, mw, mh)
        w.rect(mx, my, mw, mh, fill=rgb("#F2F2F2"), stroke=rgb("#CCCCCC"))
        iy = my + 3; item_boxes = []
        for it in items:
            if it is None:
                w.rect(mx+30, iy+2, mw-34, 1, fill=rgb("#D7D7D7")); iy += 6; item_boxes.append(None); continue
            label, key = it
            ib = (mx+3, iy, mw-6, 28)
            if label.startswith("저장"):
                w.rect(*ib, fill=rgb("#CCE8FF"), stroke=rgb("#99D1FF"))
            w.text(label, mx+34, iy, 13.3, h=28)
            if key: w.text(key, mx, iy, 13.3, align="right", w=mw-22, h=28)
            item_boxes.append(ib); iy += 28
        for n, i in ((1, 0), (2, 1), (3, 2), (4, 3), (5, 5)):
            w.label(n, item_boxes[i])
    elif state == "shape":
        w.label(1, rect_btn); w.label(2, CF); w.label(3, preview_box); w.label(4, POS)
    else:
        for n, b in [(1, MF), (2, ME), (3, tools_box), (4, undo_box), (5, FP), (6, PC), (7, BM), (8, TB), (9, CF),
                     (10, (CX-4, CY-4, 808, 508)), (11, POS), (12, (98, SY+1, 96, ST_H-2)), (13, (198, SY+1, 300, ST_H-2))]:
            w.label(n, b)
    w.save(path)


if __name__ == "__main__":
    out = sys.argv[1]
    scene("main", f"{out}/20-paint.png")
    scene("menu", f"{out}/20-paint-menu.png")
    scene("shape", f"{out}/20-paint-shape.png")
    message_box(f"{out}/20-paint-confirm.png", "미니 그림판", ["바뀐 그림을 저장할까요?"], ["예", "아니요", "취소"],
                default=0, icon="question", labels=[(1, "button:0"), (2, "button:1"), (3, "button:2")])
