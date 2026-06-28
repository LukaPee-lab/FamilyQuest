using FamilyQuest.Models;

namespace FamilyQuest.Services;

public sealed class DemoFamilyState
{
    private readonly string[] _levelTenRewardPool =
    [
        "편의점 간식 하나",
        "아이스크림",
        "빵 고르기",
        "모바일 쿠폰 후보",
        "가족 산책 후 음료"
    ];

    private int _levelTenRewardIndex;

    public string FamilyName { get; } = "이로운 가족";
    public string ChildName { get; } = "로운";
    public string ChildStage { get; } = "초등 저학년";
    public string InviteCode { get; } = "FQ-4821";
    public PassSeason Season { get; } = new();

    public List<QuestInstance> TodayQuests { get; } =
    [
        new()
        {
            Title = "책 10분 읽기",
            Category = "학습",
            Cadence = "일일",
            Xp = 30,
            Status = QuestStatus.Open
        },
        new()
        {
            Title = "장난감 정리하고 사진 남기기",
            Category = "생활",
            Cadence = "일일",
            Xp = 25,
            Status = QuestStatus.Submitted,
            ProofSummary = "아이 인증 제출됨"
        },
        new()
        {
            Title = "이번 주 운동 3번",
            Category = "건강",
            Cadence = "주간",
            Xp = 80,
            Status = QuestStatus.Open
        }
    ];

    public IReadOnlyList<QuestTemplate> Presets { get; } =
    [
        new("양치하고 컵 제자리에 두기", "생활", AgeGroup.Toddler, 15, "기본 생활 루틴을 짧게 반복"),
        new("잠들기 전 그림책 1권 보기", "학습", AgeGroup.Toddler, 20, "부모와 함께 하는 독서 습관"),
        new("책 10분 읽기", "학습", AgeGroup.Elementary, 30, "스스로 읽는 시간을 만들기"),
        new("숙제 끝난 뒤 가방 챙기기", "생활", AgeGroup.Elementary, 35, "다음 날 준비 습관"),
        new("수학 오답 3개 다시 풀기", "학습", AgeGroup.Middle, 45, "틀린 문제를 쌓아두지 않기"),
        new("30분 운동 기록하기", "건강", AgeGroup.Middle, 50, "앉아 있는 시간을 줄이기"),
        new("주간 공부 계획 직접 작성", "자기관리", AgeGroup.High, 60, "부모 지시가 아닌 자기 계획"),
        new("스마트폰 사용 시간 돌아보기", "자기관리", AgeGroup.High, 55, "디지털 습관을 스스로 점검")
    ];

    public string LastEvent { get; private set; } = "부모가 패스를 만들고 아이가 오늘의 퀘스트를 시작했습니다.";

    public void SubmitQuest(Guid questId)
    {
        var quest = TodayQuests.FirstOrDefault(q => q.Id == questId);
        if (quest is null || quest.Status != QuestStatus.Open)
        {
            return;
        }

        quest.Status = QuestStatus.Submitted;
        quest.ProofSummary = "사진 또는 메모 인증 제출됨";
        LastEvent = $"{quest.Title} 인증이 부모 승인 대기 상태가 됐습니다.";
    }

    public void ApproveQuest(Guid questId)
    {
        var quest = TodayQuests.FirstOrDefault(q => q.Id == questId);
        if (quest is null || quest.Status == QuestStatus.Approved)
        {
            return;
        }

        quest.Status = QuestStatus.Approved;
        quest.ProofSummary = "부모 승인 완료";
        AddXp(quest.Xp);
        LastEvent = $"{quest.Title} 승인 완료. 패스 경험치 {quest.Xp} XP가 지급됐습니다.";
    }

    public void AddPreset(QuestTemplate template)
    {
        if (TodayQuests.Any(q => q.Title == template.Title))
        {
            LastEvent = "이미 오늘의 퀘스트에 같은 프리셋이 있습니다.";
            return;
        }

        TodayQuests.Add(new QuestInstance
        {
            Title = template.Title,
            Category = template.Category,
            Cadence = "프리셋",
            Xp = template.Xp,
            Status = QuestStatus.Open
        });
        LastEvent = $"{template.Title} 프리셋을 오늘의 퀘스트에 추가했습니다.";
    }

    public void RotateLevelTenReward()
    {
        var reward = Season.Rewards.FirstOrDefault(r => r.Level == 10);
        if (reward is null)
        {
            return;
        }

        _levelTenRewardIndex = (_levelTenRewardIndex + 1) % _levelTenRewardPool.Length;
        reward.Reward = _levelTenRewardPool[_levelTenRewardIndex];
        LastEvent = $"10레벨 선택 보상을 '{reward.Reward}'로 바꿨습니다.";
    }

    private void AddXp(int xp)
    {
        Season.CurrentXp += xp;
        while (Season.CurrentXp >= Season.XpPerLevel && Season.CurrentLevel < Season.MaxLevel)
        {
            Season.CurrentLevel++;
            Season.CurrentXp -= Season.XpPerLevel;
        }
    }
}
