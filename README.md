# 패밀리 퀘스트

패밀리 퀘스트는 아이의 일상 습관과 가족 약속을 모바일 성장패스로 바꾸는 가족용 앱입니다. 부모는 연령별 퀘스트와 보상을 설계하고, 아이는 퀘스트를 완료해 패스 레벨을 올립니다.

현재 저장소는 .NET MAUI 기반 MVP 프로토타입입니다. Android와 iOS를 목표로 하며, 하나의 앱 안에서 부모 모드와 아이 모드를 역할 기반으로 분기합니다.

## 현재 구현

- 하나의 MAUI 앱: `net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst`, Windows 타깃
- 부모/아이 모드 전환형 첫 화면
- 오늘의 퀘스트, 인증 제출, 부모 승인, 패스 XP 지급 데모
- 연령별 퀘스트 프리셋: 유아, 초등, 중등, 고등
- 성장패스 보상 타임라인과 10레벨 보상 변경 데모
- Firebase/Google Cloud 확장을 전제로 한 문서 구조

## 기획 문서

- [00. 제품 개요](docs/00-product-brief.md): 문제 정의, 핵심 가치, 이름 방향
- [01. MVP 범위](docs/01-mvp-scope.md): 첫 버전 기능과 제외 범위
- [02. 온보딩과 계정](docs/02-onboarding-and-auth.md): 부모/아이 역할, 초대코드, 예외 처리
- [03. 퀘스트와 성장패스](docs/03-quest-and-pass-system.md): 일일/주간/특별 퀘스트, XP, 보상 레벨
- [04. 데이터와 Firebase 구조](docs/04-data-and-firebase-architecture.md): Firestore 모델, Storage, Cloud Functions, 보안 규칙 방향
- [05. BM과 커머스](docs/05-monetization-and-commerce.md): 후원, 프리미엄, 쿠폰/커머스 확장
- [06. 빌드와 전달](docs/06-build-and-delivery.md): APK 빌드, USB 설치, 전달 방식 후보

## 실행과 빌드

```powershell
dotnet restore
dotnet build -f net10.0-android
dotnet publish -f net10.0-android -c Release
```

iOS 실기기 빌드와 App Store/TestFlight 배포는 Apple 개발자 계정과 macOS 빌드 환경이 필요합니다. Windows PC에서는 Android 빌드와 Windows UI 검증을 우선 대상으로 둡니다.
