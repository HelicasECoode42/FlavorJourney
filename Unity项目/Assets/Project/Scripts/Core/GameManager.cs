using UnityEngine;
using System.Collections.Generic;

namespace FlavorJourney.RogueLite
{
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("游戏状态")]
    public GameState gameState;
    
    [Header("系统")]
    private MapGenerator mapGenerator;
    private CheckSystem checkSystem;
    private EventSystem eventSystem;
    private NightMarketSystem nightMarket;
    private BossBattleSystem bossBattle;
    private System.Random rng;
    
    [Header("当前地图")]
    public List<List<MapNode>> currentMap;
    public MapNode currentNode;
    private GameBalanceConfig balance;
    
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        balance = GameBalance.Config;
        int seed = System.DateTime.Now.Millisecond;
        rng = new System.Random(seed);
        gameState = new GameState();
        mapGenerator = new MapGenerator(seed, balance);
        checkSystem = new CheckSystem(gameState, rng);
        eventSystem = new EventSystem(rng);
        nightMarket = new NightMarketSystem(gameState, balance);
        bossBattle = new BossBattleSystem(gameState, rng, balance);
        Debug.Log($"[游戏] 初始化完成 (Seed: {seed})");
    }
    
    private void HandleGatheringNode(MapNode node)
    {
        int regionLevel = gameState.currentRegion;
        bool chooseHighRisk = rng.NextDouble() > 0.5;
        var result = checkSystem.PerformGatheringCheck(regionLevel, chooseHighRisk);
        if (result.success)
        {
            foreach (var ingredient in result.rewards)
            {
                gameState.AddIngredient(ingredient.id);
            }
        }
        Debug.Log(result.GetResultText());
    }
    
    private void HandleTownNode()
    {
        gameState.ModifyMorale(balance.townMoraleRestore);
        if (gameState.currentGold >= balance.townRestCost)
        {
            gameState.ModifyGold(-balance.townRestCost);
            Debug.Log($"[城镇] 消耗{balance.townRestCost}金币，士气恢复{balance.townMoraleRestore}");
        }
        else
        {
            Debug.Log($"[城镇] 免费休息，士气恢复{balance.townMoraleRestore}");
        }
    }
    
    private void HandleBossNode()
    {
        Debug.Log("[Boss] 开始厨艺切磋！");
        bossBattle.StartBossBattle(gameState.currentRegion);
    }
}
}