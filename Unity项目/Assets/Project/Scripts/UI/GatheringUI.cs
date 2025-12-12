using UnityEngine;
using UnityEngine.UI;

namespace FlavorJourney.UI
{
public class GatheringUI : UIPanel
{
    [Header("选择界面")]
    public Text descriptionText;
    public Button highRiskButton;
    public Button lowRiskButton;
    public Text highRiskText;
    public Text lowRiskText;
    
    [Header("结果界面")]
    public GameObject resultPanel;
    public Text resultTitleText;
    public Text resultDetailsText;
    public Transform rewardContainer;
    public GameObject rewardItemPrefab;
    public Button continueButton;
    
    private MapNode currentNode;
    
    protected override void OnShow()
    {
        resultPanel.SetActive(false);
        // 显示当前难度
        var difficulty = GameBalance.Config.baseDifficulty +
            (GameManager.Instance.gameState.currentRegion - 1) *
            GameBalance.Config.difficultyPerRegion;
        descriptionText.text = $"你来到一片未知的区域...\n当前士气: {GameManager.Instance.gameState.currentMorale}\n判定难度: {difficulty}";
        // 计算成功率显示
        float morale = GameManager.Instance.gameState.currentMorale;
        float baseRate = morale / (morale + difficulty);
        highRiskText.text = $"冒险探索\n成功率: {(baseRate * 0.7f):P0}\n奖励: 3个食材";
        lowRiskText.text = $"谨慎寻找\n成功率: {baseRate:P0}\n奖励: 1个食材";
        // 绑定按钮
        highRiskButton.onClick.RemoveAllListeners();
        highRiskButton.onClick.AddListener(() => OnChoiceClicked(true));
        lowRiskButton.onClick.RemoveAllListeners();
        lowRiskButton.onClick.AddListener(() => OnChoiceClicked(false));
    }
    
    private void OnChoiceClicked(bool isHighRisk)
    {
        // 禁用按钮防止重复点击
        highRiskButton.interactable = false;
        lowRiskButton.interactable = false;
        // 执行判定
        var checkSystem = new CheckSystem(GameManager.Instance.gameState, new System.Random());
        var result = checkSystem.PerformGatheringCheck(
            GameManager.Instance.gameState.currentRegion,
            isHighRisk
        );
        // 显示结果
        ShowResult(result);
    }
    
    private void ShowResult(GatheringResult result)
    {
        resultPanel.SetActive(true);
        if (result.success)
        {
            resultTitleText.text = "寻觅成功！";
            resultTitleText.color = Color.green;
            resultDetailsText.text = $"判定成功！（成功率{result.finalSuccessRate:P0}，骰出{result.roll:F2}）";
            // 显示获得的食材
            foreach (var ingredient in result.rewards)
            {
                GameObject rewardItem = Instantiate(rewardItemPrefab, rewardContainer);
                rewardItem.transform.Find("Icon").GetComponent<Image>().sprite = ingredient.icon;
                rewardItem.transform.Find("Name").GetComponent<Text>().text = ingredient.displayName;
                // 添加到库存
                GameManager.Instance.gameState.AddIngredient(ingredient.id);
            }
        }
        else
        {
            resultTitleText.text = "寻觅失败...";
            resultTitleText.color = Color.red;
            resultDetailsText.text = $"判定失败...（成功率{result.finalSuccessRate:P0}，骰出{result.roll:F2}）\n士气 -{GameBalance.Config.gatheringFailMoralePenalty}";
        }
        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(() => {
            UIManager.Instance.GoBack();
        });
    }
}
}