using FsCheck;
using FsCheck.Xunit;

namespace Pbt.Tests;

public class ThinkingTest
{
    // 正しいと信用できる代替の実装（ここでは、`xs.Get.Max()`）をプロパティとして使う
    [Property]
    public bool 最大の要素を見つける(NonEmptyArray<int> xs)
        => Thinking.Biggest(xs.Get) == xs.Get.Max();

    // NOTE: Last関数が最後の値を取得することをテストしている
    [Property]
    public bool 最後の数を選ぶ(int[] xs, int x)
        => x == xs.Append(x).Last();
}
