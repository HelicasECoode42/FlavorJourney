using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace FlavorJourney.UI
{
public class EventUI : UIPanel
{
    [Header("事件显示")]
    public Text eventTitleText;
    public Text eventDescriptionText;
    public Transform choicesContainer;
    public GameObject choiceButtonPrefab;
    
    [Header("结果显示")]
    public GameObject resultPanel;
    public Text resultText;
    public Button continueButton;
    
    private EventData currentEvent;
    private List<Button> choiceButtons = new List<Button>();
    
    public void ShowEvent(EventData eventData)
    {
        currentEvent = eventData;
        // 显示事件信息
        eventTitleText.text = eventData.title;
        eventDescriptionText.text = eventData.description;
        // 清空旧选项
        foreach (var btn in choiceButtons)
        {
            Destroy(btn.gameObject);
        }
        choiceButtons.Clear();
        // 生成选项按钮
        for (int i = 0; i < eventData.choices.Count; i++)
        {
            var choice = eventData.choices[i];
            int choiceIndex = i; // 闭包捕获
            GameObject btnObj = Instantiate(choiceButtonPrefab, choicesContainer);
            Button btn = btnObj.GetComponent<Button>();
            Text btnText = btnObj.GetComponentInChildren<Text>();
            btnText.text = choice.text;
            // 检查是否可选
            bool canChoose = choice.CanChoose(GameManager.Instance.gameState);
            btn.interactable = canChoose;
            if (!canChoose)
            {
                btnText.color = Color.gray;
                // 显示不满足条件的提示
                btnText.text += " (条件不满足)";
            }
            btn.onClick.AddListener(() => OnChoiceSelected(choiceIndex));
            choiceButtons.Add(btn);
        }
        resultPanel.SetActive(false);
    }
    
    private void OnChoiceSelected(int choiceIndex)
    {
        // 禁用所有按钮
        foreach (var btn in choiceButtons)
        {
            btn.interactable = false;
        }
        // 执行选择
        var eventSystem = new EventSystem(new System.Random());
        eventSystem.ExecuteChoice(currentEvent, choiceIndex, GameManager.Instance.gameState);
        // 显示结果
        ShowResult(currentEvent.choices[choiceIndex]);
    }
    
    private void ShowResult(EventChoice choice)
    {
        resultPanel.SetActive(true);
        // 构建结果文本
        string resultMessage = "选择结果：\n";
        foreach (var outcome in choice.outcomes)
        {
            resultMessage += GetOutcomeDescription(outcome) + "\n";
        }
        resultText.text = resultMessage;
        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(() => {
            UIManager.Instance.GoBack();
        });
    }
    
    private string GetOutcomeDescription(EventOutcome outcome)
    {
        return outcome.type switch
        {
            "GainMorale" => $"<color=green>士气 +{outcome.intValue}</color>",
            "LoseMorale" => $"<color=red>士气 -{outcome.intValue}</color>",
            "GainGold" => $"<color=yellow>金币 +{outcome.intValue}</color>",
            "LoseGold" => $"<color=orange>金币 -{outcome.intValue}</color>",
            "GainCollectible" => $"<color=cyan>获得收藏品</color>",
            "UnlockRecipe" => $"<color=purple>解锁新配方</color>",
            _ => outcome.type
        };
    }
}
}