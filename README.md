# 自定义角色与毒系特性示例

本示例展示了如何通过 **创意工坊接口** 添加一个新角色，并赋予其自定义的专属特性。  

## 文件说明

- **AddCharacterSample.cs**  
  演示如何实现 `IWorkshopCharacterModifier`，在游戏初始化时向角色列表添加一个新角色。  

- **BuffSample.cs**  
  包含多个示例毒系特性（`ExclusiveEffect`），例如：
  - `DuRenEffect`：施放伤害技能时追加上毒。  
  - `DuYuanEffect`：战斗开始即为对手附加毒。  
  - `DuYingEffect`：受击后反噬上毒。  
  - `DuXingEffect`：回合开始时，每种不同毒使自身行动条提前 10%。  

## 角色添加逻辑

在 `AddCharacterSample.cs` 中：  

```csharp
public class CharacterSpawnTweaks : IWorkshopCharacterModifier
{
    public List<Character> WorkShopModifyCharacters(List<Character> characters, string challengeCode)
    {
        characters.Add(AddCeShiRenYuan());
        return characters;
    }

    static Character AddCeShiRenYuan()
    {
        Character character = new Character();

        // 基础属性
        character.AttributePart.Charm = 5.0f;
        character.AttributePart.Strength = 4.0f;
        character.AttributePart.Physique = 6.0f;
        character.AttributePart.Speed = 6.5f;
        character.AttributePart.Comprehension = 5.0f;
        character.AttributePart.Concentrate = 4.0f;

        // 基础信息
        character.PersonalData.FamilyName = "测试";
        character.PersonalData.SecondName = "人员";
        character.PersonalData.Gender = 1;
        character.PersonalData.SpriteName = character.PersonalData.GetFullName();

        character.Identifier = "CESHIRENYUAN";

        // 将角色设为玩家
        Controller.GameData.Player = character;

        // 添加毒系特性：毒行
        Talent KeyTalent = new TalentFromEffect(new DuXingEffect()); 
        KeyTalent.IsBuff = true;
        TalentManager.AddTalent(KeyTalent);

        return character;
    }
}
```

## 毒行特性逻辑

在 `BuffSample.cs` 中定义：  

```csharp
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
```

## 效果预览

- 当对手身上存在 2 种不同毒：行动条提前 20%。  
- 当对手身上存在 5 种不同毒：行动条提前 50%。  
- 特性品质：传奇（Legendary）。  
