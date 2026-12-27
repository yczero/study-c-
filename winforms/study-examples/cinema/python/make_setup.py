"""DB 준비 파일 만들기. root 비밀번호는 필요 없어요.

    .venv\\Scripts\\python make_setup.py

1. cinema 계정 비밀번호를 정한다
   - config.json 의 "password" 가 비어 있으면 무작위로 새로 만들고
   - 직접 적어 두었으면 그 값을 쓴다
2. config.json 과 sql/setup_ready.sql 에 같은 비밀번호를 적는다 (두 파일 모두 깃허브에 안 올라감)
3. 이제 MySQL Workbench(root로 들어가지는 연결)에서 sql/setup_ready.sql 을 열고 ⚡ 실행
"""
import json
import secrets

from db import CONFIG_PATH, ROOT


def main():
    example = json.loads((ROOT / "config.example.json").read_text(encoding="utf-8"))
    cfg = json.loads(CONFIG_PATH.read_text(encoding="utf-8")) if CONFIG_PATH.exists() else example
    password = cfg["mysql"].get("password") or secrets.token_urlsafe(16)   # 영문 · 숫자 · - _ 만 → SQL 따옴표 걱정 없음
    if "'" in password or "\\" in password:
        raise SystemExit("비밀번호에 ' 나 \\ 는 쓸 수 없어요. config.json 을 고쳐 주세요.")
    cfg["mysql"]["password"] = password
    CONFIG_PATH.write_text(json.dumps(cfg, ensure_ascii=False, indent=2), encoding="utf-8")

    template = (ROOT / "sql" / "mysql.sql").read_text(encoding="utf-8")
    ready = ROOT / "sql" / "setup_ready.sql"
    ready.write_text(template.replace("바꿀_비밀번호", password), encoding="utf-8")
    print(f"만들었어요:\n  {CONFIG_PATH}\n  {ready}\n이제 Workbench에서 setup_ready.sql 을 열고 ⚡ 실행하세요.")


if __name__ == "__main__":
    main()
