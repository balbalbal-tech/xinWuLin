# NEW 首段传送入口直线距离提示

本次只扩展 `WorldMapCatalog.DescribePortalRoute` 的只读输出。已有世界地图列表悬停实时回调及详情页“查看路线参考”均消费此函数，无需改动动作分发。当前坐标有效且首段入口差值及范数可表示时显示约数；非有限、未知及溢出不显示数值。距离只属于当前地图到选中首段入口的坐标直线，不累加后续地图各自坐标，不是导航长度、到达证明或传送权限。0距离也不会启动操作。

常规数值保留一位小数；非零小于0.1或至少1e9采用有界科学计数，避免极小值看似精确零及极大值撑长提示。标明坐标单位，不猜测米制换算。原有最少段数、未验证连接数量及首段就近排序不变；服务器逐段复核、原记录身份及范围过滤保留。

## 原版与临时规则边界

这是 NEW 展示改进，不宣称来源客户端具有相同提示、精度或路线算法。来源接续 `docs/map-route-first-entry-distance-20261108`（首段距离排序）、`docs/map-route-distance-recovery-20261108`（稳定范数）及 `docs/map-route-live-tooltip-20261108`（实时只读回调）。没有修改来源地图/入口数据、协议、Host、移动或地图518禁用状态。旧专项结果不是本轮最新main全套实测。

## 验证范围

新 `tests/WorldMapRouteDistanceLabel` 链接实际完整 Catalog 源码，检查3-4-5、0、坐标变化、缺失/非有限坐标、超大/超小数值、溢出、不同显示文化、同图/反向/范围限制、被禁首段、未验证后续段、最近首段选择与原记录身份。纯net8控制台验证，不启动Godot、Main、Host或网络，不验证像素。

运行必须由协调者分配独占窗口，使用 `recovery-2350/runtime.lock`、未修改的 `inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py`，60秒/384MiB总RSS/320MiB单进程预算；磁盘preflight=2415919104B、stop=2281701376B，产物/tmp各32MiB。本轮首次运行通过34项检查、编译零警告/零错误；耗时3.01秒，group峰值315292KiB、单进程峰值164312KiB，无guard触限。disk pre2432299008B、minimum2431848448B、after2431844352B。完整日志副本 `first-01.log.txt`、guard/disk结果与输入SHA256保存在本目录，原日志另行保留。这是改动源码的局部验证，不是最新main整套实测。
