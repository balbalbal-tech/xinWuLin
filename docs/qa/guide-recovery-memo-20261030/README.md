# 普通1206根恢复：单次Open内已验证snapshot复用候选

本候选不改变选角权限或事务：`Select → Inspect` 与 `OpenGameplay → Open` 两次完整Open均保留，入场30秒期限不提高。只在ordinary-life、含Guide1206、且无prototype/map/family扩展的配置下，复用同一次Open中已完整Decode成功的不可变snapshot。

缓存是Open局部闭包、最多512项。键包含规范aggregate文件路径、expected aggregate SHA、完整解析commit record的规范序列化SHA；每次查找前仍对本次实际读入root字节计算并比较expected SHA。失败不会进入缓存。每一遍历史仍读取commit与root字节、执行原hash链／scope／transition／Guide／death等检查；重复的完整Decode可直接采用该Open此前验证成功的相同snapshot。达到512项之后走原解码，不改变存档配额。之后的Open使用全新缓存并重新读取依赖。

同一次Open中，已成功验证的内容寻址map/death依赖不再因重复Decode再次读取；不宣称对外部进程在同一次受lease保护的Open期间非法改写文件，维持原来的重复检测机会。跨Open的篡改、删除、foreign根和proof改变必须照旧拒绝。没有跨Open缓存、FileInfo持久缓存或quota捷径。

## 范围与实测

三个产品文件：FreshCombatQuestStore、LevelTransactions、GenericRootTransactions。旧其它profile传参语义保留；不动marker、任务规则、CAS、死亡证据、Read/Confirm权限或目录API。

原Aggregate csproj构建通过。单独benchmark复制旧53fa Host依赖闭包，仅在独立new目录替换新Store DLL f017300b；原slowrepro87个DLL已前后hash核验未变。

同一个298-root／622安全JSON fixture，各跑两次独立Open：

- 旧37e430：14.399／14.686秒。
- 新f017300b：8.946／7.520秒。
- 两端返回完全相同root297／aggregateSHA、XP920、HP50、GuideVisit1，原fixture与克隆JSON不变。
- 峰值RSS旧204080KiB，新246448KiB；均在既定上限内。

这不是完整Host重编译，也不替代最终真实Main09在原30秒门槛内成功。独立crossOpen11负例通过（17.3秒）；现有Store74在仅替换新Store DLL的独立闭包重跑通过（20.06秒）。证据见 `store/guide-open-cache-negatives/PUBLICATION_MANIFEST.json`。最终完整Host／Client及真实Main09仍待完成，当前发布保持HOLD。
