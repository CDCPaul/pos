# DB 스키마 설계

> [메인 문서](../01_개발계획_메인.md) | [기술스택](기술스택.md)

**DB**: Firebird (기존 prdata.fdb, transfer.fdb 호환)

## 핵심 테이블

```
-- 직원
employees (id, code, name, password, grade, tel, email, working, option, image)

-- 권한 (grade별)
permissions (id, grade, permit_name, enabled)

-- 공급업체
vendors (id, code, name, tel, manager, tel2, address, boss, business_no, business_name, corner, pct, option1, option2)

-- 상품분류
class1 (id, code, name)
class2 (id, code, name, class1_id)
class3 (id, code, name, class2_id)

-- 상품 마스터
items (id, barcode, name, class3_id, vendor_id, cost, price, qty, safety_qty, vat_yn, non_vat_yn, image, ...)

-- 고객
customers (id, code, name, tel, address, grade, tin_no, company, email, point, ...)

-- 입고
receives (id, receive_no, receive_date, vendor_id, manager_id, ...)
receive_details (id, receive_id, barcode, item_id, qty, cost, amount, ...)

-- 판매(거래)
sales (id, sale_no, pos_no, cashier_id, sale_date, total, cash, credit, point, discount, vat, ...)
sale_details (id, sale_id, barcode, item_id, qty, price, amount, ...)

-- 결제
payments (id, pay_date, vendor_id, amount, manager_id, ...)

-- 발주
purchase_orders (id, order_no, vendor_id, order_date, ...)
purchase_order_details (id, order_id, barcode, item_id, qty, cost, price, ...)
```

## POS 설정

- `pos_config (pos_no, printer_yn, cdp_yn, barcode_yn, vat_yn, dual_monitor_yn, resolution, ...)`
- `receipt_titles (id, title1, title2, address, tel)`
