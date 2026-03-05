# 개발 단계별 계획

> [메인 문서](../01_개발계획_메인.md)

## Phase 1: 기반 구축 (2~3주)

1. ~~프로젝트 셋업 (.NET WPF + Firebird)~~ ✅ 완료
2. DB 스키마 생성 및 마이그레이션
3. 메인 윈도우 + 고객 디스플레이 윈도우 구조
4. 기본 레이아웃 (매니저 메뉴, POS 메인 화면)

## Phase 2: 매니저 - 마스터/설정 (2~3주)

1. 직원/권한 관리
2. 공급업체, Class1/2/3, 상품 마스터
3. POS Configuration
4. Receipt Title

## Phase 3: POS 코어 (2~3주)

1. 바코드 스캔 → 상품 조회
2. 판매 입력 (그리드, 수량, 가격)
3. 할인, HOLD, CLEAR
4. 결제 (CASH, CREDIT, POINT 등)
5. 영수증 출력
6. 현금함
7. 고객 선택/입력

## Phase 4: 입고/재고/발주 (2주)

1. Receive (입고)
2. Inventory 조회
3. Transfer, Damage
4. Purchase Order

## Phase 5: 리포팅 (2~3주)

1. Daily Sales Report
2. Report By Vendor/Class/Item/POS/Cashier/Time
3. BIR Sales Summary (필리핀 세금 형식)
4. XReading / ZReading
5. Excel/Text 내보내기

## Phase 6: 고급 기능 (2주+)

1. 고객 관리, Customer Sale Report
2. WHOLE SALE (OWE/PAY, SALE LIST, DELIVERY)
3. SMS (선택)
4. 레스토랑 (테이블/메뉴 설정) – 필요 시
