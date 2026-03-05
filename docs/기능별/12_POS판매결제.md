# 기능: POS 판매·결제

> [← 메인 문서](../01_개발계획_메인.md) | [화면 상세 →](../화면별/POS/01_메인판매화면.md) | [업무 흐름 →](../업무로직별/02_일일판매_업무흐름.md)

## 개요

POS 프로그램의 핵심: 바코드 스캔, 상품 입력, 할인, 결제, 영수증.

## 담당 화면

- POS 프로그램 전체 (8개 화면)

## 핵심 기능

| 기능 | 설명 | 우선순위 |
|------|------|----------|
| 바코드 스캔 → 상품 조회 | DATA INPUT에 바코드 입력 시 DB에서 상품명/가격 조회 | P0 |
| 수량/가격 입력 | 숫자키패드, QTY 버튼 | P0 |
| 상품 검색 | Find Barcode, Find Item | P0 |
| HOLD / CLEAR / CLEAR ALL | 거래 보류, 일부 삭제, 전체 삭제 | P0 |
| DISCOUNT, S/C | 할인, 봉사료 | P0 |
| 고객 선택/입력 | SELECT CUSTOMER, Input Customer Data | P0 |
| 결제 | CASH, POINT, CREDIT, CHECK, F/S, WIC 등 | P0 |
| 영수증 출력 | PRINT RECEIPT | P0 |
| REFUND | 환불 | P0 |
| XReading / ZReading | 일일/마감 리포트 | P0 |
| Config | POS별 설정 | P0 |
| 고객 디스플레이 | 우측 창 (HANAPOS) | P0 |
| 현금함 개방 | DRAWER | P0 |

## 결제 수단

- Cash, Point, Credit, Check, F/S (Food Stamp), WIC, EBT 등
- BALANCE, TENDERED, CHANGE

## 참조 슬라이드

- `Ref/POS/슬라이드1.JPG` ~ `8.JPG`

## 관련 DB

- `sales`, `sale_details`
- `items` (조회)
- `customers` (선택)
