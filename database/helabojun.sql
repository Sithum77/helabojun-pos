-- =============================================================================
-- HelaBojun Restaurant Management System - MySQL Database Setup Script
-- Target Database: helabojunsystem (matches DB.cs connection string)
-- =============================================================================

CREATE DATABASE IF NOT EXISTS `helabojunsystem`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `helabojunsystem`;

-- -----------------------------------------------------------------------------
-- Table: users
-- Stores application login accounts and role-based access (Admin, Manager, Cashier)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `users` (
    `id` INT NOT NULL AUTO_INCREMENT,
    `username` VARCHAR(50) NOT NULL,
    `password` VARCHAR(100) NOT NULL,
    `role` VARCHAR(20) NOT NULL,
    PRIMARY KEY (`id`),
    UNIQUE KEY `uq_users_username` (`username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- -----------------------------------------------------------------------------
-- Table: food
-- Stores HelaBojun menu items and unit prices
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `food` (
    `fid` INT NOT NULL AUTO_INCREMENT,
    `fname` VARCHAR(255) NOT NULL,
    `fprice` DECIMAL(10, 2) NOT NULL,
    PRIMARY KEY (`fid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- -----------------------------------------------------------------------------
-- Table: orders
-- Stores completed customer order headers and totals
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `orders` (
    `order_id` INT NOT NULL AUTO_INCREMENT,
    `order_date` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `total_price` DECIMAL(10, 2) NOT NULL,
    PRIMARY KEY (`order_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- -----------------------------------------------------------------------------
-- Table: order_items
-- Stores line items belonging to each order
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `order_items` (
    `id` INT NOT NULL AUTO_INCREMENT,
    `order_id` INT NOT NULL,
    `food_id` INT NOT NULL,
    `quantity` INT NOT NULL,
    `line_total` DECIMAL(10, 2) NOT NULL,
    PRIMARY KEY (`id`),
    KEY `idx_order_items_order_id` (`order_id`),
    KEY `idx_order_items_food_id` (`food_id`),
    CONSTRAINT `fk_order_items_order`
        FOREIGN KEY (`order_id`) REFERENCES `orders` (`order_id`) ON DELETE CASCADE,
    CONSTRAINT `fk_order_items_food`
        FOREIGN KEY (`food_id`) REFERENCES `food` (`fid`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================================================
-- Sample Seed Data
-- =============================================================================

-- Default user accounts (Admin, Manager, Cashier)
INSERT IGNORE INTO `users` (`username`, `password`, `role`) VALUES
    ('admin', 'admin123', 'Admin'),
    ('pawan', '123', 'Manager'),
    ('cash', '123', 'Cashier');

-- Sample HelaBojun food menu items (prices in LKR)
INSERT INTO `food` (`fid`, `fname`, `fprice`) VALUES
    (1, 'Kiribath (Milk Rice) with Lunumiris', 180.00),
    (2, 'Plain Hopper (Appa)', 40.00),
    (3, 'Egg Hopper', 120.00),
    (4, 'String Hoppers (10 pcs) with Kiri Hodi', 200.00),
    (5, 'Pol Roti with Lunumiris', 150.00),
    (6, 'Kurakkan Thalapa with Curry', 350.00),
    (7, 'Vegetable Rice & Curry', 450.00),
    (8, 'Kola Kanda (Herbal Porridge)', 120.00),
    (9, 'Watalappan', 180.00),
    (10, 'Ceylon Ginger Tea', 80.00)
ON DUPLICATE KEY UPDATE
    `fname` = VALUES(`fname`),
    `fprice` = VALUES(`fprice`);

-- Sample orders & order items for dashboard charts / reports
INSERT INTO `orders` (`order_date`, `total_price`) VALUES
    (DATE_SUB(NOW(), INTERVAL 2 DAY), 980.00),
    (DATE_SUB(NOW(), INTERVAL 1 DAY), 1240.00),
    (NOW(), 780.00);

SET @first_order_id = LAST_INSERT_ID();

INSERT INTO `order_items` (`order_id`, `food_id`, `quantity`, `line_total`) VALUES
    (@first_order_id, 7, 2, 900.00),
    (@first_order_id, 10, 1, 80.00),
    (@first_order_id + 1, 1, 3, 540.00),
    (@first_order_id + 1, 4, 2, 400.00),
    (@first_order_id + 1, 5, 2, 300.00),
    (@first_order_id + 2, 7, 1, 450.00),
    (@first_order_id + 2, 9, 1, 180.00),
    (@first_order_id + 2, 5, 1, 150.00);
