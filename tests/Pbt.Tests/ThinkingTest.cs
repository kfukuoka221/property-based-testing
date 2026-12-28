using FsCheck;
using FsCheck.Xunit;

namespace Pbt.Tests;

public class ThinkingTest
{
    [Property]
    public bool Biggest関数は最大値を返す(NonEmptyArray<int> xs)
        => Thinking.Biggest(xs.Get) == xs.Get.Max();
}
