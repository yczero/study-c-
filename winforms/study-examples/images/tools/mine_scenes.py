"""19 지뢰찾기 화면 그림들: 메인, 진 화면, 이긴 화면, 최고 기록 창."""
import random, sys, math
from collections import deque
from winui import Win, rgb, MONO, message_box

ROWS, COLS, MINES = 9, 9, 10
CW, CH = 380, 400
TS_H, TOP_H, ST_H = 36, 64, 24
CELL, MARGIN = 28, 12
BOARD_Y = TS_H + TOP_H
LEFT = (CW - COLS*CELL)//2
NUM = {1: "#0000FF", 2: "#008000", 3: "#FF0000", 4: "#000080", 5: "#800000", 6: "#008080", 7: "#000000", 8: "#808080"}


def neighbors(p):
    for dr in (-1, 0, 1):
        for dc in (-1, 0, 1):
            n = (p[0]+dr, p[1]+dc)
            if (dr or dc) and 0 <= n[0] < ROWS and 0 <= n[1] < COLS: yield n


def make_board(seed, first):
    rnd = random.Random(seed)
    cand = [(r, c) for r in range(ROWS) for c in range(COLS) if abs(r-first[0]) > 1 or abs(c-first[1]) > 1]
    rnd.shuffle(cand)
    mines = set(cand[:MINES])
    adj = {(r, c): sum(n in mines for n in neighbors((r, c))) for r in range(ROWS) for c in range(COLS)}
    return mines, adj


def open_from(start, mines, adj, opened, flags=()):
    q = deque([start])
    while q:
        p = q.popleft()
        if p in opened or p in flags: continue
        opened.add(p)
        if adj[p] == 0:
            q.extend(n for n in neighbors(p) if n not in opened)


FIRST = (6, 2)
for seed in range(1, 500):
    mines, adj = make_board(seed, FIRST)
    opened = set(); open_from(FIRST, mines, adj, opened)
    border_mines = [m for m in mines if any(n in opened for n in neighbors(m))]
    if 32 <= len(opened) <= 44 and len(border_mines) >= 3:
        break
FLAGS = sorted(border_mines)[:2]
hidden0 = [(r, c) for r in range(ROWS) for c in range(COLS) if (r, c) not in opened and (r, c) not in FLAGS]
QUESTION = next(p for p in sorted(hidden0, key=lambda p: (-p[1], p[0])) if p not in mines and p[0] >= 4)


def draw_face(w, box, kind):
    cr = w.cr
    fx, fy = box[0]+box[2]/2, box[1]+box[3]/2
    cr.set_source_rgb(0, 0, 0); cr.set_line_width(1.6)
    cr.arc(fx, fy, 11, 0, 2*math.pi); cr.stroke()
    if kind == "smile":
        cr.arc(fx-4, fy-3, 1.6, 0, 2*math.pi); cr.fill(); cr.arc(fx+4, fy-3, 1.6, 0, 2*math.pi); cr.fill()
        cr.arc(fx, fy+1, 6, 0.5, 2.64); cr.stroke()
    elif kind == "cool":
        cr.rectangle(fx-8, fy-5, 6.5, 4); cr.fill(); cr.rectangle(fx+1.5, fy-5, 6.5, 4); cr.fill()
        w.line(fx-8, fy-4.5, fx+8, fy-4.5, lw=1.4)
        cr.arc(fx, fy+1, 6, 0.5, 2.64); cr.stroke()
    else:  # dead
        for ex in (-4.5, 4.5):
            w.line(fx+ex-2.2, fy-5.2, fx+ex+2.2, fy-0.8, lw=1.4); w.line(fx+ex+2.2, fy-5.2, fx+ex-2.2, fy-0.8, lw=1.4)
        cr.set_source_rgb(0, 0, 0); cr.set_line_width(1.6)
        cr.arc(fx, fy+5, 3.2, 0, 2*math.pi); cr.stroke()


def draw_flag(w, x, y):
    cr = w.cr
    cr.set_source_rgb(1, 0, 0); cr.set_line_width(1.6)
    cr.move_to(x+10.5, y+7); cr.line_to(x+10.5, y+21); cr.stroke()
    cr.move_to(x+11, y+7); cr.line_to(x+19, y+10.5); cr.line_to(x+11, y+14); cr.close_path(); cr.fill()
    cr.move_to(x+7, y+21.2); cr.line_to(x+15, y+21.2); cr.stroke()


def cell_xy(p): return LEFT + p[1]*CELL, BOARD_Y + MARGIN + p[0]*CELL
def cbox(p):
    x, y = cell_xy(p); return (x, y, CELL, CELL)


def scene(state, path):
    opened_s = set(opened)
    flags = list(FLAGS)
    exploded = wrong = None
    face, secs, status, best = "smile", 37, f"깃발 {len(FLAGS)}개 · 남은 지뢰 {MINES-len(FLAGS)}개", "최고 기록 41초"
    if state == "lose":
        # 숫자 칸 옆 덮인 칸을 열었다가 지뢰를 밟음 + 지뢰 아닌 곳에 깃발 하나
        wrong = next(p for p in sorted(hidden0) if p not in mines and p != QUESTION and any(n in opened for n in neighbors(p)))
        flags.append(wrong)
        exploded = next(m for m in sorted(border_mines) if m not in flags)
        face, secs, status = "dead", 52, "펑! 지뢰를 밟았어요. 얼굴을 누르면 다시 시작해요."
    elif state == "win":
        for r in range(ROWS):
            for c in range(COLS):
                if (r, c) not in mines: opened_s.add((r, c))
        face, secs, status = "cool", 41, "성공! 41초 · 새 기록이에요!"

    w = Win(CW, CH, "19 지뢰찾기")
    # toolStrip1
    w.gradient_bar(0, TS_H)
    w.text("난이도", 12, 0, 13.3, h=TS_H)
    CB = (60, 5, 170, 26)
    import cairocffi as cairo
    g = cairo.LinearGradient(0, CB[1], 0, CB[1]+CB[3]); g.add_color_stop_rgb(0, .94, .94, .94); g.add_color_stop_rgb(1, .898, .898, .898)
    w.cr.set_source(g); w.cr.rectangle(*CB); w.cr.fill()
    w.rect(*CB, stroke=rgb("#ACACAC"))
    w.text("초급  9×9 · 지뢰 10", CB[0]+6, CB[1], 13.3, h=CB[3])
    ax, ay = CB[0]+CB[2]-14, CB[1]+CB[3]/2
    w.cr.set_source_rgb(*rgb("#404040")); w.cr.set_line_width(1.2)
    w.cr.move_to(ax-4, ay-2); w.cr.line_to(ax, ay+2); w.cr.line_to(ax+4, ay-2); w.cr.stroke()
    w.rect(240, 8, 1, 20, fill=rgb("#C8C8C8")); w.rect(241, 8, 1, 20, fill=(1, 1, 1))
    RB = (248, 6, 74, 24)
    w.text("최고 기록", RB[0], RB[1], 13.3, align="center", w=RB[2], h=RB[3])
    # pnlTop
    w.rect(0, TS_H, CW, TOP_H, fill=rgb("#F5F5F5"))
    mines_left = 0 if state == "win" else MINES - len(flags)
    LM = (MARGIN, TS_H+12, 80, 40); LT = (CW-MARGIN-80, TS_H+12, 80, 40)
    for box, s in ((LM, f"{mines_left:03d}"), (LT, f"{secs:03d}")):
        w.rect(*box, fill=(0, 0, 0))
        w.text(s, box[0], box[1], 26.6, color=(1, 0, 0), font=MONO, bold=True, align="center", w=box[2], h=box[3])
    FB = ((CW-46)//2, TS_H+10, 46, 44)
    w.rect(*FB, fill=rgb("#E1E1E1"), stroke=rgb("#ADADAD"))
    draw_face(w, FB, face)
    # pnlBoard
    w.rect(0, BOARD_Y, CW, CH-BOARD_Y-ST_H, fill=rgb("#E1E1E1"))
    for r in range(ROWS):
        for c in range(COLS):
            p = (r, c); x, y = cell_xy(p)
            mine = p in mines
            if p in opened_s and not mine:
                w.rect(x, y, CELL, CELL, fill=rgb("#FAFAFA"), stroke=rgb("#D2D2D2"))
                n = adj[p]
                if n: w.text(str(n), x, y, 14.6, color=rgb(NUM[n]), bold=True, align="center", w=CELL, h=CELL)
            elif state == "lose" and mine and p not in flags:
                back = rgb("#F05050") if p == exploded else rgb("#FAFAFA")
                w.rect(x, y, CELL, CELL, fill=back, stroke=rgb("#D2D2D2"))
                w.cr.set_source_rgb(0, 0, 0); w.cr.arc(x+CELL/2, y+CELL/2, 6.5, 0, 2*math.pi); w.cr.fill()
            elif state == "lose" and p in flags and not mine:
                w.rect(x, y, CELL, CELL, fill=rgb("#E1E1E1"), stroke=rgb("#ADADAD"))
                w.text("✕", x, y, 15, color=(1, 0, 0), font="DejaVu Sans", bold=True, align="center", w=CELL, h=CELL)
            else:
                w.rect(x, y, CELL, CELL, fill=rgb("#E1E1E1"), stroke=rgb("#ADADAD"))
                if p in flags or (state == "win" and mine):
                    draw_flag(w, x, y)
                elif p == QUESTION and state == "main":
                    w.text("?", x, y, 14.6, color=rgb("#00008B"), bold=True, align="center", w=CELL, h=CELL)
    # statusStrip1
    SY = CH - ST_H
    w.rect(0, SY, CW, ST_H, fill=rgb("#F0F0F0"))
    w.text(status, 6, SY, 12, h=ST_H)
    if state != "lose" or True:
        w.text(best, 0, SY, 12, align="right", w=CW-8, h=ST_H)
    STATUS = (2, SY+1, 262 if state != "main" else 210, ST_H-2)
    BEST = (CW-112, SY+1, 110, ST_H-2)

    if state == "main":
        hidden_pick = next(p for p in sorted(hidden0) if p not in mines and p != QUESTION and p[0] <= 2 and p[1] >= 5)
        num_pick = next(p for p in sorted(opened, key=lambda p: (p[0], -p[1])) if adj[p] >= 2)
        for n, b in [(1, CB), (2, RB), (3, LM), (4, FB), (5, LT), (6, (2, BOARD_Y+2, CW-4, CH-BOARD_Y-ST_H-4)),
                     (7, cbox(hidden_pick)), (8, cbox(num_pick)), (9, cbox(FLAGS[0])), (10, (2, SY+1, 210, ST_H-2)), (11, BEST)]:
            w.label(n, b)
    elif state == "lose":
        other = next(m for m in sorted(mines) if m not in flags and m != exploded and m[0] >= 3)
        for n, b in [(1, FB), (2, cbox(exploded)), (3, cbox(other)), (4, cbox(wrong)), (5, (2, SY+1, CW-4, ST_H-2))]:
            w.label(n, b)
    else:
        auto = next(m for m in sorted(mines) if m not in FLAGS and m[0] >= 3)
        for n, b in [(1, LM), (2, FB), (3, cbox(auto)), (4, (2, SY+1, 196, ST_H-2)), (5, BEST)]:
            w.label(n, b)
    w.save(path)


if __name__ == "__main__":
    out = sys.argv[1]
    scene("main", f"{out}/19-minesweeper.png")
    scene("lose", f"{out}/19-minesweeper-lose.png")
    scene("win", f"{out}/19-minesweeper-win.png")
    message_box(f"{out}/19-records.png", "최고 기록", ["초급    41초", "중급    -", "고급    -"], ["확인"], width=230)
    print("seed", seed)
