-- 24 카페 주문 시스템: DB · 계정 · 테이블 · 예시 메뉴
-- 직접 실행하지 말고 python make_setup.py 가 만든 sql/setup_ready.sql 을 Workbench에서 실행하세요.
-- (바꿀_비밀번호 자리에 새 비밀번호가 들어간 파일이에요)

CREATE DATABASE IF NOT EXISTS cafe DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
CREATE USER IF NOT EXISTS 'cafe'@'localhost' IDENTIFIED BY '바꿀_비밀번호';
CREATE USER IF NOT EXISTS 'cafe'@'127.0.0.1' IDENTIFIED BY '바꿀_비밀번호';
ALTER USER 'cafe'@'localhost' IDENTIFIED BY '바꿀_비밀번호';
ALTER USER 'cafe'@'127.0.0.1' IDENTIFIED BY '바꿀_비밀번호';
GRANT SELECT, INSERT, UPDATE, DELETE ON cafe.* TO 'cafe'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON cafe.* TO 'cafe'@'127.0.0.1';

USE cafe;

CREATE TABLE IF NOT EXISTS menu (
  id          INT AUTO_INCREMENT PRIMARY KEY,
  category    VARCHAR(10)  NOT NULL,            -- 커피 / 음료 / 디저트
  name        VARCHAR(30)  NOT NULL UNIQUE,
  price       INT          NOT NULL,
  stock       INT          NOT NULL DEFAULT 0,  -- 남은 수량. 0이면 키오스크에 품절
  sold_out    TINYINT(1)   NOT NULL DEFAULT 0,  -- 관리자가 일부러 끈 품절
  has_options TINYINT(1)   NOT NULL DEFAULT 0,  -- 사이즈 · 샷 추가를 고를 수 있나 (커피만)
  sort_no     INT          NOT NULL DEFAULT 0,
  CHECK (price >= 0), CHECK (stock >= 0)
);

CREATE TABLE IF NOT EXISTS orders (
  id          INT AUTO_INCREMENT PRIMARY KEY,
  order_date  DATE        NOT NULL,             -- 주문번호는 날마다 1번부터
  order_no    INT         NOT NULL,
  status      VARCHAR(10) NOT NULL DEFAULT 'new',   -- new → cooking → done → picked
  total       INT         NOT NULL,
  created_at  DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at  DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_day_no (order_date, order_no),
  KEY ix_status (status)
);

-- 이름과 금액은 주문할 때 값으로 복사해 둔다 (나중에 메뉴 가격이 바뀌어도 지난 주문은 그대로)
CREATE TABLE IF NOT EXISTS order_items (
  id          INT AUTO_INCREMENT PRIMARY KEY,
  order_id    INT         NOT NULL,
  menu_id     INT         NOT NULL,
  name        VARCHAR(30) NOT NULL,
  size        CHAR(1)     NULL,                 -- R / L, 옵션 없는 메뉴는 NULL
  shots       INT         NOT NULL DEFAULT 0,
  qty         INT         NOT NULL,
  line_total  INT         NOT NULL,
  FOREIGN KEY (order_id) REFERENCES orders(id) ON DELETE CASCADE,
  FOREIGN KEY (menu_id)  REFERENCES menu(id)
);

INSERT IGNORE INTO menu (category, name, price, stock, has_options, sort_no) VALUES
  ('커피', '아메리카노',     3000, 80, 1, 1),
  ('커피', '카페라테',       3500, 50, 1, 2),
  ('커피', '바닐라라테',     4000, 40, 1, 3),
  ('커피', '카푸치노',       3500, 30, 1, 4),
  ('커피', '콜드브루',       4000, 25, 1, 5),
  ('음료', '아이스티',       3000, 40, 0, 1),
  ('음료', '레몬에이드',     4000, 30, 0, 2),
  ('음료', '딸기라테',       4500, 20, 0, 3),
  ('음료', '핫초코',         3500, 30, 0, 4),
  ('디저트', '치즈케이크',   5000, 12, 0, 1),
  ('디저트', '크루아상',     3500, 15, 0, 2),
  ('디저트', '마카롱',       2500, 24, 0, 3);
