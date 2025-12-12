using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace FlavorJourney.UI
{
public class MapUI : UIPanel
{
    [Header("地图显示")]
    public Transform nodeContainer;
    public GameObject nodeButtonPrefab;
    public LineRenderer pathLinePrefab;
    
    [Header("状态显示")]
    public Text moraleText;
    public Text goldText;
    public Text dayText;
    
    private Dictionary<MapNode, Button> nodeButtons = new Dictionary<MapNode, Button>();
    
    /// <summary>
    /// 初始化地图显示
    /// </summary>
    public void InitializeMap(List<List<MapNode>> map)
    {
        ClearMap();
        // 生成节点按钮
        foreach (var layer in map)
        {
            foreach (var node in layer)
            {
                CreateNodeButton(node);
            }
        }
        // 绘制连接线
        foreach (var layer in map)
        {
            foreach (var node in layer)
            {
                DrawConnections(node);
            }
        }
        UpdateNodeStates(map);
    }
    
    private void CreateNodeButton(MapNode node)
    {
        GameObject nodeObj = Instantiate(nodeButtonPrefab, nodeContainer);
        // 设置位置（根据node.position转换为屏幕坐标）
        RectTransform rt = nodeObj.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(node.position.x * 150f, node.position.y * 100f);
        // 设置图标（根据节点类型）
        Image icon = nodeObj.transform.Find("Icon").GetComponent<Image>();
        icon.sprite = GetNodeIcon(node.type);
        // 设置按钮事件
        Button button = nodeObj.GetComponent<Button>();
        button.onClick.AddListener(() => OnNodeClicked(node));
        nodeButtons[node] = button;
    }
    
    private void OnNodeClicked(MapNode node)
    {
        if (!node.isVisited)
        {
            GameManager.Instance.EnterNode(node);
        }
    }
    
    /// <summary>
    /// 更新节点可交互状态
    /// </summary>
    public void UpdateNodeStates(List<List<MapNode>> map)
    {
        foreach (var kvp in nodeButtons)
        {
            var node = kvp.Key;
            var button = kvp.Value;
            // 已访问的节点显示为灰色
            if (node.isVisited)
            {
                button.interactable = false;
                button.GetComponent<Image>().color = Color.gray;
            }
            // 当前可访问的节点高亮
            else if (CanReachNode(node))
            {
                button.interactable = true;
                button.GetComponent<Image>().color = Color.white;
            }
            // 不可访问的节点暗淡
            else
            {
                button.interactable = false;
                button.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f);
            }
        }
    }
    
    private bool CanReachNode(MapNode node)
    {
        var currentNode = GameManager.Instance.currentNode;
        if (currentNode == null) return node.type == NodeType.Start;
        return currentNode.children.Contains(node);
    }
    
    /// <summary>
    /// 更新玩家状态显示
    /// </summary>
    public void UpdatePlayerStatus()
    {
        var state = GameManager.Instance.gameState;
        moraleText.text = $"士气: {state.currentMorale}/100";
        goldText.text = $"金币: {state.currentGold}";
        dayText.text = $"第{state.currentDay}天";
    }
    
    private Sprite GetNodeIcon(NodeType type)
    {
        // 从资源加载对应图标
        return Resources.Load<Sprite>($"UI/Icons/Node_{type}");
    }
    
    private void DrawConnections(MapNode node)
    {
        // TODO: 用LineRenderer绘制节点间的连线
    }
    
    private void ClearMap()
    {
        foreach (Transform child in nodeContainer)
        {
            Destroy(child.gameObject);
        }
        nodeButtons.Clear();
    }
    
    protected override void OnShow()
    {
        UpdatePlayerStatus();
    }
}
}
