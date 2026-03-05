# 기능: POS 설정

> [← 메인 문서](../01_개발계획_메인.md) | [화면 상세 →](../화면별/매니저/03_POS설정화면.md)

## 개요

POS 터미널별 하드웨어, 화면, 세금, 결제 옵션 등을 설정.

## 담당 메뉴

- **Base Data** > POS Config
- **Base Data** > Receipt Title
- **POS 프로그램** > Config

## 1. POS Configuration

| 섹션 | 항목 | 설명 |
|------|------|------|
| POS No | POS1~POS9, All | 대상 POS 선택 |
| 장치 | Printer, CDP, Fix scanner, Barcode Item | ON/OFF |
| | Kitchen Qty, Baurate | 주방 프린터 |
| | PRN SEVER, 캣단말기, Server Sca | |
| 화면 | Dual.M (YES), Resolution | 1024x768, 1024x600, 800x600, 480x800 |
| | CDPTYPE | 2LINE 32CH, 2LINE 20CH 등 |
| | Kitch. Font | X1, X2 |
| 기타 | TYPE | SAMSUNG, WTP, CUT2 |
| | SWF File | UI 파일 경로 |
| | Search, Hot Key | |

## 2. POS Option 1

- Email, C.Code, SystemNo, Barcode r, Update URL
- Scale, Scale Code, Regino, Saledate (SystemDate/Saledate)
- QUEUE (X1, X2, NO), Float, ASP
- Scale Leng (13, 18, 12), announce (USE, NO)
- VAT (12%), SALE (SHOP, RETAIL, RESTAURANT)
- A.Float

## 3. POS Option 2

- Refund (All, Item), Safty, Detail, N.ADD, Touch
- PRN logo, Margin rate, Cancel Re, Change Pr
- ETC 1 (Foodstamp), ETC 2 (WIC), ETC 3 (EBT)

## 4. Setup Point By Grade

- 1~3 Grade별 Cash %, Credit %

## 5. Receipt Title

- **Title 1**: RECEIPT, 상호명, Address, Tell
- **Title 2**: Thank You! 등

## 참조 슬라이드

- `Ref/Manager/슬라이드4.JPG`
- `Ref/Manager/슬라이드5.JPG`
- `Ref/POS/슬라이드2.JPG`

## 관련 DB

- `pos_config`
- `receipt_titles`
