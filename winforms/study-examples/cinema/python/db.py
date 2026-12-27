"""DB 연결. 접속 정보는 cinema/config.json 에서 읽는다 (깃허브에 안 올라가는 파일)."""
import json
from pathlib import Path

import pymysql
import pymysql.cursors

ROOT = Path(__file__).resolve().parent.parent
CONFIG_PATH = ROOT / "config.json"


def load_config(path=None):
    path = Path(path) if path else CONFIG_PATH
    if not path.exists():
        raise FileNotFoundError(f"{path} 가 없어요. python make_setup.py 를 먼저 실행하세요.")
    return json.loads(path.read_text(encoding="utf-8"))


def connect(cfg=None):
    c = (cfg or load_config())["mysql"]
    # DictCursor: 한 줄을 {"title": "별빛 정거장", ...} 딕셔너리로 받는다
    return pymysql.connect(host=c["host"], port=c.get("port", 3306), user=c["user"], password=c["password"],
                           database=c["database"], charset="utf8mb4", cursorclass=pymysql.cursors.DictCursor,
                           autocommit=False)
