using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FlavorJourney.RogueLite
{
public class BossBattleSystem
{
    private GameState gameState;
    private System.Random rng;
    private GameBalanceConfig balance;
    // 当前Boss战状态
    private BossData currentBoss;
    private int currentRound;
    private int playerTotalScore;
    private int bossTotalScore;
    private List<BattleRoundResult> roundResults;
    
    public BossBattleSystem(GameState state, System.Random random, GameBalanceConfig config)
    {
        gameState = state;
        rng = random;
        balance = config;
    }
    
    /// <summary>
    /// 开始Boss战
    /// </summary>
    public void StartBossBattle(int region)
    {
        currentBoss = GetBossForRegion(region);
        if (currentBoss == null)
        {
            Debug.LogError($"[Boss战] 找不到区域{region}的Boss数据");
            return;
        }
        currentRound = 0;
        playerTotalScore = 0;
        bossTotalScore = 0;
        roundResults = new List<BattleRoundResult>();
        Debug.Log($"[Boss战] 开始与 <color=yellow>{currentBoss.displayName}</color> 的厨艺切磋！");
        Debug.Log($"<i>{currentBoss.openingDialogue}</i>");
        // TODO: 显示Boss战UI
    }
    
    /// <summary>
    /// 玩家选择配方并烹饪（一个回合）
    /// </summary>
    public BattleRoundResult PlayerCook(RecipeData recipe, int customPrice = -1)
    {
        if (currentRound >= balance.bossRoundCount)
        {
            Debug.LogWarning("[Boss战] 已经完成所有回合");
            return null;
        }
        currentRound++;
        var result = new BattleRoundResult
        {
            roundNumber = currentRound,
            playerRecipe = recipe
        };
        // 1. 玩家烹饪判定
        result.playerScore = CalculatePlayerCookingScore(recipe);
        playerTotalScore += result.playerScore;
        Debug.Log($"[Boss战 回合{currentRound}] 你制作了 <color=cyan>{recipe.displayName}</color>");
        Debug.Log($"[Boss战] 你的得分: <color=green>{result.playerScore}</color>");
        // 2. Boss烹饪判定
        result.bossRecipe = SelectBossRecipe();
        result.bossScore = CalculateBossCookingScore(result.bossRecipe);
        bossTotalScore += result.bossScore;
        Debug.Log($"[Boss战] {currentBoss.displayName}制作了 <color=yellow>{result.bossRecipe.displayName}</color>");
        Debug.Log($"[Boss战] Boss得分: <color=red>{result.bossScore}</color>");
        // 3. 回合结果
        result.winner = result.playerScore > result.bossScore ? "Player" :
            result.playerScore < result.bossScore ? "Boss" : "Draw";
        Debug.Log($"[Boss战] 本回合: <b>{GetRoundResultText(result.winner)}</b>");
        roundResults.Add(result);
        // 4. 检查是否结束
        if (currentRound >= balance.bossRoundCount)
        {
            EndBossBattle();
        }
        return result;
    }
    
    /// <summary>
    /// 计算玩家烹饪得分
    /// </summary>
    private int CalculatePlayerCookingScore(RecipeData recipe)
    {
        // 基础分数
        int baseScore = recipe.baseScore;
        // 士气影响（与夜市系统一致）
        float moraleModifier = Mathf.Lerp(
            balance.minimumQualityModifier,
            balance.moraleQualityModifier,
            gameState.currentMorale / 100f
        );
        int finalScore = Mathf.RoundToInt(baseScore * moraleModifier);
        // 收藏品加成
        float collectibleBonus = CalculateCollectibleBonus();
        finalScore = Mathf.RoundToInt(finalScore * (1 + collectibleBonus));
        // 添加随机性（±5%）
        float randomFactor = 0.95f + (float)rng.NextDouble() * 0.1f;
        finalScore = Mathf.RoundToInt(finalScore * randomFactor);
        return Mathf.Clamp(finalScore, 30, 100);
    }
    
    /// <summary>
    /// 计算Boss烹饪得分
    /// </summary>
    private int CalculateBossCookingScore(RecipeData recipe)
    {
        // Boss基础技能等级
        int baseSkill = currentBoss.baseSkillLevel;
        // 配方基础分
        int recipeBase = recipe.baseScore;
        // Boss得分 = (技能等级 + 配方分) / 2
        int bossScore = (baseSkill + recipeBase) / 2;
        // 难度修正（后期Boss更强）
        float difficultyModifier = balance.bossDifficultyMultiplier;
        bossScore = Mathf.RoundToInt(bossScore * difficultyModifier);
        // 签名菜加成（某回合Boss会使用签名菜）
        if (currentRound == balance.bossRoundCount && recipe == currentBoss.signatureRecipe)
        {
            bossScore = Mathf.RoundToInt(bossScore * 1.2f);
            Debug.Log($"<color=red>[Boss绝技]</color> {currentBoss.displayName}使用了签名菜！");
        }
        // 随机性（±5%）
        float randomFactor = 0.95f + (float)rng.NextDouble() * 0.1f;
        bossScore = Mathf.RoundToInt(bossScore * randomFactor);
        return Mathf.Clamp(bossScore, 40, 95);
    }
    
    /// <summary>
    /// Boss选择配方
    /// </summary>
    private RecipeData SelectBossRecipe()
    {
        var availableRecipes = GameDatabase.Instance.GetAllRecipes();
        // 最后一回合使用签名菜
        if (currentRound == balance.bossRoundCount && currentBoss.signatureRecipe != null)
        {
            return currentBoss.signatureRecipe;
        }
        // 随机选择一个高品质配方
        var highQualityRecipes = availableRecipes
            .Where(r => r.baseScore >= 70)
            .ToList();
        if (highQualityRecipes.Count > 0)
        {
            return highQualityRecipes[rng.Next(highQualityRecipes.Count)];
        }
        return availableRecipes[rng.Next(availableRecipes.Count)];
    }
    
    /// <summary>
    /// 结束Boss战
    /// </summary>
    private void EndBossBattle()
    {
        bool playerWon = playerTotalScore > bossTotalScore;
        Debug.Log("========== Boss战结束 ==========");
        Debug.Log($"玩家总分: <color=green>{playerTotalScore}</color>");
        Debug.Log($"Boss总分: <color=red>{bossTotalScore}</color>");
        Debug.Log($"结果: <b>{(playerWon ? "胜利！" : "失败...")}</b>");
        Debug.Log("==============================");
        if (playerWon)
        {
            Debug.Log($"<i>{currentBoss.winDialogue}</i>");
            // 发放奖励
            gameState.ModifyGold(balance.bossExpReward);
            // 解锁配方
            foreach (var recipeId in currentBoss.unlockRecipeIds)
            {
                if (!gameState.unlockedRecipes.Contains(recipeId))
                {
                    gameState.unlockedRecipes.Add(recipeId);
                    var recipe = GameDatabase.Instance.GetRecipe(recipeId);
                    if (recipe != null)
                    {
                        Debug.Log($"<color=yellow>[解锁配方]</color> {recipe.displayName}");
                    }
                }
            }
            // 解锁收藏品
            foreach (var collectibleId in currentBoss.unlockCollectibleIds)
            {
                if (!gameState.permanentUnlocks.Contains(collectibleId))
                {
                    gameState.permanentUnlocks.Add(collectibleId);
                    var collectible = GameDatabase.Instance.GetCollectible(collectibleId);
                    if (collectible != null)
                    {
                        Debug.Log($"<color=yellow>[解锁收藏品]</color> {collectible.displayName}");
                    }
                }
            }
            // 进入下一区域
            gameState.currentRegion++;
        }
        else
        {
            Debug.Log($"<i>{currentBoss.loseDialogue}</i>");
            Debug.Log("[提示] 你可以回到上一区域继续探索，提升实力后再来挑战。");
        }
        // TODO: 显示战斗结算UI
    }
    
    private float CalculateCollectibleBonus()
    {
        // 获取烹饪品质相关的收藏品加成
        float bonus = 0f;
        var collectibles = GameDatabase.Instance?.GetCollectibles(gameState.activeCollectibles);
        if (collectibles != null)
        {
            foreach (var c in collectibles.Where(x => x != null && x.effectType == EffectType.CookingQuality))
            {
                bonus += c.effectValue;
            }
        }
        return bonus;
    }
    
    private BossData GetBossForRegion(int region)
    {
        // 这里应该从数据库加载，暂时返回null
        // TODO: 实现Boss数据加载
        return Resources.Load<BossData>($"Bosses/Boss_Region{region}");
    }
    
    private string GetRoundResultText(string winner)
    {
        return winner switch
        {
            "Player" => "<color=green>你赢了这回合！</color>",
            "Boss" => "<color=red>Boss赢了这回合...</color>",
            _ => "<color=yellow>平局</color>"
        };
    }
}

/// <summary>
/// 回合结果数据
/// </summary>
public class BattleRoundResult
{
    public int roundNumber;
    public RecipeData playerRecipe;
    public RecipeData bossRecipe;
    public int playerScore;
    public int bossScore;
    public string winner; // "Player" / "Boss" / "Draw"
}
}