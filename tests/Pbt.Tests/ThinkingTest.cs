using FsCheck;
using FsCheck.Xunit;

namespace Pbt.Tests;

public class ThinkingTest
{
    // 正しいと信用できる代替の実装（ここでは、`xs.Get.Max()`）をプロパティとして使う
    [Property]
    public bool Biggest関数は最大値を返す(NonEmptyArray<int> xs)
        => Thinking.Biggest(xs.Get) == xs.Get.Max();
}
