-- 25 영화관 좌석 예매: DB · 계정 · 테이블 · 예시 상영표
-- 직접 실행하지 말고 python make_setup.py 가 만든 sql/setup_ready.sql 을 Workbench에서 실행하세요.
-- (바꿀_비밀번호 자리에 새 비밀번호가 들어간 파일이에요)

CREATE DATABASE IF NOT EXISTS cinema DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
CREATE USER IF NOT EXISTS 'cinema'@'localhost' IDENTIFIED BY '바꿀_비밀번호';
CREATE USER IF NOT EXISTS 'cinema'@'127.0.0.1' IDENTIFIED BY '바꿀_비밀번호';
ALTER USER 'cinema'@'localhost' IDENTIFIED BY '바꿀_비밀번호';
ALTER USER 'cinema'@'127.0.0.1' IDENTIFIED BY '바꿀_비밀번호';
GRANT SELECT, INSERT, UPDATE, DELETE ON cinema.* TO 'cinema'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON cinema.* TO 'cinema'@'127.0.0.1';

USE cinema;

CREATE TABLE IF NOT EXISTS halls (
  id     INT PRIMARY KEY,
  name   VARCHAR(20) NOT NULL,
  rows_n INT NOT NULL,                  -- 앞뒤 줄 수 (A, B, C …)
  cols_n INT NOT NULL,                  -- 한 줄의 좌석 수
  CHECK (rows_n BETWEEN 1 AND 26), CHECK (cols_n BETWEEN 1 AND 99)
);

-- 상영표. 날마다 같은 시간에 상영하므로 날짜는 없다 (날짜는 예매할 때 정해짐)
CREATE TABLE IF NOT EXISTS shows (
  id         INT PRIMARY KEY,
  title      VARCHAR(50) NOT NULL,
  rating     VARCHAR(10) NOT NULL,      -- 전체 / 12세 / 15세
  minutes    INT  NOT NULL,             -- 상영 시간(분)
  hall_id    INT  NOT NULL,
  start_time TIME NOT NULL,
  UNIQUE KEY uq_hall_time (hall_id, start_time),
  FOREIGN KEY (hall_id) REFERENCES halls(id)
);

CREATE TABLE IF NOT EXISTS bookings (
  id         INT AUTO_INCREMENT PRIMARY KEY,
  show_id    INT  NOT NULL,
  show_date  DATE NOT NULL,
  adults     INT  NOT NULL,
  teens      INT  NOT NULL,
  total      INT  NOT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (show_id) REFERENCES shows(id)
);

-- 잡혔거나 팔린 좌석만 한 줄씩 있다. 줄이 없으면 빈 좌석.
-- ★ PRIMARY KEY가 (상영, 날짜, 좌석)이라 같은 좌석은 두 줄이 될 수 없다 = 두 번 팔릴 수 없다
CREATE TABLE IF NOT EXISTS seats (
  show_id    INT        NOT NULL,
  show_date  DATE       NOT NULL,
  seat       VARCHAR(3) NOT NULL,       -- C7
  holder     CHAR(36)   NULL,           -- 잡아 둔 창의 번호(GUID). 팔리면 NULL
  held_until DATETIME   NULL,           -- 이 시각까지 잡아 둠. 팔리면 NULL
  booking_id INT        NULL,           -- 팔리면 예매 번호
  PRIMARY KEY (show_id, show_date, seat),
  FOREIGN KEY (show_id)    REFERENCES shows(id),
  FOREIGN KEY (booking_id) REFERENCES bookings(id) ON DELETE CASCADE
);

INSERT IGNORE INTO halls (id, name, rows_n, cols_n) VALUES (1, '1관', 8, 14), (2, '2관', 6, 10);
INSERT IGNORE INTO shows (id, title, rating, minutes, hall_id, start_time) VALUES
  (1, '별빛 정거장',     '전체', 105, 1, '10:00'),
  (2, '마지막 등대지기', '12세', 118, 1, '13:00'),
  (3, '별빛 정거장',     '전체', 105, 1, '16:30'),
  (4, '심야 추격',       '15세', 124, 1, '20:00'),
  (5, '고양이 탐정단',   '전체',  92, 2, '11:00'),
  (6, '심야 추격',       '15세', 124, 2, '14:00'),
  (7, '고양이 탐정단',   '전체',  92, 2, '17:30'),
  (8, '마지막 등대지기', '12세', 118, 2, '21:00');
