# slot5独立oracle设计（设计，不是已执行的production验证）

## 边界与观察面

只按静态已闭合源契约推导参考行为，不执行/加载/仿真原ELF，不复用候选实现来生成期望。实现后的验证器应独立建模这些观察面：

1. checker完整0x1c0 bytes前后镜像，包含所有无关cache、padding、5个pending物理槽和count；sentinel值用于检查没有多写或擦除旧尾部。源caller读取域不要求新ABI暴露这些offset。
2. 按执行顺序记录外部来源读取：outer flag、inner flag、index、global/pool获取、pool count、pool array、entry、17个attribute各次读取、owner DWORD各次读取。owner解析仅一次；第4项第二读仍是同一owner。
3. 分别记录cache读取、source局部保存/复用、helper尝试(完整raw32 selector/value/count)、成功写入顺序。不能只比最终pairs，否则读序、单/二读以及拒绝项source多读会漏检。
4. oracle输出诊断stop reason或invalid-read marker，仅作为NEW测试工具输出，不宣称原callerABI有此返回码。

正常源模型使用惰性读取序列：只在对应原读取到达时消耗输入。attribute每项最多一次；owner字段判异才消耗第二值。不能预先把全部来源聚合成snapshot。模型的Reader是NEW测试读端口，原二进制没有nativecallback。

## 正常域与非法来源

正常helper count是0..5，来源raw32无限制。checker为串行且所有实际触达读均有效；helper执行期间外部不得突变checker。signed count80..ff不属于安全内存模型，测试应标明被适配层拒绝或unsupported，不把这种拒绝归给原helper。

以invalid-read marker建模null owner：flag0、innerflag0、index负值/越界、array entry null等路径均可能留下null。如果走到stage4，返回测试模型的“源前置条件失败”而不是成功空操作；不要实际对地址0解引用，也不要执行原代码。若stage1..3已helper拒绝，则本次不会抵达owner read。验证两条trace都很重要。

## Oracle算法纲要

- owner=null；惰性读outer flag。非零才执行resolver，并重新读inner flag；如非零再依次index/global/pool、按signed index/count做合法范围读取，得到owner。
- 按CONTRACT.json的18项顺序处理。
- 属性项：读一次raw32到局部，然后读指定cache；WORD按signed16扩展，DWORD完整raw32。相等下一项；不同用该局部值调用helper。
- owner项：先读cache32，再读owner DWORD比较；不同再次读owner DWORD，该第二值用于helper。
- helper先signed count<=4；selector47还要求5-count>2。失败无写，caller停止。成功照源写序写cache/pending/count。最后项不论helper结果均结束，不比较一个虚构bool返回。
- 所有低16/高16取自raw32位型；没有checked overflow、饱和、source16化、去重或自动清pending。

## 用例族（具体矩阵见ORACLE_SCENARIOS.json）

A. 每项单独变化 × count0..5；前项全相等，正常owner。scalar count0..4成功/5拒绝；owner双pair0..2成功/3..5拒绝。失败项仍完成所有规定source读取，后项无读取。

B. 每项相等 × count0..5。始终无helper尝试且继续剩余项；count5不应成为caller入口拒绝。

C. 16个WORD cache的规范与非规范raw32边界。先成功、模拟外层flush仅清count/pending、再次访问；规范值应收敛，非规范值反复追加。该flush是外层测试安排，绝不能隐藏在slot5实现内。

D. selector44的高16-only变化；完整DWORD cache变化，一次单pair发低16，下次稳定不发。对照owner selector47必须两对且高在前。

E. owner分歧：cache10，first11/second10仍追加10；first11/second12发送12；first10/second poison不应消耗第二值。容量拒绝仍消耗second；不重新resolver。

F. source/cache顺序：attribute getter的受控测试hook改变其cache后，比较应看到更新后的cache；owner first source hook改变cache后，当前比较仍使用先前读到的EDX。此故障注入只验证顺序，不宣称原系统支持并发/重入。

G. owner解析各分支及invalid-read路径：outerflag0仅一次flag；outer非0/inner0两次flag且无index；index负值global/pool加载仍发生但pool count不读；index0合法；index>=signed count不读array/entry；null entry抵达stage4为invalid read。相同null情况也要配stage1..3早停避免误报必然触达。

H. helper写序、全镜像不变/前缀保留、count3的严格double拒绝、old pending尾部保留、最后项失败没有额外读取。

I. full/partial reset再比较：full清18项；partial保持18项原值。full后source0/cache0不产生虚构同步。

J. NEW保护边界单列：invalid NPC/pool/array/owner handle、negative count、Host未绑定必须给“未接/非法输入”的真实状态；不得用常量0、dummy owner、剩余14项stub或成功bool掩盖。此族属于适配层保护测试，不计入原GS正常域一致性。

## 采用条件

独立审阅源契约后可实现完整隔离caller。候选实现必须通过全checker bytes、source/cache trace、helper尝试和write-order核对，输出用例族覆盖计数与每一失败的预期/实际差异。此文件只提供设计，未运行这些用例、未声称Host或Unity翻译已证。
