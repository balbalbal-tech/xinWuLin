# 传送入口窄屏布局独立候选，首次验证通过

基于已合成unknown/hash/bounds View的独立布局patch，生产未改。560宽的实测trace显示入口HBox最小467宽，Panel最小567，未知说明实际只有1px宽、1845px高；focus和pending resize均空，不是焦点延迟策略。

仅CompactLayout使用VBox整行，上层HBox保留icon与原17号Wrap label，下层HFlow承载原三个按钮；宽布局仍原HBox。按钮仍在原row创建，原CanLocatePortal/locate/preview/action创建至tooltip完整代码块逐字不变，随后只把三个控件Reparent到流式子容器。preview闭包仍捕获原整行，其他callback/owner/Disabled/RequestPortal未改，筛选仍关联整行。没有隐藏动作、删说明或缩字体。说明不再和三个按钮争抢横向空间，但实际尺寸仍待native验收，不能把静态结构推导冒称已验证。

旧97、combined-01和combined-diagnostic的实际源码/配置/PE/PDB/receipt/日志均在测试工程相应snapshot内独立保全；源码hash可核。累计约5.26MB，资产继续symlink，不复制完整资源。原同目标60s/group768/process512、32MiB累计cap和disk/runtime.lock不变。

Probe按新整行节点定位label；保留原Panel<=560断言和全部查询/权限门测试，新增unknown label宽至少200、高小于400且容纳全部文本行，三个原按钮滚入视野后rect完整落入560×800。不通过点击按钮来改变布局。新combined-layout前缀输出，首次结果如下。该布局patch作为unknown/hash之外的独立提交候选。

## 首次结果

组合当前33源原生149项通过，exit0、bounded_failure=null，0 warning / 0 error，12.05秒，group422152KiB/process270612KiB，累计输出5447680B，原预算未变且无触限。源/原资产运行前后不变，prepared pins与三份历史快照全部通过校验，runtime.lock结束后实际获取/释放确认空闲。日志、receipt、PASS、geometry和native-text独立保存在本目录。

实际覆盖#查询/现代原型与角色、未知入口和owner/旧回调、两次合法请求，以及560宽Panel/说明/按钮geometry。角色筛选是OptionButton事件接线检查，不声称原生鼠标菜单操作。不是像素、Main或服务端验收；生产patch仍未应用，旧组合两次失败证据不被此次通过覆盖。
