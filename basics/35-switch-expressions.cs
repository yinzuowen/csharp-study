// 主题：switch 表达式 —— 按枚举值、按类型（包括 null）返回结果

foreach (var season in Enum.GetValues<Season>())
    Console.WriteLine(Describe(season));
Console.WriteLine(Describe((Season)99));          // 枚举可以强转成任意数字，所以要有 _ 分支

Delivery?[] deliveries = [null, new ExpressDelivery("Shanghai", 30), new StandardDelivery("Beijing", 120)];
foreach (var delivery in deliveries)
    Console.WriteLine(GetDeliveryMessage(delivery));

static string Describe(Season season) => season switch
{
    Season.Spring => "Spring is warm",
    Season.Summer => "Summer is hot",
    Season.Autumn => "Autumn is cool",
    Season.Winter => "Winter is cold",
    _ => "Unknown season"
};

// 从上到下匹配，第一个命中的分支生效；子类要写在父类前面
static string GetDeliveryMessage(Delivery? delivery) => delivery switch
{
    null => "No delivery scheduled",
    ExpressDelivery express => $"Express delivery to {express.Address} in {express.Minutes} minutes",
    StandardDelivery standard => $"Standard delivery to {standard.Address} in {standard.Minutes} minutes",
    _ => "Unknown delivery type"
};

enum Season { Spring, Summer, Autumn, Winter }

abstract record Delivery(string Address, int Minutes);
record ExpressDelivery(string Address, int Minutes) : Delivery(Address, Minutes);
record StandardDelivery(string Address, int Minutes) : Delivery(Address, Minutes);
