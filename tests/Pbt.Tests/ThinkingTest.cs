using System.Text.Json;
using FsCheck;
using FsCheck.Xunit;

namespace Pbt.Tests;

public class ThinkingTest
{
    // モデリング
    // 正しいと信用できる代替の実装（ここでは、`xs.Get.Max()`）をプロパティとして使う
    [Property]
    public bool 最大の要素を見つける(NonEmptyArray<int> xs)
        => Thinking.Biggest(xs.Get) == xs.Get.Max();

    // 従来の事例テストの汎用化
    // NOTE: Last関数が最後の値を取得することをテストしている
    [Property]
    public bool 最後の数を選ぶ(int[] xs, int x)
        => x == xs.Append(x).Last();

    // プログラムの不変値を見つける
    #region 複数の不変条件をテストしてOrderの性質を保証する

    // 不変条件「ソート済みリストの各数字は、後続の数字以下である」を考えた
    [Property]
    public bool ソート済みリストは整列したペアを持つ(int[] xs)
    {
        static bool IsOrdered(int[] ys) => ys switch
        {
            [var y, var z, .. var zs] => y <= z && IsOrdered([z, .. zs]),
            _ => true
        };
        return IsOrdered(xs.Order().ToArray());
    }

    [Property]
    public bool ソート済みリストはサイズを維持する(int[] xs)
        => xs.Length == xs.Order().ToArray().Length;

    [Property]
    public bool 何も要素が追加されなかった(int[] xs)
    {
        var ys = xs.Order().ToArray();
        return ys.All(y => xs.Contains(y));
    }

    [Property]
    public bool 何も要素が削除されなかった(int[] xs)
    {
        var ys = xs.Order().ToArray();
        return xs.All(x => ys.Contains(x));
    }

    #endregion

    // 対称的な性質を利用する
    // 本ではis_binaryでencodeが行われていることを保証しているがC#は型で保証されるのでしていない
    [Property]
    public bool 対称的なエンコードとデコード(string s)
    {
        static byte[] Encode<T>(T value)
            => JsonSerializer.SerializeToUtf8Bytes(value);
        static string Decode(byte[] bytes)
            => JsonSerializer.Deserialize<string>(bytes)!;
        return s == Decode(Encode(s));
    }
}
