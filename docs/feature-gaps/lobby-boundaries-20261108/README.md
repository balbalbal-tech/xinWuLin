# 复核方式

执行 `python3 docs/feature-gaps/lobby-boundaries-20261108/verify.py /path/to/b40e2c878-checkout`。脚本只读固定列表中的项目源码/文档，要求checkout的HEAD等于审计基线，逐文件验证SHA-256，并检查文档所依赖的关键生产条件。结果输出JSON到标准输出。

这不是游戏行为测试，不会启动服务、读取运行时人物/凭据、修改存档或访问网络。manifest记录的均为审计文件摘要，不包含原始文件副本。
