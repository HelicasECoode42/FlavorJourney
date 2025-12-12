using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace FlavorJourney.RogueLite
{
public class CheckSystem
{
    private GameState gameState;
    private System.Random rng;
    private GameBalanceConfig balance;
    
    public CheckSystem(GameState state, System.Random random)
    {
        gameState = state;
        rng = random;
        balance = GameBalance.Config;
        if (balance == null)
        {
            Debug.LogError("[判定系统] 配置文件加载失败！");
        }
    }
    
    /// <summary>
    /// 食材寻觅判定（修复版）
    /// </summary>
    public GatheringResult PerformGatheringCheck(int regionLevel, bool isHighRisk)
    {
        var result = new GatheringResult();
        // 从配置读取数值
        float morale = gameState.currentMorale;
        float difficulty = balance.baseDifficulty + (regionLevel - 1) * balance.difficultyPerRegion;
        // 计算收藏品加成（带空值检查）
        float collectibleBonus = CalculateCollectibleBonus(EffectType.GatheringBonus);
        // 基础成功率公式: M / (M + T)
        float baseSuccessRate = morale / (morale + difficulty);
        // 应用收藏品加成
        float finalSuccessRate = ApplyCollectibleBonus(baseSuccessRate, EffectType.GatheringBonus);
        // 高风险惩罚
        if (isHighRisk)
        {
            finalSuccessRate *= balance.highRiskPenalty;
        }
        finalSuccessRate = Mathf.Clamp01(finalSuccessRate);
        // 随机判定
        float roll = (float)rng.NextDouble();
        result.success = roll < finalSuccessRate;
        // 记录判定信息（用于UI显示）
        result.morale = morale;
        result.difficulty = difficulty;
        result.finalSuccessRate = finalSuccessRate;
        result.roll = roll;
        result.isHighRisk = isHighRisk;
        Debug.Log($"[判定] 士气:{morale:F0} 难度:{difficulty:F0} 加成:{collectibleBonus:P0} " +
                  $"最终成功率:{finalSuccessRate:P0} 骰子:{roll:F2} " +
                  $"结果:<color={(result.success ? "green" : "red")}>{(result.success ? "成功" : "失败")}</color>");
        // 触发收藏品效果
        if (result.success)
        {
            TriggerCollectibleEffect(EffectType.MoraleOnSuccess);
            // 生成奖励
            int rewardCount = isHighRisk
                ? balance.highRiskRewardMultiplier
                : balance.lowRiskRewardCount;
            result.rewards = GenerateIngredientRewards(rewardCount, isHighRisk);
        }
        else
        {
            // 失败惩罚
            gameState.ModifyMorale(-balance.gatheringFailMoralePenalty);
        }
        return result;
    }
    
    /// <summary>
    /// 计算收藏品对数值的影响（完全修复版）
    /// </summary>
    /// <param name="baseValue">基础数值</param>
    /// <param name="type">加成类型</param>
    /// <returns>应用加成后的最终数值</returns>
    private float ApplyCollectibleBonus(float baseValue, EffectType type)
    {
        if (GameDatabase.Instance == null) return baseValue;
        float additiveBonus = 0f;
        float multiplicativeBonus = 1f;
        var collectibles = GameDatabase.Instance.GetCollectibles(gameState.activeCollectibles);
        if (collectibles == null) return baseValue;
        foreach (var collectible in collectibles.Where(c => c != null && c.effectType == type))
        {
            if (collectible.isMultiplicative)
            {
                multiplicativeBonus *= (1 + collectible.effectValue);
            }
            else
            {
                additiveBonus += collectible.effectValue;
            }
        }
        // 正确公式：(基础值 + 加法加成) × 乘法加成
        return (baseValue + additiveBonus) * multiplicativeBonus;
    }
    
    /// <summary>
    /// 触发型收藏品效果（增加健壮性）
    /// </summary>
    private void TriggerCollectibleEffect(EffectType type)
    {
        if (GameDatabase.Instance == null) return;
        var collectibles = GameDatabase.Instance.GetCollectibles(gameState.activeCollectibles);
        if (collectibles == null) return;
        foreach (var collectible in collectibles.Where(c => c != null && c.effectType == type))
        {
            switch (type)
            {
                case EffectType.MoraleOnSuccess:
                    int moraleGain = (int)collectible.effectValue;
                    gameState.ModifyMorale(moraleGain);
                    Debug.Log($"<color=cyan>[收藏品触发]</color> {collectible.displayName}: 恢复{moraleGain}士气");
                    break;
            }
        }
    }
    
    /// <summary>
    /// 生成食材奖励（改进稀有度算法）
    /// </summary>
    public List<IngredientData> GenerateIngredientRewards(int count, bool isHighRisk)
    {
        List<IngredientData> rewards = new List<IngredientData>();
        if (GameDatabase.Instance == null)
        {
            Debug.LogError("[判定系统] 无法生成奖励：数据库未初始化");
            return rewards;
        }
        var allIngredients = GameDatabase.Instance.GetAllIngredients();
        if (allIngredients == null || allIngredients.Count == 0)
        {
            Debug.LogError("[判定系统] 没有可用的食材数据");
            return rewards;
        }
        // 稀有食材概率加成
        float rareBonus = CalculateCollectibleBonus(EffectType.RareIngredientChance);
        for (int i = 0; i < count; i++)
        {
            var ingredient = SelectRandomIngredient(allIngredients, isHighRisk, rareBonus);
            if (ingredient != null)
            {
                rewards.Add(ingredient);
            }
        }
        return rewards;
    }
    
    private IngredientData SelectRandomIngredient(List<IngredientData> pool, bool isHighRisk, float rareBonus)
    {
        // 构建加权列表
        List<(IngredientData ingredient, float weight)> weightedList = new List<(IngredientData, float)>();
        foreach (var ingredient in pool)
        {
            float weight = ingredient.GetBaseDropChance();
            // 高风险增加稀有度权重
            if (isHighRisk && ingredient.rarity >= Rarity.Rare)
            {
                weight *= 2f;
            }
            weight += rareBonus;
            weightedList.Add((ingredient, weight));
        }
        // 加权随机选择
        float totalWeight = weightedList.Sum(x => x.weight);
        float roll = (float)rng.NextDouble() * totalWeight;
        float cumulative = 0f;
        foreach (var (ingredient, weight) in weightedList)
        {
            cumulative += weight;
            if (roll < cumulative)
            {
                return ingredient;
            }
        }
        return pool[0]; // fallback
    }
}

/// <summary>
/// 判定结果数据结构
/// </summary>
public class GatheringResult
{
    public bool success;
    public float morale;
    public float difficulty;
    public float finalSuccessRate;
    public float roll;
    public bool isHighRisk;
    public List<IngredientData> rewards = new List<IngredientData>();
    
    public string GetResultText()
    {
        if (success)
        {
            return $"判定成功！（{finalSuccessRate:P0}成功率，骰出{roll:F2}）\n" +
                   $"获得{rewards.Count}个食材：{string.Join(", ", rewards.Select(r => r.displayName))}";
        }
        else
        {
            return $"判定失败...（{finalSuccessRate:P0}成功率，骰出{roll:F2}）\n士气-10";
        }
    }
}
}