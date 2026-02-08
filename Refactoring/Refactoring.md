# リファクタリングの方針

MultiHockey の Unity コードをリファクタリングする。
今回の趣旨は、AIScript と PlayerController を適切に実装し、AI と Player の操作部分を共通化し、簡単に切り替えが行えるようにすることを目指す。

# 問題点の洗い出し

- `PlayerController` 内に `isAI` フラグで分岐している
    - `PlayerController` という、「プレイヤー操作」が、本来関係のない AI の知識を有してしまっている
    - 単一責任の原則に反している
    - AI がこのコントローラを制御するという形に作り替える
- `player_mode` による分岐
    - モードの切り替えがハードコードされてしまっている
    - モードをモジュール化し、簡単に差し替えおよび機能拡張が行える形に作り替える
    - `player_mode` が数値によって定義されているため、具体的に今がどんなモードなのかが分かりづらい
- `PlayerController` が `Input` クラスに依存している
    - 操作方法を抽象化することで、AI が操作したり、あるいはリプレイなどの操作を可能にすることを目指す
- `Update` メソッド内に多くの機能が実装されてしまっている
    - 処理をメソッドに切り出し、可読性を高める
    - タイマー処理を `Update` 内で行っているため、これも分離し別機能として実装する
- `public` なメソッドがどこから実行されているかが不明瞭となっている
    - IDE などで呼び出しルートなどが追いづらい
    - 現状では `SendMessage` によってメソッド呼び出しがされており、文字列による呼び出しとなってしまっている

# リファクタリング方針

- `PlayerController` を、「操作するモジュール」としてモデル化し、`IPlayerController` インターフェースを定義する
- `PlayerController` は、`IPlayerController` を実装するクラスとして実装する
- `AIScript` を `AiController` に変更し、`IPlayerController` を実装するクラスとして実装する
- `PlayerController` と `AiController` を切り替えられるようにする
- 今回はシンプルに、`Update` 内で移動を実行する処理を実装する
    - 操作体系が多岐にわたったり、あるいは頻繁に内容が変更される場合はさらに抽象化レイヤーを挟むなどが考えられるが、今回はシンプルに保つことを優先する
- 処理の導線、呼び出し順が直観に反する部分があるため、それを修正する

# リファクタリングメモ

## ショットスキルについて

ショットスキルは `PlayerController` がタイマーを持ち、かつ特定操作を行った際にフラグをオンにする形で行われている。
「オンにしたときに効果が発動」されるのではなく、「オンの状態でボールがぶつかったら（コライダイベント起因）」という効果を付与している点に注意が必要。

よって、そのフローが分かるように改善する。

## AI のスキル使用について

AI の場合は `Attack` タグが付いたオブジェクトにボールが触れた際に自動的に発動される。
`Ball` のコライダイベント内で判定を行い、 `SendMessage` を使って `AttackScript` にメッセージを送信、そこでスキルが有効化される。

`Touch` メソッドによって `PlayerController` にイベントが通知され、その中で `attack` フラグがオンになる。

```cs
// Ball.cs
void OnTriggerStay(Collider col)
{
    if (col.gameObject.tag == "Attack")
    {
        col.gameObject.SendMessage("Shot", this.gameObject);
        col.gameObject.SendMessage("Touch");
    }
}
```

```cs
// AttackScript.cs
public void Shot(GameObject ball)
{
    Rigidbody ball_rb = ball.GetComponent<Rigidbody>();
    if (attackmode)
    {
        Vector3 v = (ball.transform.position - transform.position).normalized;
        ball_rb.linearVelocity = v * 9.0f;
    }
}

public void Touch()
{
    if (SceneManager.GetActiveScene().name != "Easy_1" && SceneManager.GetActiveScene().name != "Easy_1_4")
    {
        player.SendMessage("PushAttack");
    }
}
```

```cs
// PlayerController.cs
public void PushAttack()
{
    if (isAI)
    {
        attack = true;
    }
}
```

### 方向性

- スキルを発動した時点で「スキル本体」を有効化するなど、スキル自体が概念だけでなく表現として存在する形にする
- 現在の実装を継承するならば、フラグがオンになり、それがボールに影響を与えることを示唆する名称などでコードを読んでいる人に示唆する
