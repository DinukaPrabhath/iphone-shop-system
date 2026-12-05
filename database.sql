-- iPhone Shop System: database setup (MySQL / MariaDB, e.g. XAMPP)
-- Run once:  mysql -u root < database.sql

CREATE DATABASE IF NOT EXISTS iphone_shop_db
  CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE iphone_shop_db;

CREATE TABLE IF NOT EXISTS users (
  id       INT(11)      NOT NULL AUTO_INCREMENT,
  username VARCHAR(50)  NOT NULL,
  password VARCHAR(255) NOT NULL,   -- stores a PBKDF2 hash (plain text is upgraded on first login)
  role     VARCHAR(20)  NOT NULL,   -- admin | manager | cashier
  PRIMARY KEY (id),
  UNIQUE KEY uq_users_username (username)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS inventory (
  id          INT(11)       NOT NULL AUTO_INCREMENT,
  model_name  VARCHAR(100)  DEFAULT NULL,
  imei        VARCHAR(50)   DEFAULT NULL,
  colour      VARCHAR(30)   DEFAULT NULL,
  storage     VARCHAR(20)   DEFAULT NULL,
  price       DECIMAL(10,2) DEFAULT NULL,
  quantity    INT(11)       DEFAULT NULL,
  phone_image LONGBLOB      DEFAULT NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS sales (
  sale_id         INT(11)      NOT NULL AUTO_INCREMENT,
  customer_name   VARCHAR(100) DEFAULT NULL,
  customer_mobile VARCHAR(15)  DEFAULT NULL,
  mobile          VARCHAR(15)  DEFAULT NULL,
  model_name      VARCHAR(100) DEFAULT NULL,
  colour          VARCHAR(50)  DEFAULT NULL,
  qty             INT(11)      DEFAULT NULL,
  total_price     DOUBLE       DEFAULT NULL,
  sale_date       TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (sale_id)
) ENGINE=InnoDB;

-- First login account. CHANGE THIS PASSWORD after logging in
-- (it is hashed automatically on the first successful login).
INSERT INTO users (username, password, role)
SELECT 'admin', 'admin123', 'admin'
WHERE NOT EXISTS (SELECT 1 FROM users WHERE username = 'admin');
