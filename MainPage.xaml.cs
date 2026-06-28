using FamilyQuest.Models;
using FamilyQuest.Services;
using Microsoft.Maui.Controls.Shapes;

namespace FamilyQuest;

public partial class MainPage : ContentPage
{
    private readonly DemoFamilyState _state = new();
    private bool _isParentMode = true;
    private AgeGroup _selectedAgeGroup = AgeGroup.Elementary;

    public MainPage()
    {
        InitializeComponent();
        Shell.SetNavBarIsVisible(this, false);
        BackgroundColor = Ui.Background;
        Render();
    }

    private void Render()
    {
        var root = new VerticalStackLayout
        {
            Padding = new Thickness(20, 20, 20, 28),
            Spacing = 18
        };

        root.Children.Add(BuildHeader());
        root.Children.Add(BuildRoleSwitch());
        root.Children.Add(BuildFamilyStatus());
        root.Children.Add(BuildPassSummary());
        root.Children.Add(BuildQuestSection());

        if (_isParentMode)
        {
            root.Children.Add(BuildPresetSection());
            root.Children.Add(BuildRewardPlanner());
        }
        else
        {
            root.Children.Add(BuildChildRequest());
        }

        root.Children.Add(BuildSystemNote());

        Content = new ScrollView
        {
            BackgroundColor = Ui.Background,
            Content = root
        };
    }

    private View BuildHeader()
    {
        var title = TextLabel("패밀리 퀘스트", 28, Ui.Text, true);
        SemanticProperties.SetHeadingLevel(title, SemanticHeadingLevel.Level1);

        return new VerticalStackLayout
        {
            Spacing = 6,
            Children =
            {
                TextLabel("삶은 게임처럼, 성장은 퀘스트처럼", 13, Ui.Muted, false),
                title,
                TextLabel("가족 약속을 성장패스로 만들고, 아이는 오늘의 퀘스트를 완료합니다.", 14, Ui.SubText, false)
            }
        };
    }

    private View BuildRoleSwitch()
    {
        var parentButton = ModeButton("부모 모드", _isParentMode);
        parentButton.Clicked += (_, _) =>
        {
            _isParentMode = true;
            Render();
        };

        var childButton = ModeButton("아이 모드", !_isParentMode);
        childButton.Clicked += (_, _) =>
        {
            _isParentMode = false;
            Render();
        };

        return Card(new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 8,
            Children =
            {
                parentButton,
                childButton.AssignGridColumn(1)
            }
        }, Ui.White, 1, new Thickness(6));
    }

    private View BuildFamilyStatus()
    {
        var copy = new VerticalStackLayout
        {
            Spacing = 6,
            Children =
            {
                TextLabel($"{_state.FamilyName} / {_state.ChildName}", 18, Ui.Text, true),
                TextLabel($"{_state.ChildStage} · 초대코드 {_state.InviteCode}", 13, Ui.Muted, false),
                TextLabel(_state.LastEvent, 13, Ui.Blue, false)
            }
        };

        var roleBadge = Pill(_isParentMode ? "보호자" : "아이", _isParentMode ? Ui.BlueSoft : Ui.GreenSoft, _isParentMode ? Ui.Blue : Ui.Green);

        return Card(Row(copy, roleBadge), Ui.White, 2, new Thickness(18));
    }

    private View BuildPassSummary()
    {
        var season = _state.Season;
        var progress = Math.Clamp((double)season.CurrentXp / season.XpPerLevel, 0, 1);

        var progressBar = new ProgressBar
        {
            Progress = progress,
            ProgressColor = Ui.Blue,
            BackgroundColor = Ui.Line,
            HeightRequest = 8,
            HorizontalOptions = LayoutOptions.Fill
        };

        return Card(new VerticalStackLayout
        {
            Spacing = 12,
            Children =
            {
                Row(TextLabel(season.Name, 18, Ui.Text, true), Pill($"Lv.{season.CurrentLevel}", Ui.BlueSoft, Ui.Blue)),
                TextLabel($"{season.CurrentXp} / {season.XpPerLevel} XP · 다음 레벨까지 {season.XpPerLevel - season.CurrentXp} XP", 13, Ui.Muted, false),
                progressBar,
                BuildRewardTimeline()
            }
        }, Ui.White, 2, new Thickness(18));
    }

    private View BuildQuestSection()
    {
        var stack = Section("오늘의 퀘스트", _isParentMode ? "제출된 퀘스트를 승인하면 패스 경험치가 지급됩니다." : "완료한 퀘스트는 인증을 보내고 부모 승인을 기다립니다.");

        foreach (var quest in _state.TodayQuests)
        {
            stack.Children.Add(BuildQuestCard(quest));
        }

        return stack;
    }

    private View BuildQuestCard(QuestInstance quest)
    {
        var (statusText, statusColor, statusBackground) = quest.Status switch
        {
            QuestStatus.Open => ("진행중", Ui.Blue, Ui.BlueSoft),
            QuestStatus.Submitted => ("승인 대기", Ui.Orange, Ui.OrangeSoft),
            QuestStatus.Approved => ("완료", Ui.Green, Ui.GreenSoft),
            _ => ("진행중", Ui.Blue, Ui.BlueSoft)
        };

        return Card(new VerticalStackLayout
        {
            Spacing = 12,
            Children =
            {
                Row(TextLabel(quest.Title, 16, Ui.Text, true), Pill(statusText, statusBackground, statusColor)),
                TextLabel($"{quest.Cadence} · {quest.Category} · {quest.Xp} XP", 13, Ui.Muted, false),
                TextLabel(quest.ProofSummary, 13, Ui.SubText, false),
                ButtonForQuest(quest)
            }
        }, Ui.White, 1, new Thickness(16));
    }

    private Button ButtonForQuest(QuestInstance quest)
    {
        if (_isParentMode)
        {
            var active = quest.Status == QuestStatus.Submitted;
            var button = PrimaryButton(active ? "승인하고 XP 지급" : "상태 확인", active);
            button.IsEnabled = active;
            button.Clicked += (_, _) =>
            {
                _state.ApproveQuest(quest.Id);
                Render();
            };
            return button;
        }

        var childActive = quest.Status == QuestStatus.Open;
        var childButton = PrimaryButton(childActive ? "완료 인증 보내기" : "인증 상태 보기", childActive);
        childButton.IsEnabled = childActive;
        childButton.Clicked += (_, _) =>
        {
            _state.SubmitQuest(quest.Id);
            Render();
        };
        return childButton;
    }

    private View BuildPresetSection()
    {
        var stack = Section("연령별 퀘스트 프리셋", "유아, 초등, 중등, 고등 단계별 기본 퀘스트를 빠르게 추가합니다.");

        var ageTabs = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 6
        };

        var column = 0;
        foreach (var group in Enum.GetValues<AgeGroup>())
        {
            var captured = group;
            var tab = ModeButton(AgeGroupName(group), _selectedAgeGroup == group);
            tab.Clicked += (_, _) =>
            {
                _selectedAgeGroup = captured;
                Render();
            };
            ageTabs.Add(tab, column++, 0);
        }

        stack.Children.Add(ageTabs);

        foreach (var preset in _state.Presets.Where(p => p.AgeGroup == _selectedAgeGroup))
        {
            var add = GhostButton("+ 추가");
            add.Clicked += (_, _) =>
            {
                _state.AddPreset(preset);
                Render();
            };

            stack.Children.Add(Card(new VerticalStackLayout
            {
                Spacing = 8,
                Children =
                {
                    Row(TextLabel(preset.Title, 15, Ui.Text, true), add),
                    TextLabel($"{preset.Category} · {preset.Xp} XP", 12, Ui.Muted, false),
                    TextLabel(preset.Reason, 12, Ui.SubText, false)
                }
            }, Ui.White, 1, new Thickness(14)));
        }

        return stack;
    }

    private View BuildRewardPlanner()
    {
        var change = PrimaryButton("10레벨 보상 바꾸기", true);
        change.Clicked += (_, _) =>
        {
            _state.RotateLevelTenReward();
            Render();
        };

        return Card(new VerticalStackLayout
        {
            Spacing = 12,
            Children =
            {
                TextLabel("패스 보상 설계", 18, Ui.Text, true),
                TextLabel("부모가 먼저 중간 보상과 최고 보상을 채워두면 아이는 목표를 보며 진행합니다.", 13, Ui.SubText, false),
                change,
                TextLabel("MVP에서는 보상 후보를 앱 내부에서 돌려보고, 이후 커머스 쿠폰 후보와 연결합니다.", 12, Ui.Muted, false)
            }
        }, Ui.White, 2, new Thickness(18));
    }

    private View BuildChildRequest()
    {
        var request = GhostButton("갖고 싶은 것 요청");
        request.Clicked += async (_, _) =>
        {
            await DisplayAlertAsync("요청 저장", "MVP에서는 부모 보상함에 요청을 남기는 흐름으로 설계합니다.", "확인");
        };

        return Card(new VerticalStackLayout
        {
            Spacing = 12,
            Children =
            {
                TextLabel("내가 원하는 보상", 18, Ui.Text, true),
                TextLabel("레고 세트를 받고 싶어요", 16, Ui.Text, false),
                TextLabel("부모가 이 요청을 보고 특별 퀘스트나 최고 보상으로 바꿀 수 있습니다.", 13, Ui.SubText, false),
                request
            }
        }, Ui.White, 2, new Thickness(18));
    }

    private View BuildRewardTimeline()
    {
        var timeline = new VerticalStackLayout { Spacing = 8 };

        foreach (var reward in _state.Season.Rewards)
        {
            var reached = _state.Season.CurrentLevel >= reward.Level;
            var color = reached ? Ui.Green : Ui.LineDark;
            var description = new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    TextLabel($"Lv.{reward.Level} · {reward.RewardType}", 12, reached ? Ui.Green : Ui.Muted, true),
                    TextLabel(reward.Reward, 14, Ui.Text, false)
                }
            };

            timeline.Children.Add(new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star)
                },
                ColumnSpacing = 10,
                Children =
                {
                    Dot(color),
                    description.AssignGridColumn(1)
                }
            });
        }

        return timeline;
    }

    private View BuildSystemNote()
    {
        return Card(new VerticalStackLayout
        {
            Spacing = 8,
            Children =
            {
                TextLabel("시스템 원칙", 16, Ui.Text, true),
                TextLabel("하나의 앱에서 부모/아이 역할만 분기합니다. 주민등록번호는 수집하지 않고, 가족 초대코드와 보호자 승인으로 연결합니다.", 13, Ui.SubText, false),
                TextLabel("Firebase Auth, Firestore, Storage, Cloud Functions로 확장하는 구조를 문서에 분리했습니다.", 13, Ui.Muted, false)
            }
        }, Ui.BlueSoft, 0, new Thickness(16));
    }

    private static VerticalStackLayout Section(string title, string subtitle)
    {
        return new VerticalStackLayout
        {
            Spacing = 12,
            Children =
            {
                TextLabel(title, 20, Ui.Text, true),
                TextLabel(subtitle, 13, Ui.Muted, false)
            }
        };
    }

    private static Grid Row(View left, View right)
    {
        right.HorizontalOptions = LayoutOptions.End;

        return new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 10,
            Children =
            {
                left,
                right.AssignGridColumn(1)
            }
        };
    }

    private static Label TextLabel(string text, double size, Color color, bool bold)
    {
        return new Label
        {
            Text = text,
            FontSize = size,
            TextColor = color,
            FontFamily = bold ? "OpenSansSemibold" : "OpenSansRegular",
            LineBreakMode = LineBreakMode.WordWrap
        };
    }

    private static Button ModeButton(string text, bool selected)
    {
        return new Button
        {
            Text = text,
            BackgroundColor = selected ? Ui.Blue : Colors.Transparent,
            TextColor = selected ? Colors.White : Ui.Text,
            CornerRadius = 18,
            Padding = new Thickness(10, 8),
            FontSize = 13,
            FontFamily = "OpenSansSemibold",
            HorizontalOptions = LayoutOptions.Fill
        };
    }

    private static Button PrimaryButton(string text, bool active)
    {
        return new Button
        {
            Text = text,
            BackgroundColor = active ? Ui.Text : Ui.Line,
            TextColor = active ? Colors.White : Ui.Muted,
            CornerRadius = 12,
            Padding = new Thickness(14, 11),
            FontSize = 13,
            FontFamily = "OpenSansSemibold",
            HorizontalOptions = LayoutOptions.Fill
        };
    }

    private static Button GhostButton(string text)
    {
        return new Button
        {
            Text = text,
            BackgroundColor = Ui.BlueSoft,
            TextColor = Ui.Blue,
            CornerRadius = 12,
            Padding = new Thickness(14, 10),
            FontSize = 13,
            FontFamily = "OpenSansSemibold"
        };
    }

    private static Border Pill(string text, Color background, Color textColor)
    {
        return new Border
        {
            BackgroundColor = background,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(999) },
            Padding = new Thickness(10, 5),
            Content = TextLabel(text, 12, textColor, true)
        };
    }

    private static Border Card(View content, Color background, double stroke, Thickness padding)
    {
        return new Border
        {
            BackgroundColor = background,
            Stroke = new SolidColorBrush(stroke > 0 ? Ui.Line : Colors.Transparent),
            StrokeThickness = stroke,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(20) },
            Padding = padding,
            Content = content
        };
    }

    private static Border Dot(Color color)
    {
        return new Border
        {
            WidthRequest = 10,
            HeightRequest = 10,
            BackgroundColor = color,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(999) },
            VerticalOptions = LayoutOptions.Start,
            Margin = new Thickness(0, 6, 0, 0)
        };
    }

    private static string AgeGroupName(AgeGroup group)
    {
        return group switch
        {
            AgeGroup.Toddler => "유아",
            AgeGroup.Elementary => "초등",
            AgeGroup.Middle => "중등",
            AgeGroup.High => "고등",
            _ => "초등"
        };
    }

    private static class Ui
    {
        public static readonly Color Background = Color.FromArgb("#F6F8FB");
        public static readonly Color White = Color.FromArgb("#FFFFFF");
        public static readonly Color Text = Color.FromArgb("#111827");
        public static readonly Color SubText = Color.FromArgb("#374151");
        public static readonly Color Muted = Color.FromArgb("#6B7280");
        public static readonly Color Line = Color.FromArgb("#E5E7EB");
        public static readonly Color LineDark = Color.FromArgb("#CBD5E1");
        public static readonly Color Blue = Color.FromArgb("#3182F6");
        public static readonly Color BlueSoft = Color.FromArgb("#E8F2FF");
        public static readonly Color Green = Color.FromArgb("#00A889");
        public static readonly Color GreenSoft = Color.FromArgb("#E6FAF5");
        public static readonly Color Orange = Color.FromArgb("#F59E0B");
        public static readonly Color OrangeSoft = Color.FromArgb("#FFF4DE");
    }
}

public static class LayoutExtensions
{
    public static T AssignGridColumn<T>(this T view, int column) where T : View
    {
        Grid.SetColumn(view, column);
        return view;
    }
}
