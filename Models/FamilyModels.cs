namespace FamilyQuest.Models;

public enum AgeGroup
{
    Toddler,
    Elementary,
    Middle,
    High
}

public enum QuestStatus
{
    Open,
    Submitted,
    Approved
}

public sealed record QuestTemplate(
    string Title,
    string Category,
    AgeGroup AgeGroup,
    int Xp,
    string Reason);

public sealed class QuestInstance
{
    public Guid Id { get; } = Guid.NewGuid();
    public required string Title { get; init; }
    public required string Category { get; init; }
    public required string Cadence { get; init; }
    public required int Xp { get; init; }
    public QuestStatus Status { get; set; }
    public string ProofSummary { get; set; } = "인증 대기";
}

public sealed class RewardMilestone
{
    public required int Level { get; init; }
    public required string Reward { get; set; }
    public required string RewardType { get; init; }
    public bool Claimed { get; set; }
}

public sealed class PassSeason
{
    public string Name { get; init; } = "성장패스 시즌 1";
    public int CurrentLevel { get; set; } = 8;
    public int CurrentXp { get; set; } = 35;
    public int XpPerLevel { get; init; } = 100;
    public int MaxLevel { get; init; } = 100;
    public List<RewardMilestone> Rewards { get; } =
    [
        new() { Level = 5, Reward = "칭찬 스티커 3장", RewardType = "작은 보상", Claimed = true },
        new() { Level = 10, Reward = "편의점 간식 하나", RewardType = "선택 보상" },
        new() { Level = 20, Reward = "부모와 보드게임 1시간", RewardType = "경험 보상" },
        new() { Level = 50, Reward = "원하는 책 1권", RewardType = "성장 보상" },
        new() { Level = 100, Reward = "레고 세트", RewardType = "최고 보상" }
    ];
}
