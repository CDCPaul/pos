# HanaPOS

필리핀 세부/보홀용 오프라인 POS 시스템 (.NET WPF + Firebird)

## 필수 요구사항

- Windows 10/11
- .NET 8.0 SDK
- Firebird 3.x 또는 4.x (Embedded 또는 Server)

## 실행 방법

```powershell
cd src/HanaPOS
dotnet run
```

또는 Visual Studio에서 `HanaPOS.sln` 열기 후 F5

## DB 연결

- 기본 경로: `Data\prdata.fdb` (실행 파일 기준)
- Firebird Embedded 사용 시: `ServerType=Embedded`
- 기존 prdata.fdb, transfer.fdb 호환

## 프로젝트 구조

```
HanaPOS/
├── Models/        # 엔티티, 설정
├── ViewModels/    # MVVM ViewModel
├── Services/      # DB, 비즈니스 로직
└── Views/         # XAML (추가 예정)
```
