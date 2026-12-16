"""기존 캡처(11~16번)와 같은 모양으로 Windows 11 창을 그리는 공통 도구."""
import math
import cairocffi as cairo

KR = "Noto Sans CJK KR"
SYM = "DejaVu Sans"
MONO = "DejaVu Sans Mono"
CRIMSON = (220/255, 20/255, 60/255)
OX, OY = 8, 31          # 캡처에서 클라이언트 영역이 시작하는 곳 (왼쪽 테두리, 제목 표시줄)


def rgb(h):
    return tuple(int(h[i:i+2], 16)/255 for i in (1, 3, 5))


class Win:
    def __init__(self, cw, ch, title, caption="full"):
        self.cw, self.ch = cw, ch
        self.W, self.H = cw + 16, ch + OY + 8
        self.surf = cairo.ImageSurface(cairo.FORMAT_ARGB32, self.W, self.H)
        self.cr = cairo.Context(self.surf)
        self.labels = []
        self.rect(0, 0, self.W, self.H, fill=rgb("#161616"))
        self.title_bar(title, caption)
        self.cr.translate(OX, OY)
        self.rect(0, 0, cw, ch, fill=rgb("#F0F0F0"))

    # ---- 기본 도형 ----
    def rect(self, x, y, w, h, fill=None, stroke=None, lw=1):
        cr = self.cr
        if fill: cr.set_source_rgb(*fill); cr.rectangle(x, y, w, h); cr.fill()
        if stroke: cr.set_source_rgb(*stroke); cr.set_line_width(lw); cr.rectangle(x+lw/2, y+lw/2, w-lw, h-lw); cr.stroke()

    def line(self, x1, y1, x2, y2, col=(0, 0, 0), lw=1):
        cr = self.cr
        cr.set_source_rgb(*col); cr.set_line_width(lw); cr.move_to(x1, y1); cr.line_to(x2, y2); cr.stroke()

    def font(self, size, font=KR, bold=False):
        self.cr.select_font_face(font, cairo.FONT_SLANT_NORMAL, cairo.FONT_WEIGHT_BOLD if bold else cairo.FONT_WEIGHT_NORMAL)
        self.cr.set_font_size(size)

    def tw(self, s, size, font=KR, bold=False):
        self.font(size, font, bold); return self.cr.text_extents(s)[4]

    def text(self, s, x, y, size, color=(0, 0, 0), font=KR, bold=False, align="left", w=0, h=0):
        cr = self.cr
        self.font(size, font, bold)
        xa = cr.text_extents(s)[4]
        asc, desc = cr.font_extents()[:2]
        if align == "center": x = x + (w - xa)/2
        elif align == "right": x = x + w - xa
        ty = y + (h - (asc+desc))/2 + asc if h else y
        cr.set_source_rgb(*color); cr.move_to(x, ty); cr.show_text(s)
        return x + xa

    # ---- 창 부품 ----
    def title_bar(self, title, caption):
        cr = self.cr
        self.rect(OX, 0, self.cw, OY, fill=(1, 1, 1))
        tx = OX + 12
        if caption == "full":   # 폼 아이콘
            for dx, dy in ((0, 0), (5, 0), (0, 5), (5, 5)):
                self.rect(OX+10+dx, 11+dy, 4, 4, fill=rgb("#8A8A8A") if (dx, dy) == (5, 0) else rgb("#3C3C3C"))
            tx = OX + 30
        self.text(title, tx, 0, 12, h=OY)
        right = OX + self.cw
        if caption == "full":
            bx = right - 46*3
            self.line(bx+18, 15.5, bx+28, 15.5)
            cr.set_source_rgb(0, 0, 0); cr.set_line_width(1); cr.rectangle(bx+46+18.5, 10.5, 9, 9); cr.stroke()
        bx = right - 46
        self.line(bx+18, 10, bx+28, 20); self.line(bx+28, 10, bx+18, 20)

    def button(self, x, y, w, h, label, default=False, enabled=True, size=13.3):
        self.rect(x, y, w, h, fill=rgb("#E1E1E1"), stroke=rgb("#0078D7") if default else rgb("#ADADAD"))
        if default:
            self.rect(x+1, y+1, w-2, h-2, stroke=rgb("#0078D7"))
        self.text(label, x, y, size, color=(0, 0, 0) if enabled else rgb("#A0A0A0"), align="center", w=w, h=h)
        return (x, y, w, h)

    def gradient_bar(self, y, h, top=(1, 1, 1), bottom=(.945, .945, .945)):
        g = cairo.LinearGradient(0, y, 0, y+h); g.add_color_stop_rgb(0, *top); g.add_color_stop_rgb(1, *bottom)
        self.cr.set_source(g); self.cr.rectangle(0, y, self.cw, h); self.cr.fill()

    def groupbox(self, x, y, w, h, title):
        cr = self.cr
        cr.set_source_rgb(*rgb("#DCDCDC")); cr.set_line_width(1)
        tx = x + 8; t_w = self.tw(title, 13.3)
        cr.move_to(tx-2, y+9.5); cr.line_to(x+0.5, y+9.5); cr.line_to(x+0.5, y+h-0.5); cr.line_to(x+w-0.5, y+h-0.5)
        cr.line_to(x+w-0.5, y+9.5); cr.line_to(tx+t_w+2, y+9.5); cr.stroke()
        self.text(title, tx, y, 13.3, h=19)

    def shadow(self, x, y, w, h, spread=6):
        cr = self.cr
        for i in range(spread, 0, -1):
            cr.set_source_rgba(0, 0, 0, 0.035)
            cr.rectangle(x - i + 3, y - i + 4, w + 2*i - 3, h + 2*i - 3); cr.fill()

    def question_icon(self, cx, cy, r=16):
        cr = self.cr
        cr.arc(cx, cy, r, 0, 2*math.pi); cr.set_source_rgb(*rgb("#1D6FD6")); cr.fill()
        self.text("?", cx - r, cy - r, r*1.4, color=(1, 1, 1), font=SYM, bold=True, align="center", w=2*r, h=2*r)

    # ---- 번호 이름표 ----
    def label(self, n, box, anchor="corner"):
        self.labels.append((n, box, anchor))

    def save(self, path):
        cr = self.cr
        cr.set_line_width(3)
        for _, (x, y, w, h), _ in self.labels:
            cr.set_source_rgb(*CRIMSON); cr.rectangle(x+1.5, y+1.5, w-3, h-3); cr.stroke()
        for n, (x, y, w, h), anchor in self.labels:
            cx, cy = (x+1, y+1) if anchor == "corner" else (x+w+13, y+h/2)   # "right" = 상자 오른쪽 바깥
            cr.arc(cx, cy, 10.5, 0, 2*math.pi); cr.set_source_rgb(.2, .05, .06); cr.fill()
            cr.arc(cx, cy, 9.5, 0, 2*math.pi); cr.set_source_rgb(*CRIMSON); cr.fill()
            self.text(str(n), cx-10, cy-10, 11 if n < 10 else 10, color=(1, 1, 1), bold=True, align="center", w=20, h=20)
        self.surf.write_to_png(path)


def message_box(path, title, lines, buttons, default=0, icon=None, labels=None, width=None):
    """MessageBox.Show 창. buttons = ["예", "아니요", "취소"]. labels = [(번호, "button:0" / "text")]."""
    probe = Win(10, 10, "")
    text_w = max(probe.tw(l, 12) for l in lines)
    icon_w = 46 if icon else 0
    bw, bh, gap = 88, 26, 8
    cw = width or max(int(24 + icon_w + text_w + 30), len(buttons)*(bw+gap) + 24, 220)
    body_h = max(len(lines) * 20 + 50, 80 if icon else 60)
    ch = body_h + 50
    win = Win(cw, ch, title, caption="close")
    win.rect(0, 0, cw, body_h, fill=(1, 1, 1))
    if icon == "question":
        win.question_icon(24 + 16, 26 + 16)
    ty = 26 + (16 - len(lines)*10 + 10 if icon and len(lines) == 1 else 0)
    text_box = (24 + icon_w - 4, ty - 4, int(text_w) + 10, len(lines)*20 + 8)
    for i, l in enumerate(lines):
        win.text(l, 24 + icon_w, ty + i*20, 12, h=20)
    boxes = []
    x = cw - 12 - len(buttons)*(bw+gap) + gap
    for i, b in enumerate(buttons):
        boxes.append(win.button(x, body_h + 12, bw, bh, b, default=(i == default), size=12))
        x += bw + gap
    for n, what in labels or []:
        win.label(n, text_box if what == "text" else boxes[int(what.split(":")[1])])
    win.save(path)
