using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace FlavorJourney.UI
{
public class BossUI : UIPanel
{
    [Header("Boss信息")]
    public Image bossPortrait;
    public Text bossNameText;
    public Text bossDialogueText;
    
    [Header("回合信息")]
    public Text roundText;
    public Text playerScoreText;
    public Text bossScoreText;
    
    [Header("配方选择")]
    public Transform recipeListContainer;
    public GameObject recipeButtonPrefab;
    
    [Header("回合结果")]
    public GameObject roundResultPanel;
    public Text roundResultText;
    public Button nextRoundButton;
    
    [Header("战斗结算")]
    public GameObject battleResultPanel;
    public Text battleResultText;
    public Button continueButton;
    
    private BossBattleSystem bossBattle;
    private BossData currentBoss;
    
    public void StartBossBattle(BossData boss)
    {
        currentBoss = boss;
        bossBattle = new BossBattleSystem(
            GameManager.Instance.gameState,
            new System.Random(),
            GameBalance.Config
        );
        // 显示Boss信息
        bossPortrait.sprite = boss.portrait;
        bossNameText.text = boss.displayName;
        bossDialogueText.text = boss.openingDialogue;
        roundResultPanel.SetActive(false);
        battleResultPanel.SetActive(false);
        LoadRecipeList();
        UpdateScoreDisplay();
    }
    
    private void LoadRecipeList()
    {
        foreach (Transform child in recipeListContainer)
        {
            Destroy(child.gameObject);
        }
        var recipes = GameDatabase.Instance.GetAllRecipes()
            .Where(r => GameManager.Instance.gameState.unlockedRecipes.Contains(r.id))
            .ToList();
        foreach (var recipe in recipes)
        {
            GameObject btnObj = Instantiate(recipeButtonPrefab, recipeListContainer);
            Button btn = btnObj.GetComponent<Button>();
            Text btnText = btnObj.GetComponentInChildren<Text>();
            btnText.text = $"{recipe.displayName}\n基础分: {recipe.baseScore}";
            btn.onClick.AddListener(() => SelectRecipe(recipe));
        }
    }
    
    private void SelectRecipe(RecipeData recipe)
    {
        // 禁用所有按钮
        foreach (Transform child in recipeListContainer)
        {
            child.GetComponent<Button>().interactable = false;
        }
        // 执行回合
        var result = bossBattle.PlayerCook(recipe);
        ShowRoundResult(result);
    }
    
    private void ShowRoundResult(BattleRoundResult result)
    {
        roundResultPanel.SetActive(true);
        string resultText = $"<b>第{result.roundNumber}回合结果</b>\n\n";
        resultText += $"你制作了: {result.playerRecipe.displayName}\n";
        resultText += $"你的得分: <color=green>{result.playerScore}</color>\n\n";
        resultText += $"Boss制作了: {result.bossRecipe.displayName}\n";
        resultText += $"Boss得分: <color=red>{result.bossScore}</color>\n\n";
        if (result.winner == "Player")
        {
            resultText += "<color=green><b>你赢了这回合！</b></color>";
        }
        else if (result.winner == "Boss")
        {
            resultText += "<color=red><b>Boss赢了这回合...</b></color>";
        }
        else
        {
            resultText += "<color=yellow><b>平局</b></color>";
        }
        roundResultText.text = resultText;
        nextRoundButton.onClick.RemoveAllListeners();
        // 检查是否结束
        if (result.roundNumber >= GameBalance.Config.bossRoundCount)
        {
            nextRoundButton.GetComponentInChildren<Text>().text = "查看结算";
            nextRoundButton.onClick.AddListener(ShowBattleResult);
        }
        else
        {
            nextRoundButton.GetComponentInChildren<Text>().text = "下一回合";
            nextRoundButton.onClick.AddListener(() => {
                roundResultPanel.SetActive(false);
                LoadRecipeList();
            });
        }
        UpdateScoreDisplay();
    }
    
    private void ShowBattleResult()
    {
        roundResultPanel.SetActive(false);
        battleResultPanel.SetActive(true);
        bool playerWon = bossBattle.playerTotalScore > bossBattle.bossTotalScore;
        string resultText = "<b>厨艺切磋结束</b>\n\n";
        resultText += $"你的总分: <color=green>{bossBattle.playerTotalScore}</color>\n";
        resultText += $"Boss总分: <color=red>{bossBattle.bossTotalScore}</color>\n\n";
        if (playerWon)
        {
            resultText += "<size=24><color=green><b>胜利！</b></color></size>\n\n";
            resultText += currentBoss.winDialogue;
            AudioManager.Instance?.PlaySFX("victory");
        }
        else
        {
            resultText += "<size=24><color=red><b>失败...</b></color></size>\n\n";
            resultText += currentBoss.loseDialogue;
            AudioManager.Instance?.PlaySFX("defeat");
        }
        battleResultText.text = resultText;
        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(() => {
            UIManager.Instance.GoBack();
        });
    }
    
    private void UpdateScoreDisplay()
    {
        roundText.text = $"回合 {bossBattle.currentRound}/{GameBalance.Config.bossRoundCount}";
        playerScoreText.text = $"你的总分: {bossBattle.playerTotalScore}";
        bossScoreText.text = $"Boss总分: {bossBattle.bossTotalScore}";
    }
}
}//