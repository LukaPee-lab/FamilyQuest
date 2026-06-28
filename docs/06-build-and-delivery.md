# 06. 빌드와 전달

## Android 빌드

```powershell
dotnet restore
dotnet build -f net10.0-android
dotnet publish -f net10.0-android -c Release
```

주의: Android AAPT2는 프로젝트 경로에 한글 같은 비ASCII 문자가 있으면 실패할 수 있다. 이 저장소는 바탕화면의 `패밀리 퀘스트` 폴더를 유지하되, 빌드는 ASCII junction인 다음 경로에서 실행한다.

```text
C:\Users\ada\Desktop\FamilyQuestBuild
```

Release APK는 일반적으로 다음 경로 아래에 생성된다.

```text
bin/Release/net10.0-android/publish
```

## USB 설치

Android 기기가 USB 디버깅으로 연결되어 있으면 다음 흐름을 사용한다.

```powershell
adb devices -l
adb install -r <apk-path>
adb shell monkey -p com.sork.familyquest -c android.intent.category.LAUNCHER 1
```

현재 프로젝트의 자동 빌드/설치 스크립트:

```powershell
C:\Users\ada\Desktop\FamilyQuestBuild\scripts\build-android.ps1 -InstallIfConnected
```

이 PC의 기존 Android SDK 경로 후보:

```text
C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe
```

## 파일 전달 후보

APK를 매번 메일 첨부로 보내는 방식은 용량 제한과 저장 공간 부담이 있다. 장기적으로는 다음 순서가 현실적이다.

1. USB 연결 시 자동 설치
2. GitHub Releases 또는 빌드 산출물 링크
3. Firebase App Distribution
4. 클라우드 드라이브 공유 링크
5. Discord/카카오톡은 용량 제한과 자동화 제약을 확인한 뒤 보조 수단으로만 사용

현재 확인한 제약:

- 이번 Release APK는 약 27.9MB다.
- [Gmail 개인 계정 직접 첨부 제한은 25MB](https://support.google.com/mail/answer/6584?co=GENIE.Platform%3DDesktop&hl=en)라서 APK 직접 첨부보다 Drive 링크 방식으로 전환될 가능성이 높다.
- [Discord 비 Nitro 기준 파일 업로드 제한은 10MB](https://support.discord.com/hc/en-us/articles/25444343291031-File-Attachments-FAQ)로 안내되어 있어 현재 APK 직접 전송에는 맞지 않는다.
- [Kakao Talk Share는 사용자가 직접 공유 대상을 선택하는 구조](https://developers.kakao.com/docs/latest/en/kakaotalk-share/common)이고, [Talk Message는 같은 서비스 사용자 간 상호작용/권한을 전제로 한다](https://developers.kakao.com/docs/en/kakaotalk-message/common). 빌드 산출물을 개발자에게 자동 발송하는 용도로는 부적합하다.
- [Firebase App Distribution은 APK/AAB 업로드와 테스터 배포를 CLI로 지원](https://firebase.google.com/docs/app-distribution/android/distribute-cli)하므로, 초기 테스트 배포 자동화에 가장 적합하다.

## 자동화 목표

추후 스크립트 목표:

- Release APK 빌드
- 연결된 Android 기기가 있으면 설치
- 설치 성공 여부 확인
- APK 또는 다운로드 링크를 지정 채널로 전달
