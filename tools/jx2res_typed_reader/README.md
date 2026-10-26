# Unity Bundle 只读对象索引（精简锁定 profile）

实现和验证边界见 [实物验证说明](../../docs/resource-audit/typed-catalog-20261026/README.md)。
入口 `run_guarded.py` 接收明确输入文件，绝不自动安装依赖、下载 schema、执行游戏代码。
`prepare_offline.py --wheelhouse PATH` 只核验已经取得的锁定包并重包纯 Python tpk_ar。

目录中的 `.venv/`、`wheelhouse/`、`runs/` 和缓存均不进入 Git。
外部运行结果可通过 `--output-root` 放在仓库之外的已存在普通目录。
