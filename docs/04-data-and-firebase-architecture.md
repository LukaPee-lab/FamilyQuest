# 04. 데이터와 Firebase 구조

## 기술 방향

MVP는 Firebase와 Google Cloud를 기준으로 설계한다. 실시간 게임 서버는 필요하지 않으며, 서버 권한이 필요한 처리는 API 형태로 둔다.

## 구성

- Firebase Auth: 보호자/아이 로그인
- Firestore: 가족, 프로필, 퀘스트, 패스, 보상 데이터
- Firebase Storage: 인증 사진
- Cloud Functions 또는 Cloud Run: 승인, XP 지급, 레벨 계산, 알림 트리거
- FCM: 퀘스트 알림, 승인 알림

## 컬렉션 초안

```text
families/{familyId}
families/{familyId}/members/{memberId}
families/{familyId}/children/{childId}
families/{familyId}/quests/{questId}
families/{familyId}/seasons/{seasonId}
families/{familyId}/rewards/{rewardId}
families/{familyId}/proofs/{proofId}
```

## 권한 원칙

- 보호자는 같은 가족의 모든 설정과 승인 기능을 사용할 수 있다.
- 아이는 자신의 퀘스트, 인증, 보상 요청만 수정할 수 있다.
- XP 지급과 레벨 계산은 클라이언트가 직접 쓰지 않는다.
- 인증 사진은 가족 구성원만 접근할 수 있다.

## 서버 처리 후보

- `submitQuestProof`
- `approveQuest`
- `rejectQuest`
- `grantPassXp`
- `createFamilyInvite`
- `acceptFamilyInvite`
- `requestReward`

## 개인정보 원칙

MVP에서는 주민등록번호, 정확한 주소, 불필요한 전화번호를 수집하지 않는다. 아이 프로필은 이름 또는 별명, 학령 단계, 가족 연결 정보만으로 시작한다.
