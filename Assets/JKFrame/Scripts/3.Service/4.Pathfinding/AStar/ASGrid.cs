using System;
using System.Collections;
using System.Collections.Generic;
using Athomield.AStar;
using Unity.Entities;
using Unity.Entities.UniversalDelegates;
using UnityEngine;



    /// <summary>
    /// 不同岛屿（Island）间的寻路策略枚举。
    /// 岛屿是指由不可通行节点隔开的相互独立的可通行区域
    /// </summary>
    public enum DifferentIslandsPolicy
    {
        /// <summary>起点与终点不在同一岛屿时，不进行寻路计算（直接放弃）</summary>
        DontPath,

        /// <summary>
        /// 起点与终点不在同一岛屿时，寻路到起点所在岛屿上距目标最近的节点。
        /// 警告：在代理数量多、网格密集时性能消耗较大，不推荐使用
        /// </summary>
        GoToClosest
    }
  public struct ASGrid : IComponentData
{

    /// <summary>
    ///  X方向的节点数量
    /// </summary>
    public int NodeXCount;

    /// <summary>
    ///  Y方向的节点数量
    /// </summary>
    public int NodeYCount;

    /// <summary>
    /// 总的节点数量
    /// </summary>
    public float NodeSize;

    /// <summary>
    /// 网格刷新触发标志。 添加或移动障碍物/惩罚区域后
    /// 将此值设为true，以重新扫描网格节点可通行性
    /// </summary>
    public bool RefreshGrid;

        /// <summary>
    /// 不可通行层的LayerMask值(int 类型)
    /// 此层上的碰撞体会将对应节点标记位IsAccessible=false
    /// </summary>
    public int InaccessibleLMIndex;

    /// <summary>
    /// 惩罚层的Layermask值(int 类型)
    /// 此层上的碰撞体会给节点增加Penalty，使寻路算法尽量绕开该区域
    /// </summary>
    public int PenaltyLMIndex;

    /// <summary>
    /// 岛屿刷新触发标志。网格刷新后由系统自动置为 true，
    /// 触发 CheckNodeIslandSystem 重新计算连通区域
    /// </summary>
    public bool RefreshIslands;   

     /// <summary>
     /// 当起点和终点分属不同岛屿时的处理策略。
     /// 详见 DifferentIslandsPolicy 枚举
     /// </summary>
    public DifferentIslandsPolicy DifferentIslandsPolicy;

        /// <summary> 寻路相关参数
        /// 目标节点不可通行时，BFS 搜索最近可通行节点的范围上限（节点数）。
        /// 推荐值：10-20，随网格密度增大而适当增大
        /// </summary>
    public int TargetInaccessibleSearchTolerance;

        /// <summary>
        /// 每个代理在 RVO 避障时最多考虑的邻居数量。
        /// 推荐值：4-10，值越大避障越精确但性能消耗越高
        /// </summary>
    public int AvoidanceNeighbours;
    

}

    /// <summary>
    /// 寻路性能参数组件，与 ASGrid 同挂载在 Grid Entity 上
    /// </summary>
    public struct ASPathfindingParameters : IComponentData
    {
        /// <summary>
        /// 每帧最多执行的寻路操作数量。
        /// 限制此值可以防止单帧内大量寻路请求导致卡顿（时间分片）
        /// </summary>
        public int MaxPathfindingOpsPerFrame;
    }


/// <summary>
/// 网格节点缓冲组件
/// </summary>
[InternalBufferCapacity(0)]
public struct ASGridNodesBufferComponent : IBufferElementData
{
    /// <summary>
    /// 该位置的网格节点数据
    /// </summary>
    public ASNode Node;
}

/// <summary>
/// 单个网格节点的数据结构，实现了IHeapItem接口 以支持最小堆排序
/// </summary>
public struct ASNode : IEquatable<ASNode>,IHeapItem<ASNode>
{
    /// <summary>
    /// 表示是否可通行，既是否被障碍物所阻挡
    /// </summary>
    public bool IsAccessible;

    /// <summary>
    /// 节点在网格中的x坐标
    /// </summary>
    public int X;

    /// <summary>
    /// 节点在网格中的Y坐标
    /// </summary>
    public int Y;

    /// <summary>
    /// G代价 从起点到此节点的实际移动代价(含地形惩罚)
    /// 直线移动代价为10   斜线移动代价为14
    /// </summary>
    public int GCost;


    /// <summary>
    ///  H 代价：此节点到目标节点的启发式估计代价(曼哈顿/切比雪夫混合启发)
    ///  H=14*min(dx,dy)+10*abs(dx-dy)
    /// </summary>
    public int HCost;

  /// <summary>
  /// 地形惩罚值，由CheckObstaclesSystem 高斯模糊后写入
  /// 值越大，A*算法越倾向于绕开该节点(但不是不可通行)
  /// </summary>
    public int Penalty;

        /// <summary>
        /// A* 回溯路径时使用：记录父节点在 Nodes 数组中的一维索引，
        /// 寻路完成后通过此链依次回溯直到起点
        /// </summary>
        public int PreviousNodeIndex;

    /// <summary>此节点在最小堆数组中的索引（由堆自动维护）</summary>
    public int HeapIndex;
    // 实现 IHeapItem 接口，使 NativeMinHeap 可以读写此节点的堆索引
        int IHeapItem<ASNode>.HeapIndex { get => HeapIndex; set => HeapIndex = value; }

        /// <summary>
        /// 堆排序比较函数：按 F 代价（G+H）升序排列，F 相同时按 H 升序。
        /// 返回负值表示 this 应排在 _other 前面（最小堆语义下优先级更高）
        /// </summary>
        public int CompareTo(ASNode _other)
        {
            int compare = GridUtility.NodeFCost(this).CompareTo(GridUtility.NodeFCost(_other));
            if (compare == 0)
            {
                compare = HCost.CompareTo(_other.HCost);
            }

            return -compare; // 取反使 F 最小的节点具有最高优先级
        }





  public bool Equals(ASNode other)
  {
    return X==other.X&&Y==other.Y;
  }


/// <summary>
/// 调式输出该节点的F代价
/// </summary>
/// <returns></returns>
  public override string ToString()
  {
    return (GCost+HCost).ToString();
  }


    /// <summary>
    /// 哈希值 将X，Y坐标编码为单个整数，用于NativeHashSet的快速查找
    /// 通过位运算将Y的高低16位分别异或到不同位置，降低碰撞概率
    /// </summary>
    /// <returns></returns>
  public override int GetHashCode()
  {
    return X^(Y<<16)^(Y>>16);
  }

}
    /// <summary>
    /// 岛屿 ID 缓冲组件，与 ASGridNodesBufferComponent 索引对应。
    /// 相同 IslandID 的节点属于同一连通区域（岛屿），
    /// 由 CheckNodeIslandSystem 通过 BFS/DFS 填充
    /// 对于InternalBufferCapacity 特性的解释内部内存（Internal）：和实体 Archetype 块放在一起，固定预分配 N 个元素，N 就是括号里的值；
    /// 外部堆内存（Heap）：当数组长度超过 N 时，额外在堆上开一块内存存溢出元素。
    /// </summary>
    [InternalBufferCapacity(0)]
    public struct ASNodeIslandIDBufferComponent : IBufferElementData
    {
        /// <summary>该节点所属岛屿的编号（从 0 开始递增）</summary>
        public int IslandID;
    }


