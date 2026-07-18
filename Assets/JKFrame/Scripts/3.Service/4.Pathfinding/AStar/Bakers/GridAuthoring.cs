using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Entities.UniversalDelegates;
using Unity.Mathematics;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace Athomield.AStar
{
    
    public class GridAuthoring : MonoBehaviour
    {
        [Header("Grid")]
        /// 网格总尺寸 X宽度 Y深度
        public Vector2 mGridSize;

        /// <summary>
        /// 每个节点边长
        /// </summary>
        public float mNodeSize;


        //不可通行节点的物理层，此层碰撞体覆盖节点会标记为不可通信
        public LayerMask InaccessibleNodes;

        //惩罚节点的物理层(惩罚区域层)，此层碰撞体覆盖的节点会增加寻路代价
        public LayerMask PenaltyNodes;

        [Tooltip("Max number of pathfinding operations to calculate per frame")]
        /// <summary>每帧最多执行的寻路操作数（防止大量请求同帧导致卡顿）</summary>
        public int MaxPathfindingOpsPerFrame;

        [Tooltip("What to do when agent and target point are inaccessible to each other")]
        /// <summary>起点与终点位于不同岛屿时的处理策略</summary>
        public DifferentIslandsPolicy DifferentIslandsPolicy;

        [Tooltip("if target is an inaccessible node, how far to to look for an accessible node in a radial direction (best between 10-20 increasing with grid density)")]
        /// <summary>目标节点不可通行时，BFS 搜索可通行节点的最大范围（推荐 10-20）</summary>
        public int TargetInaccessibleSearchTolerance;



        /// <summary>
        /// Baker 内部类：将GridAuthoring 参数烘焙为ECS单例组件，并初始化网格节点数据
        /// </summary>
        public class GridBaker: Baker<GridAuthoring>
        {
            public override void Bake(GridAuthoring authoring)
            {
                var entity=GetEntity(TransformUsageFlags.Dynamic);
                //根据网格尺寸和节点大小 计算节点数量
                ASGrid grid=new ASGrid
                {
                  NodeXCount=(int) math.round(authoring.mGridSize.x/authoring.mNodeSize),
                  NodeYCount=  (int) math.round(authoring.mGridSize.y/authoring.mNodeSize),
                  NodeSize=authoring.mNodeSize,
                  InaccessibleLMIndex=authoring.InaccessibleNodes.value,
                  PenaltyLMIndex=authoring.PenaltyNodes.value,
                  DifferentIslandsPolicy = authoring.DifferentIslandsPolicy,
                  TargetInaccessibleSearchTolerance = authoring.TargetInaccessibleSearchTolerance
                };

                ASPathfindingParameters pathfindingParameters = new ASPathfindingParameters()
                {
                    MaxPathfindingOpsPerFrame = authoring.MaxPathfindingOpsPerFrame
                };
                //添加Grid核心组件
                AddComponent(entity,grid);
                AddComponent(entity,pathfindingParameters);
                // 添加各种缓冲区（初始为空）
                AddBuffer<ASPathfindingOperationsBuffer>(entity);  // 寻路请求队列
                AddBuffer<ASNodeIslandIDBufferComponent>(entity);  // 岛屿 ID 缓冲区
                //初始化节点数组
                DynamicBuffer<ASGridNodesBufferComponent> nodes=AddBuffer<ASGridNodesBufferComponent>(entity);
                nodes.Length=grid.NodeXCount*grid.NodeYCount;

                int d=grid.NodeXCount>grid.NodeYCount?grid.NodeXCount:grid.NodeYCount;

                for(int x = 0; x < grid.NodeXCount; x++)
                {
                    for(int y = 0; y < grid.NodeYCount; y++)
                    {
                        //创建默认节点(可通行，无惩罚，G/H 代价为0)
                        ASNode newNode=new ASNode()
                        {
                            X=x,
                            Y=y,
                            IsAccessible=true,
                        };

                        //根据主轴选择索引方式(保证数组紧凑)
                        int index;
                        if(grid.NodeXCount>grid.NodeYCount)
                            index=x+y*d;
                        else index=y+x*d;
                        
                        nodes[index]=new ASGridNodesBufferComponent{Node=newNode};
                    }
                }


            }

        }    


    }

}
