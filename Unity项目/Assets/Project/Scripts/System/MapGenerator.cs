using System;
using System.Collections.Generic;
using UnityEngine;

namespace FlavorJourney.RogueLite
{
    /// <summary>
    /// MapGenerator 负责根据 GameBalance 配置随机生成 Rogue-lite 地图。
    /// 地图结构：多层（layers），每层包含若干节点，每个节点可连接到下一层的多个节点。
    /// 节点类型：Start / Gathering / Event / Town / Boss
    /// </summary>
    public class MapGenerator
    {
        private int seed;
        private System.Random rng;
        private GameBalanceConfig balance;

        public MapGenerator(int seed, GameBalanceConfig balance)
        {
            this.seed = seed;
            this.balance = balance;
            rng = new System.Random(seed);
        }

        /// <summary>
        /// 生成整个区域的地图（用于 Exploration 场景）
        /// </summary>
        public List<List<MapNode>> GenerateRegionMap(int regionLevel)
        {
            int layers = balance.layersPerRegion;
            var map = new List<List<MapNode>>();

            // 1. 创建 Start 节点
            var startLayer = new List<MapNode>();
            var startNode = CreateNode(NodeType.Start, 0, 0);
            startLayer.Add(startNode);
            map.Add(startLayer);

            MapNode previousNode = startNode;

            // 2. 生成中间层
            for (int layerIndex = 1; layerIndex < layers - 1; layerIndex++)
            {
                var layer = GenerateLayer(layerIndex);
                map.Add(layer);

                // 建立连接
                ConnectLayers(map[layerIndex - 1], map[layerIndex]);
            }

            // 3. Boss 层（最后一层只有一个节点）
            var bossLayer = new List<MapNode>();
            var bossNode = CreateNode(NodeType.Boss, layers - 1, 0);
            bossLayer.Add(bossNode);
            map.Add(bossLayer);

            // 连接倒数第二层 → Boss
            ConnectLayers(map[layers - 2], bossLayer);

            return map;
        }

        /// <summary>
        /// 生成一个地图层（多个节点）
        /// </summary>
        private List<MapNode> GenerateLayer(int layerIndex)
        {
            int count = rng.Next(balance.minNodesPerLayer, balance.maxNodesPerLayer + 1);
            var layer = new List<MapNode>();

            for (int i = 0; i < count; i++)
            {
                NodeType type = RollNodeType();
                var node = CreateNode(type, layerIndex, i);
                layer.Add(node);
            }

            return layer;
        }

        /// <summary>
        /// 按权重随机节点类型
        /// </summary>
        private NodeType RollNodeType()
        {
            int roll = rng.Next(0, 100);

            if (roll < 45) return NodeType.Gathering;   // 45%
            if (roll < 70) return NodeType.Event;       // 25%
            if (roll < 90) return NodeType.Town;        // 20%
            return NodeType.Gathering;                 // 默认回退
        }

        /// <summary>
        /// 创建节点
        /// </summary>
        private MapNode CreateNode(NodeType type, int layer, int index)
        {
            return new MapNode
            {
                type = type,
                layer = layer,
                index = index,
                isVisited = false,
                position = new Vector2(index, -layer),  // UI 自行转换坐标
                children = new List<MapNode>()
            };
        }

        /// <summary>
        /// 建立层间连接：上一层的节点随机连接到下一层的 1~3 个节点
        /// </summary>
        private void ConnectLayers(List<MapNode> parentLayer, List<MapNode> childLayer)
        {
            foreach (var parent in parentLayer)
            {
                int minC = balance.nodeConnectionRange.x;
                int maxC = balance.nodeConnectionRange.y;
                int connectionCount = rng.Next(minC, maxC + 1);

                for (int i = 0; i < connectionCount; i++)
                {
                    var child = childLayer[rng.Next(childLayer.Count)];
                    if (!parent.children.Contains(child))
                    {
                        parent.children.Add(child);
                    }
                }
            }
        }
    }
}
