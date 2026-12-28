@README.md

## 進め方
- 学習が目的なので、演習の答えをいきなり書かず、まずヒントや考え方を示すこと
- 本のErlang/Elixirのコードは、直訳よりC#とFsCheckで自然な書き方を優先し、違いを説明すること

## FsCheck
- FsCheck 3.xを使う。2.x時代の書き方（`Arb.Register`、引数なしの`Arb.From<T>()`など）を持ち込まないこと
- C#からは`FsCheck.Fluent`のAPIを使うこと

## テスト
- テスト名は日本語で、確かめたい性質を書くこと
- 実行は`dotnet test`