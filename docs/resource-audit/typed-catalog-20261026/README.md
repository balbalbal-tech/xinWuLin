# 真实 catalog.bundle：SerializedFile / ClassID / Container / PPtr 验证

## 结果

`report.json` 是发布版脚本对用户原件的真实运行证据，不是 UnityFS 目录名称推断：

| 项目 | 已验证值 |
|---|---|
| 原件 | catalog.bundle，795,842 bytes |
| 原件 SHA256 | `e03a6e8dd7d5249e4a49d5b9d5b3fba7c4eda7ce064e8f998b9fdcda32276292` |
| Unity / SerializedFile | 2019.4.40f1 / version 21，little-endian，embedded TypeTree |
| AssetBundle | ClassID142，PathID `1` |
| TextAsset | ClassID49，PathID `6422620557110490046`，name=`catalog` |
| Container | `Assets/AddressableAssetsData/TempCatalogFolder/catalog.json` |
| PPtr | fileID=0；pathID=6422620557110490046；对象表与 UnityPy 本地 deref 身份一致 |
| 提取正文 | 8,540,936 bytes |
| 正文 SHA256 | `046a492d443e277835f5acfabad0e7d1a7db40e7885a2ee4252f32fea01100c2` |
| 正文 Git blob | `c6cffc8e7a5b98ce440ee0f158b4193b85a336d9` |
| 与既有精确 catalog.json | **逐字节相等**；报告 `byte_equal_to_expected_file=true` |

来源 receipt 和原件 hash 见 `source-provenance.json`。原件由项目维护者单独存 source fixture，
本工具/证据目录**不重复包含原 bundle、完整 JSON、venv、wheels 或临时解析输出**。

## 验证结果与可重复运行

- 发布版 `test-results.log`：**20/20 测试通过**，包括重新读取原件和逐字节比较。
- `process-receipt.json`：实际对象解析 exitcode=0，stderr 为空。
- `reject-input-hash-report.json` / `reject-input-hash-process.json`：错误原件 SHA，exitcode=2。
- `reject-text-hash-report.json` / `reject-text-hash-process.json`：错误正文 SHA，exitcode=2。
- `offline-package-verification.json`：7 个锁定包验证及纯 Python wheel 确定性重包通过；无网络/构建执行。

从仓库根目录，使用已准备好的 Python3.12 Linux x86_64 虚拟环境运行。
输入和输出路径必须由调用者明确提供；输出根目录预先创建且不能为 symlink。

```sh
PY=/absolute/path/to/prepared-venv/bin/python
BUNDLE=/absolute/path/to/original/catalog.bundle
EXACT=/absolute/path/to/previously-verified/catalog-exact.json
OUT=/absolute/path/to/existing/output-directory

"$PY" -B tools/jx2res_typed_reader/run_guarded.py "$BUNDLE" \
  --python "$PY" --output-root "$OUT" --run-name catalog-verification-NEW \
  --input-sha256 e03a6e8dd7d5249e4a49d5b9d5b3fba7c4eda7ce064e8f998b9fdcda32276292 \
  --expected-text-sha256 046a492d443e277835f5acfabad0e7d1a7db40e7885a2ee4252f32fea01100c2 \
  --expected-text-bytes 8540936 \
  --expected-git-blob c6cffc8e7a5b98ce440ee0f158b4193b85a336d9 \
  --expected-text-file "$EXACT"

"$PY" -B tools/jx2res_typed_reader/test_reader.py \
  --catalog-bundle "$BUNDLE" --exact-catalog-json "$EXACT" --output-root "$OUT"
```

每次 run-name 必须未存在。若未提供 `--output-root`，输出在工具目录的忽略项 `runs/`。
若未提供 `--python`，使用工具目录下 `.venv/bin/python`，不会自动安装。
若没有既有精确 JSON，可省略 `--expected-text-file` 做固定 hash/Git blob 核验；此时报告不会声称逐字节比较。
测试若不提供三个实物参数，真实输入用例明确 skip；只能报告 **19项通过+1项跳过**，不是20项全过。

消费产物须同时满足 process exitcode=0、failure=null、report status=`typed_indexed`。
失败目录中的任何部分输出都不是已验证资产。PathID 使用十进制字符串，避免 JS 53-bit 截断。

## 精简依赖 profile 与离线安装

解析器来自 [UnityPy 1.25.4 官方 PyPI](https://pypi.org/project/UnityPy/1.25.4/)
和 [UnityPy 上游](https://github.com/K0lb3/UnityPy)。精确 schema 来自原 bundle 的 embedded TypeTree，
不是把 UnityPy 版本号当作 Unity 引擎版本号，也没有生成/下载游戏 schema。

锁文件 `tools/jx2res_typed_reader/requirements.lock` 含 7 包与 SHA256：
UnityPy1.25.4、attrs26.1.0、brotli1.2.1、fsspec2026.9.0、lz44.4.5、Pillow13.0.0、tpk_ar0.2.4。
锁定的是 **CPython3.12 / Linux x86_64** 已验证 wheels，不声称其他平台可直接使用。
官方文件 URL、字节数、SHA256 和 tpk 来源见工具目录 `dependency-provenance.json`。

先明确取得这六个官方 wheel 和 tpk_ar 原始 sdist 到本地目录；本工具**不会替你下载**。
对已经取得的文件，可离线执行：

```sh
WHEELS=/absolute/path/to/existing/wheelhouse
python3.12 -B tools/jx2res_typed_reader/prepare_offline.py --wheelhouse "$WHEELS"
python3.12 -m venv tools/jx2res_typed_reader/.venv
tools/jx2res_typed_reader/.venv/bin/python -m pip install \
  --no-cache-dir --disable-pip-version-check --no-index --no-deps --require-hashes \
  --find-links "$WHEELS" -r tools/jx2res_typed_reader/requirements.lock
```

tpk_ar0.2.4 上游只有10,796-byte sdist，SHA256
`d64897e5a0bcddd58e8a7d4dd922f372da984a0f98bc3b460ec869aab906ee78`。
其8个Python源文件已完整静态审阅；离线脚本逐字节复制源文件、许可证、元数据，
生成确定性 wheel，并要求 wheel hash 与既有锁一致。**不运行 setup.py、build backend 或包内 Python 代码**。
不存在包解析失败后自动安装未知依赖的路径。

**这不是全功能 UnityPy 安装。**为限制执行面，刻意省略 `astc-encoder-py`、`etcpak`、
`fmod-toolkit`、`texture2ddecoder`，不做图像/音频导出。
`dependency-check.log` 的 pip check 因这4项缺失而失败是已知边界；**不能宣称完整依赖检查通过**。
`ttgen` extra 也未安装，TypeTreeGenerator 禁用。将来如需导出，应单独评估依赖，不自动补齐。

## 安全与行为边界

- 显式单文件、只读 bytes 快照；拒绝 `..`、任何输入/输出目录层级的 symlink、特殊文件、内嵌路径穿越。
- 先验证 UnityFS 输入/展开预算；只接收 Unity2019.4.40f1 / SerializedFile21；
  校验重复PathID、对象范围/重叠、type index、embedded TypeTree及root/ClassID一致性。
- 输入64MiB、展开128MiB、对象32MiB、单TextAsset16MiB、正文总计64MiB、50,000对象、
  JSON2MiB、内存768MiB、CPU45s、wall60s、stdout/stderr128KiB。
- UnityPy只得到内存文件系统；禁外部依赖搜索、文件夹/APK/ZIP加载；worker禁socket和子进程。
- 不执行原Lua、APK、MonoBehaviour、游戏DLL；不反射实例化游戏类型；其他未知类只列对象表，不读payload。
- 不调用纹理/网格/音频导出；不改客户端/服务端引擎或系统Python。原件 SHA 在运行后再次核对未变化。
- 这是受限解析方案，**不是任意第三方解析器面对恶意输入的完整安全沙箱证明**。

## 后续引用接口：等待实物，不提前声明导航成功

`reference_index.py` 为 NavMeshData **238**、Mesh43、Sprite213、Texture2D28 准备
`collect_pointers` / `resolve_pointer` 接口；只索引字段路径、fileID、PathID、本地解析或外部未加载状态。
NavMeshData ID238 已与锁定UnityPy枚举回归核对；曾经草稿误写280，现已校正（280实际为NScreenBridge）。

本次 catalog 只有142/49两个对象，以上四类**观察数均为0**。
还没有sceneBundle/原Mesh实物验证；不能声称已解析导航、可走区、几何、纹理或完成游戏内运行时验收。
下一步仅在收到明确sceneBundle或原Mesh输入后继续，不轮询/空转，也不自动下载依赖资源。
