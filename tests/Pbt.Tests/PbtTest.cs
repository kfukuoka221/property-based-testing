using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;

namespace Pbt.Tests;

public class PbtTest
{
    [Property]
    public Property 範囲内の値は必ず正() =>
        Prop.ForAll(Gen.Choose(1, 100).ToArbitrary(), x => x > 0);
}
