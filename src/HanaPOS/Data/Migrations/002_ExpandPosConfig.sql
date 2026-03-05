-- POS Config 확장: 문서/슬라이드 기준 Option 1, 2 등
-- Firebird: column already exists 시 무시

ALTER TABLE pos_config ADD fix_scanner_yn SMALLINT DEFAULT 0;
ALTER TABLE pos_config ADD kitchen_printer_yn SMALLINT DEFAULT 0;
ALTER TABLE pos_config ADD cdp_type VARCHAR(30);
ALTER TABLE pos_config ADD vat_rate DECIMAL(5,2) DEFAULT 12;
ALTER TABLE pos_config ADD refund_type VARCHAR(20) DEFAULT 'All';
ALTER TABLE pos_config ADD touch_yn SMALLINT DEFAULT 1;
ALTER TABLE pos_config ADD margin_rate DECIMAL(5,2) DEFAULT 0;
ALTER TABLE pos_config ADD scale_yn SMALLINT DEFAULT 0;
ALTER TABLE pos_config ADD scale_code VARCHAR(20);
ALTER TABLE pos_config ADD swf_file VARCHAR(200);
