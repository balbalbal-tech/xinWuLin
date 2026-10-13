# GS 原位 BYTE count helpers，2026-10-13

## 本阶段交付

六个 Scalar helper 增加 `(int selector, uint value, Span<byte> checker)`，ThreePair 增加 `(int selector, ulong value, Span<byte> checker)`。checker 必须是完整 448 B；所有源写点直接修改同一 view 的 cache、pair WORD 和 `+1bc` BYTE。没有四字节 count 别名、延迟 copyback、mutable observer 或 pair ABI 假设。

旧两文件全部方法体/签名保留。只在原 class 末尾 additive 新增路径；六份小 selector switch 有意复制，避免旧路径重构。九个旧方法 normalized IL 全同，仅规范化两个本次编译程序集名。

- 单 pair：cache → type WORD → value WORD → count BYTE
- 双 pair：high pair/count → cache → low pair/count；严格要求 `5-count>2`
- 三 pair：full64 cache → 0a pair/count → 0e pair/count → 0f pair/count；严格要求 `5-count>3`
- `+1bd..1bf`、全20B物理pair中未使用部分、cache空洞及其它 checker 字节完整保存

NEW 保护仅为长度448、原始count0..5；坏count6..255异常不是原GS损坏对象行为。正常域要求同步串行、无重入/外部别名改写。本阶段不含slot caller、source adapter、Host、NEW32/36、网络接线。

## 已实际验证

独立 oracle 在读取新 production 之前冻结，详见子目录 `gs-byte-count-helper-review-20261013/REPORT.md` 与 `FREEZE.json`。

- 20,016 fixtures / 22,200真实helper calls / 7,412成功append；逐步比较完整448B，9,945,600B全部相同
- 全59 selector、count0..5、unknown/full32 selector、32/64-bit边界、sign-extension、split BYTE、strict capacity、同值重复、stale pairs、非零padding和混合调用
- 实际托管PE的20个MethodDef、raw IL、MVID、CFG及pair地址/值表达式独立复核，source逻辑写序通过；这不是动态逐store trace，也不承诺JIT/原子性/跨线程语义
- 8个真实编译mutants全部有效检出；order-only版本22,200步最终值完全相同，单由独立IL写序检查拒绝
- mutation恢复后重新完整跑：Scalar 11组/14,079,507调用/50,094,729断言；AttributePackets 14组/1,179,894断言；Indexed 7组/76,559,389断言；Reset 8组/17,588,317断言
- 新runner 50,301总断言包含NEW guards/prefix及fixture hash/ID/shape检查。stdout旧标签过宽，不把它全部称作guard/prefix断言
- missing fixture和wrong hash均exit1且不产生actual；成功prefix后NEW拒绝/外部测试读取异常保留既有状态，不外推为原C++异常或fault等价

最终production DLL SHA256：`61a2d69020acff890341e5ac29c6005f2af11d5b7252c2beed31ecca35939a3a`。

实际编译路线是SDK 8.0.425自带Roslyn `csc.dll`，显式163个net8.0/8.0.31本地reference，`/noconfig /nostdlib+ /checked+ /optimize+ /deterministic+`，手工runtimeconfig和等同SDK生成的implicit usings。旧/新核使用同等参数。完整命令、source/ref哈希、实际日志均归档。

**标准csproj构建未完成。** 初次MSBuild路线在baseline后因reviewer报告未授权api.nuget.org请求中断；未重试网络请求，具体触发源未确定。此后改用完全不调用NuGet/MSBuild的本地C#编译。不能将上述PASS写成标准project build PASS。

## 可复现材料

1. `verify-archive.py --out <空目录>`：仅Python重核归档生产actual及8个mutant的完整状态/真实PE/IL。fixture始终以gzip保存，不展开到磁盘。全部gzip原始/压缩双hash列于 `COMPRESSED_ASSETS.json`。
2. 在安装本overlay的完整源码树执行：`python docs/gs-byte-count-helpers-20261013/reproduce.py --sdk <本地dotnet-8.0.425目录> --out <输出目录>`。脚本先核所有source与163 references，再互斥占SDK、直接编译、跑四套旧回归、新fixture及独立IL检查；绝不restore。
3. 紧接上一步可执行 `python docs/gs-byte-count-helpers-20261013/reproduce-mutants.py --sdk <同SDK目录> --out <同输出目录>`；所有mutant写独立输出目录，不修改安装源码。
4. 便携包装脚本本轮做了语法和精确输入 `--dry-run` 校验，**没有再次实际执行**，因为SDK已经移交后续阶段。真正执行过的本地脚本、响应文件身份和命令保存在 `evidence/*.gz`，实际结果来自这些已执行命令。

`UNCHANGED_DEPENDENCIES.json` 精确列出已发布的其它pure-core和旧测试文件，来自安装树的真实源码，不要求已不存在的research目录。只在原研究工作区复现时，可另加 `--workspace-inputs <原workspace>` 使用清单内精确原路径fallback。

归档的 `build_oracle.py` 与 `verify_build_identity.py` 保留独立研究来源；它们的原ELF/工作区路径是历史provenance，并非以上便携验证所需依赖。七个最小asm在 `asm/`，原大ELF不打包、不执行、不仿真。独立verifier自身freeze保持原样，内部同名子目录保证相对freeze路径可复核。
