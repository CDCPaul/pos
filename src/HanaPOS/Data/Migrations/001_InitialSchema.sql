/* HanaPOS 초기 DB 스키마 - Firebird 2.5 호환 (FK, UNIQUE, CASCADE 제외) */

CREATE TABLE employees (
    id INTEGER NOT NULL PRIMARY KEY,
    code VARCHAR(20) NOT NULL,
    name VARCHAR(100) NOT NULL,
    "password" VARCHAR(100),
    grade VARCHAR(20) DEFAULT 'STAFF',
    tel VARCHAR(50),
    email VARCHAR(100),
    working SMALLINT DEFAULT 1,
    option_col VARCHAR(200),
    image BLOB SUB_TYPE 0
);

CREATE GENERATOR gen_employees_id;

CREATE TABLE permissions (
    id INTEGER NOT NULL PRIMARY KEY,
    grade VARCHAR(20) NOT NULL,
    permit_name VARCHAR(50) NOT NULL,
    enabled SMALLINT DEFAULT 1
);

CREATE GENERATOR gen_permissions_id;

CREATE TABLE vendors (
    id INTEGER NOT NULL PRIMARY KEY,
    code VARCHAR(20) NOT NULL,
    name VARCHAR(100) NOT NULL,
    tel VARCHAR(50),
    manager VARCHAR(50),
    tel2 VARCHAR(50),
    address VARCHAR(200),
    boss VARCHAR(50),
    business_no VARCHAR(50),
    business_name VARCHAR(100),
    corner VARCHAR(50),
    pct DECIMAL(10,2),
    option1 VARCHAR(100),
    option2 VARCHAR(100)
);

CREATE GENERATOR gen_vendors_id;

CREATE TABLE class1 (
    id INTEGER NOT NULL PRIMARY KEY,
    code VARCHAR(20) NOT NULL,
    name VARCHAR(100) NOT NULL
);

CREATE GENERATOR gen_class1_id;

CREATE TABLE class2 (
    id INTEGER NOT NULL PRIMARY KEY,
    code VARCHAR(20) NOT NULL,
    name VARCHAR(100) NOT NULL,
    class1_id INTEGER NOT NULL
);

CREATE GENERATOR gen_class2_id;

CREATE TABLE class3 (
    id INTEGER NOT NULL PRIMARY KEY,
    code VARCHAR(20) NOT NULL,
    name VARCHAR(100) NOT NULL,
    class2_id INTEGER NOT NULL
);

CREATE GENERATOR gen_class3_id;

CREATE TABLE items (
    id INTEGER NOT NULL PRIMARY KEY,
    barcode VARCHAR(50) NOT NULL,
    name VARCHAR(200) NOT NULL,
    class3_id INTEGER,
    vendor_id INTEGER,
    cost DECIMAL(18,2) DEFAULT 0,
    price DECIMAL(18,2) NOT NULL,
    qty DECIMAL(18,2) DEFAULT 0,
    safety_qty DECIMAL(18,2) DEFAULT 0,
    vat_yn SMALLINT DEFAULT 1,
    non_vat_yn SMALLINT DEFAULT 0,
    image BLOB SUB_TYPE 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP
);

CREATE GENERATOR gen_items_id;

CREATE TABLE customers (
    id INTEGER NOT NULL PRIMARY KEY,
    code VARCHAR(20) NOT NULL,
    name VARCHAR(100) NOT NULL,
    tel VARCHAR(50),
    address VARCHAR(200),
    grade VARCHAR(20),
    tin_no VARCHAR(50),
    company VARCHAR(100),
    email VARCHAR(100),
    point DECIMAL(18,2) DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE GENERATOR gen_customers_id;

CREATE TABLE receives (
    id INTEGER NOT NULL PRIMARY KEY,
    receive_no VARCHAR(30) NOT NULL,
    receive_date DATE NOT NULL,
    vendor_id INTEGER,
    manager_id INTEGER,
    total_amount DECIMAL(18,2) DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE GENERATOR gen_receives_id;

CREATE TABLE receive_details (
    id INTEGER NOT NULL PRIMARY KEY,
    receive_id INTEGER NOT NULL,
    barcode VARCHAR(50),
    item_id INTEGER,
    qty DECIMAL(18,2) NOT NULL,
    cost DECIMAL(18,2) NOT NULL,
    amount DECIMAL(18,2) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE GENERATOR gen_receive_details_id;

CREATE TABLE sales (
    id INTEGER NOT NULL PRIMARY KEY,
    sale_no VARCHAR(30) NOT NULL,
    pos_no INTEGER NOT NULL,
    cashier_id INTEGER,
    customer_id INTEGER,
    sale_date TIMESTAMP NOT NULL,
    total DECIMAL(18,2) DEFAULT 0,
    cash DECIMAL(18,2) DEFAULT 0,
    credit DECIMAL(18,2) DEFAULT 0,
    point DECIMAL(18,2) DEFAULT 0,
    discount DECIMAL(18,2) DEFAULT 0,
    vat DECIMAL(18,2) DEFAULT 0,
    sale_type VARCHAR(20),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE GENERATOR gen_sales_id;

CREATE TABLE sale_details (
    id INTEGER NOT NULL PRIMARY KEY,
    sale_id INTEGER NOT NULL,
    barcode VARCHAR(50),
    item_id INTEGER,
    qty DECIMAL(18,2) NOT NULL,
    price DECIMAL(18,2) NOT NULL,
    amount DECIMAL(18,2) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE GENERATOR gen_sale_details_id;

CREATE TABLE payments (
    id INTEGER NOT NULL PRIMARY KEY,
    pay_date DATE NOT NULL,
    vendor_id INTEGER,
    amount DECIMAL(18,2) NOT NULL,
    manager_id INTEGER,
    admin_id INTEGER,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE GENERATOR gen_payments_id;

CREATE TABLE purchase_orders (
    id INTEGER NOT NULL PRIMARY KEY,
    order_no VARCHAR(30) NOT NULL,
    vendor_id INTEGER,
    order_date DATE NOT NULL,
    status VARCHAR(20) DEFAULT 'PENDING',
    manager_id INTEGER,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE GENERATOR gen_purchase_orders_id;

CREATE TABLE purchase_order_details (
    id INTEGER NOT NULL PRIMARY KEY,
    order_id INTEGER NOT NULL,
    barcode VARCHAR(50),
    item_id INTEGER,
    qty DECIMAL(18,2) NOT NULL,
    cost DECIMAL(18,2),
    price DECIMAL(18,2),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE GENERATOR gen_purchase_order_details_id;

CREATE TABLE pos_config (
    id INTEGER NOT NULL PRIMARY KEY,
    pos_no INTEGER NOT NULL,
    printer_yn SMALLINT DEFAULT 1,
    cdp_yn SMALLINT DEFAULT 0,
    barcode_yn SMALLINT DEFAULT 1,
    vat_yn SMALLINT DEFAULT 1,
    dual_monitor_yn SMALLINT DEFAULT 1,
    resolution VARCHAR(20),
    sale_type VARCHAR(20),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE GENERATOR gen_pos_config_id;

CREATE TABLE receipt_titles (
    id INTEGER NOT NULL PRIMARY KEY,
    title1 VARCHAR(100) DEFAULT 'RECEIPT',
    title2 VARCHAR(100) DEFAULT 'Thank You!',
    address VARCHAR(200),
    tel VARCHAR(50),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE GENERATOR gen_receipt_titles_id;

INSERT INTO receipt_titles (id, title1, title2) VALUES (1, 'RECEIPT', 'Thank You!');
INSERT INTO pos_config (id, pos_no, printer_yn, barcode_yn, vat_yn, dual_monitor_yn) VALUES (1, 1, 1, 1, 1, 1);
