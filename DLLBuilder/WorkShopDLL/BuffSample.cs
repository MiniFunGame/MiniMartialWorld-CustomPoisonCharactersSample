using System;
using System.Collections.Generic;


#region 角色专属·毒系

[System.Serializable]
public class DuRenEffect : ExclusiveEffect
{
    // 每次出手给对手+1层随机【毒】
    public DuRenEffect()
    {
        IsPostiveEffect = true;
        Quality = Quality.Rare;
        Name = "毒刃";
    }

    public override string getDiscription() => "每次施放伤害类技能时，为对手附加1层随机【毒】。";

    public override void ExcecuteSkill(ref Skill skill)
    {
        base.ExcecuteSkill(ref skill);
        if (skill is BasicSkill b && !b.NoDamage)
        {
            var p = PosionFactory.RandomToxin();
            p.Intensity = 1;
            Loader.GetOpponent().AddEffect(p);
        }
    }
}




[System.Serializable]
public class DuYuanEffect : ExclusiveEffect
{
    // 战斗开始，先“播毒”
    public DuYuanEffect()
    {
        IsPostiveEffect = true;
        Quality = Quality.Uncommon;
        Name = "毒源";
    }

    public override string getDiscription() => "战斗开始时，为对手附加12层随机【毒】。";

    public override void OnInit()
    {
        base.OnInit();
        for (int i = 0; i < 12; i++)
        {
            var p = PosionFactory.RandomToxin();
            p.Intensity = 1;
            Loader.GetOpponent().AddEffect(p);
        }
        IsFinished = true; // 一次性效果
    }
}




[System.Serializable]
public class DuYingEffect : ExclusiveEffect
{
    // 受击反噬：必中上毒一次/回合
    private bool _doneThisTurn;

    public DuYingEffect()
    {
        IsPostiveEffect = true;
        Quality = Quality.Uncommon;
        Name = "毒影";
    }

    public override string getDiscription() => "每回合首次受到伤害后，为对手附加3层随机【毒】。";

    public override void BeHit(ref int num)
    {
        base.BeHit(ref num);
        if (_doneThisTurn) return;
        for (int i = 0; i < 3; i++)
        {
            var p = PosionFactory.RandomToxin();
            p.Intensity = 1;
            Loader.GetOpponent().AddEffect(p);
        }
        _doneThisTurn = true;
    }

    public override void OnTurnStart()
    {
        base.OnTurnStart();
        _doneThisTurn = false;
    }
}

#endregion

 

[System.Serializable]
public class DuXingEffect : ExclusiveEffect
{
    public DuXingEffect()
    {
        IsPostiveEffect = true;
        Quality = Quality.Legendary;
        Name = "毒行";
    }

    public override string getDiscription()
        => "回合开始时，每存在一种不同的【毒】，自身行动条提前10%。";

    public override void OnTurnStart()
    {
        base.OnTurnStart();

        // 统计对手身上的毒种类数量
        var opp = Loader.GetOpponent();
        var unique = new HashSet<string>();
        foreach (var e in opp.Effects)
        {
            if (e is PosionEffect p && p.Intensity > 0)
            {
                unique.Add(p.Name);
            }
        }

        int count = unique.Count;
        if (count > 0)
        {
            float advanceRate = 0.1f * count; // 每种毒10%
            Loader.ModifyProcess(advanceRate);
        }
    }
}
