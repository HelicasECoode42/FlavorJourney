using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

namespace FlavorJourney.UI
{
/// <summary>
/// UI管理器 - 控制所有UI面板的显示和切换
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    [Header("UI面板引用")]
    public MapUI mapUI;
    public GatheringUI gatheringUI;
    public EventUI eventUI;
    public NightMarketUI nightMarketUI;
    public BossUI bossUI;
    public SettingsUI settingsUI;
    
    private Stack<UIPanel> panelStack = new Stack<UIPanel>();
    
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    /// <summary>
    /// 显示面板
    /// </summary>
    public void ShowPanel(UIPanel panel, bool addToStack = true)
    {
        if (panel == null) return;
        if (panelStack.Count > 0 && addToStack)
        {
            panelStack.Peek().Hide();
        }
        panel.Show();
        if (addToStack)
        {
            panelStack.Push(panel);
        }
    }
    
    /// <summary>
    /// 返回上一个面板
    /// </summary>
    public void GoBack()
    {
        if (panelStack.Count <= 1) return;
        var current = panelStack.Pop();
        current.Hide();
        if (panelStack.Count > 0)
        {
            panelStack.Peek().Show();
        }
    }
    
    /// <summary>
    /// 显示确认对话框
    /// </summary>
    public void ShowConfirmDialog(string title, string message, Action onConfirm, Action onCancel = null)
    {
        // TODO: 实现通用对话框
    }
}

/// <summary>
/// UI面板基类
/// </summary>
public abstract class UIPanel : MonoBehaviour
{
    [SerializeField] protected CanvasGroup canvasGroup;
    
    public virtual void Show()
    {
        gameObject.SetActive(true);
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }
        OnShow();
    }
    
    public virtual void Hide()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        gameObject.SetActive(false);
        OnHide();
    }
    
    protected virtual void OnShow() { }
    protected virtual void OnHide() { }
}
}