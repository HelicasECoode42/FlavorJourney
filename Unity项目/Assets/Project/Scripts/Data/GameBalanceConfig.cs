using UnityEngine;

namespace FlavorJourney.RogueLite
{
    /// <summary>
    /// 游戏平衡配置 - 所有影响游戏平衡的数值都在这里
    /// </summary>
    [CreateAssetMenu(fileName = "GameBalance", menuName = "Game/Game Balance Config")]
    public class GameBalanceConfig : ScriptableObject
    {
        [Header("=== 士气系统 ===")]
        [Tooltip("士气最大值")]
        public int maxMorale = 100;
        
        [Tooltip("士气最小值")]
        public int minMorale = 0;
        
        [Tooltip("初始士气值")]
        public int startingMorale = 100;
        
        [Header("=== 食材寻觅判定 ===")]
        [Tooltip("基础难度值（区域1）")]
        public int baseDifficulty = 30;
        
        [Tooltip("每个区域增加的难度")]
        public int difficultyPerRegion = 10;
        
        [Tooltip("高风险选项成功率惩罚系数")]
        [Range(0.1f, 1f)]
        public float highRiskPenalty = 0.7f;
        
        [Tooltip("高风险选项奖励倍数")]
        public int highRiskRewardMultiplier = 3;
        
        [Tooltip("低风险选项奖励数量")]
        public int lowRiskRewardCount = 1;
        
        [Tooltip("寻觅失败士气惩罚")]
        public int gatheringFailMoralePenalty = 10;
        
        [Header("=== 城镇休憩 ===")]
        [Tooltip("城镇恢复士气值")]
        public int townMoraleRestore = 30;
        
        [Tooltip("城镇恢复金钱消耗")]
        public int townRestCost = 10;
        
        [Header("=== 夜间经营 ===")]
        [Tooltip("基础顾客数量")]
        public int baseCustomerCount = 10;
        
        [Tooltip("顾客数量受品质影响权重")]
        [Range(0f, 2f)]
        public float qualityWeight = 1.0f;
        
        [Tooltip("顾客数量受价格影响权重")]
        [Range(0f, 2f)]
        public float priceWeight = 0.8f;
        
        [Tooltip("价格敏感度阈值")]
        public int priceThreshold = 50;
        
        [Tooltip("士气对烹饪品质的影响系数")]
        [Range(0f, 1f)]
        public float moraleQualityModifier = 1.0f;
        
        [Tooltip("最低品质保障（即使士气为0）")]
        [Range(0f, 0.5f)]
        public float minimumQualityModifier = 0.3f;
        
        [Header("=== 经济系统 ===")]
        [Tooltip("初始金钱")]
        public int startingGold = 100;
        
        [Tooltip("金钱转经验值比率")]
        public float goldToExpRate = 0.5f;
        
        [Header("=== 地图生成 ===")]
        [Tooltip("每个区域的层数")]
        public int layersPerRegion = 5;
        
        [Tooltip("每层最少节点数")]
        public int minNodesPerLayer = 3;
        
        [Tooltip("每层最多节点数")]
        public int maxNodesPerLayer = 6;
        
        [Tooltip("节点连接数范围")]
        public Vector2Int nodeConnectionRange = new Vector2Int(1, 3);
        
        [Header("=== Boss战 ===")]
        [Tooltip("Boss难度倍率")]
        public float bossDifficultyMultiplier = 1.5f;
        
        [Tooltip("Boss回合数")]
        public int bossRoundCount = 3;
        
        [Tooltip("击败Boss经验值奖励")]
        public int bossExpReward = 500;
    }
    
    /// <summary>
    /// 全局配置访问器
    /// </summary>
    public static class GameBalance
    {
        private static GameBalanceConfig _config;
        
        public static GameBalanceConfig Config
        {
            get
            {
                if (_config == null)
                {
                    _config = Resources.Load<GameBalanceConfig>("GameBalance");
                    if (_config == null)
                    {
                        Debug.LogError("[配置] 找不到GameBalance配置文件！请在Resources文件夹创建。");
                    }
                }
                return _config;
            }
        }
    }
}