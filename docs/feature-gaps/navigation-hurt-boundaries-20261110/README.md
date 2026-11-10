# 下一来源边界：导航拒绝解释与NPC受击资源

独立只读补证，不属于此前冻结的10文件或四表17文件。未改生产、未执行原客户端/GS、未增加效果或导航权限。

## 原任务导航不是当前NEW拒绝提示来源

固定jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8的AutoPath.cs和AutoAction.cs，原Git blob现场吻合，身份见附JSON。AutoPath.RunMoveToQuest把任务交给RunMoveToAction，停止旧协程后运行新协程；ExectueMoveToAction逐帧等待AutoAction.IsNeedWaiting，AutoCombatStop时yield break。IsNeedWaiting由不可移动施法或tutorial决定。AutoAction.AutoWayCheck在地图/TID不符或RunAutoFindWay失败时清动作并返回false；所读两源没有当前NEW任务/装备结果未知、其他交互、移动未确认的解释文案。不能将原等待策略搬到现有未知结果门控，后续禁用原因属于NEW可用性改进，应共享原准入结果并保持点击时重核。

## 原NPC11971 hurt资源已有本体，依赖仍未闭合

四表审计确认11971各cast音字段null，spellHurtSfx=sfx_npc_skill06_hit|1。固定原Unity prefab本体264172B/blob e757bb1aac4c89a77f092886d71bfeba2b8661bb，SHA见identity；本体只在准备区保全，不重新提交。含5个ParticleSystem/Renderer、duration1.5/loop0/UseSelfScale0字段。后续战斗路线已用固定 tree/meta Git blob 精确命中并独立校验 4 个 material 和 1 个 mesh，本体合计 29,220 B：GeoSphere001_13.asset、yan_01_add_4.mat、flashd_01_add_2.mat、flashd_02_add_1.mat、light_190_add_retiling_0.mat。身份保全于独立 combat-hurt-meta-audit-20261110/verified-dependencies.json 与 verified-assets.json；纹理与完整消费生命周期仍未闭合，不能用已转换11017/sfx_d_hit替代。材质的 add 名称不证明 Additive 混合，当前核得 shader 指向 UnlitTransparent。原HealthComponent在defender的$hit下子节点1播放，当前ActorView.ResolveSourceSocket支持$hit/1，但这不等于V4玩家受击已有该效果owner。

现有map-original-lfs非.git目录仅见两份map518已核bundle，无.meta或GUID索引；没有触发下载或运行bundle。代码/现有JSON检索未找到这些GUID，不宣称原库缺失。已停止无边界逐项meta获取；只可用固定tree/精确元数据身份补证后取得必要依赖，保持未闭合状态，不能猜路径或借相似资源。

进一步核对AutoWay.RunAutoFindWay:21–49：死亡、不能同步位置、bBiyueSpellMove及NavMesh计算失败只返回false；跟队UpdateFollowAutoWay:238–247的FOLLOW_NOT_FIND文案不是任务日志拒绝原因，不借用为NEW提示。该源blob也现场吻合。
