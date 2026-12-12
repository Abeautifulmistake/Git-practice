// C# 基础练习：变量、条件、循环、方法
string name = "Abeautifulmistake";
int hp = 100;
bool isReady = true;

Console.WriteLine("C# 基础练习");
Console.WriteLine($"你好，{name}");
Console.WriteLine($"当前生命值：{hp}");
Console.WriteLine($"准备完成：{isReady}");

if (hp >= 60)
{
    Console.WriteLine("状态：安全");
}
else
{
    Console.WriteLine("状态：危险");
}

for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"循环第 {i} 次");
}

int attack = Add(12, 8);
Console.WriteLine($"攻击力计算结果：{attack}");

static int Add(int a, int b)
{
    return a + b;
}
