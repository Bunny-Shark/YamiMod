namespace YamiMod.Core.Models;

/// <summary>
/// 鍗＄墝鏁堟灉鐨勬渶灏忓師瀛愩€傚崱鐗屽彧鎻忚堪"鍋氫粈涔?锛屾椂搴忎笌缁撶畻鐢?Rules 鍐冲畾锛堟椂搴?搂1锛夈€?/// </summary>
public enum EffectKind
{
    None,
    Damage,
    Block,
    Darkness,
    Draw,
    Discard,
    Exhaust,
    ExhaustCards,
    Token,
    Retrieve,
    Flight,
    Strength,
    Heal,
    Energy,
    Debuff,
    Summon,
    Hits,
    DamagePerDarkness,
    HitsPerDarkness,
    HumanDraw,
    DrawOnDarknessDown,
    SetDecay,
    SetWeaponBonusInDarkfall,
    BonusIfToken,
    BonusHits,
    TurnEndAoe,
    ExecuteDamage,
    AttackScaling,
    RequiresToken,
    BlockPerAttack,
    BlockPerDarkness,
    BonusLowDarkness,
    BonusVsBlock,
    BonusPerVulnerable,
    BonusIfFlight,
    BlockTrade,
    NextAttackBonus,
    HitsIfFlight,
    DamageNoFlight,
    FlightCost,
    DrawOnLowHp,
    DrawIfBlock,
    DrawIfHighDarkness,
    DrawIfLowDarkness,
    DrawOnHighDarkness,
    DrawOnExit,
    HealOnFirstExit,
    EnergyOnKill,
    ExtraDarknessDown,
    LoseEnergyOnEntry,
    CopyAttack,
    Duration,
    TurnEndDarkness,
    TurnStartDarkness,
    TurnEndDarknessIfInHand,
    TurnStartDrawIfInHand,
    TransferDebuffs,
    TransferHits,
    ReducePercent,
    WeaponBonus,
    BonusPerToken,
    MaxBonus,
    Unsupported
}

/// <summary>
/// 涓€鏉℃晥鏋滃姩浣溿€?paramref name="Amount"/> 涓烘暟鍊硷紝<paramref name="Detail"/> 鎵胯浇
/// 鐘舵€佸悕锛堝 <c>weak</c>锛夋垨鍙敜鐗╁畾涔夈€?/// </summary>
public sealed record EffectAction(EffectKind Kind, int Amount = 0, string? Detail = null)
{
    public static EffectAction Damage(int amount) => new(EffectKind.Damage, amount);

    public static EffectAction Block(int amount) => new(EffectKind.Block, amount);

    public static EffectAction Darkness(int amount) => new(EffectKind.Darkness, amount);

    public static EffectAction Draw(int amount) => new(EffectKind.Draw, amount);

    public static EffectAction Hits(int amount) => new(EffectKind.Hits, amount);

    public static EffectAction Discard(int amount) => new(EffectKind.Discard, amount);

    public static EffectAction Exhaust() => new(EffectKind.Exhaust);

    public static EffectAction ExhaustCards(int amount) => new(EffectKind.ExhaustCards, amount);

    public static EffectAction Token(int amount) => new(EffectKind.Token, amount);

    public static EffectAction Retrieve(int amount) => new(EffectKind.Retrieve, amount);

    public static EffectAction Flight(int amount) => new(EffectKind.Flight, amount);

    public static EffectAction Strength(int amount) => new(EffectKind.Strength, amount);

    public static EffectAction Heal(int amount) => new(EffectKind.Heal, amount);

    public static EffectAction Energy(int amount) => new(EffectKind.Energy, amount);

    public static EffectAction Debuff(string name, int amount) =>
        new(EffectKind.Debuff, amount, name);
}

/// <summary>鍙敜鐗╄鏍硷細鐢卞崱鐗屾晥鏋滀骇鐢燂紝鐢?Core 璁℃暟锛堟椂搴?搂4.5锛夈€?/summary>
public sealed record SummonSpec(string Id, int DamagePerTurn, int TurnsRemaining, bool HitsAll);

/// <summary>
/// 涓€寮犲崱鐗岀殑涓€濂楁晥鏋滐紙鏅€?/ 寮哄寲 / 鏆楀爼 / 鏆楀爼+锛夈€?/// 鍔ㄤ綔鎸夋暟缁勯『搴忔墽琛岋細鍚庨潰鐨勬枃鏈兘璇诲埌鍓嶉潰閫犳垚鐨勯粦鏆楀彉鍖栵紙鏃跺簭 搂3.1锛夈€?/// </summary>
public sealed record CardEffect(
    IReadOnlyList<EffectAction> Actions,
    IReadOnlyList<SummonSpec>? Summons = null)
{
    public static CardEffect Empty { get; } = new(Array.Empty<EffectAction>());

    public static CardEffect Of(params EffectAction[] actions) => new(actions);
}

