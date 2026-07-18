using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;
using Unity.Physics;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Transforms;

namespace Athomield.AStar.Demos
{
    /// <summary>
    /// 存储代理 Prefab 对应的 ECS Entity 引用，供 GTSpawnerSystem 读取并批量实例化代理。
    /// </summary>
    public struct GTAgentPrefabComponent : IComponentData
    {
        public Entity Value;
    }

    /// <summary>
    /// GroupTarget 场景的代理生成器 Authoring 组件。
    /// 在 SubScene 烘焙阶段将 mAgentPrefab 转换为 ECS Entity 引用，
    /// 由 GTSpawnerSystem 在运行时读取并批量生成持续追踪目标球的代理。
    /// </summary>
    public class GTSpawner : MonoBehaviour
    {
        /// <summary>代理 Prefab（需包含 ASAgentAuthoring 和 ASConstantTargetFollower 所需组件）</summary>
        public GameObject mAgentPrefab;

        public class GTSpawnerBaker : Baker<GTSpawner>
        {
            // 1. 先明确：agentEntity = GetEntity(mAgentPrefab, ...) 拿到的就是ECS 预制原型（Prefab Entity）
            // 这个 agentEntity 本质就是预制模板，后面 EntityManager.Instantiate(agentEntity) 就是批量复制，完全对应你说的「便于后面复制」。
            // 核心作用：只烘焙 1 次，运行时无限复制
            // 烘焙阶段（进 Play / 保存 SubScene）
            // 引擎一次性解析你拖的 GameObject Prefab：
            // 遍历所有子物体、Mesh、碰撞体、所有 Authoring 脚本；
            // 生成一套完整的实体 + 组件模板（agentEntity）；
            // 把这个模板存在 GTAgentPrefabComponent 里永久保存。
            // 运行时生成代理
            // 直接 Instantiate 这个模板，不会再走任何烘焙、不会再解析 GameObject 资源。
            public override void Bake(GTSpawner authoring)
            {
                // WorldSpace：Spawner 自身不需要跟随父节点变换
                var entity = GetEntity(TransformUsageFlags.WorldSpace);
                // Dynamic：代理在运行时会移动，需要动态 Transform
                //GetEntity(GameObject prefab, TransformUsageFlags) 不强制要求预制体挂任何 Authoring 脚本，普通 GameObject/Prefab 也能正常用；
                //但如果你想要预制体实例化后自带 ECS 业务组件（寻路、AI、物理等），就必须给 Prefab 挂载对应 XXXAuthoring 烘焙脚本。
                var agentEntity = GetEntity(authoring.mAgentPrefab, TransformUsageFlags.Dynamic);

                var prefCom = new GTAgentPrefabComponent()
                {
                    Value = agentEntity,
                };

                AddComponent(entity, prefCom);
            }
        }
    }
}
