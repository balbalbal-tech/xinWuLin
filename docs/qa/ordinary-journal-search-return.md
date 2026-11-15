# NEW 任务日志：从列表返回搜索

仅在当前可见日志行具有焦点时处理非重复 Ctrl+F；无 Alt/Meta/Shift、无 IME 组合时，聚焦现有搜索框并选中现有文字。不改词、筛选、任务/历史选择、Tab 顺序，不触发交谈或任务请求。

源码围栏保留当前 owner/generation/history revision/render epoch、精确面板/搜索框/行引用；AcceptEvent 和 GrabFocus 后再次验证，SelectAll 为最后操作。旧行或换页后的回调不继续写新面板。

## 实际验证
- 源 SHA256：`17fa701f345273c6f25165fc691f969c856a6947b7a8d2d859a1b2c0812705eb`。
- 2026-11-15 09:29:14.266837 UTC 起，63.719 秒，完整 Client 类型编译 csc=0；1684 个 C# 源、1857 个固定输入全部未变，进程组无残留。0 warning/error，12 条既有 CS9258 info，stderr 空。
- 输入清单 SHA256：`cfb707c3eac13d19660fff5cca48b197bccfbc88ad0f4910a1b439fe74fc2645`；产物 SHA256：`8742e66a3cdc0f0b9ad6357e7b8b7b64ffed0c2cea03db3ecf4dc6f8eed54df7`，未执行。
- 联合图基于绷带使用整合图，另含独立路点撤销；本包不含其源码，也不据联合编译声称其他功能已发布。

未运行原生 UI、真实焦点/IME/模板布局或联机验收；类型编译与源码检查不等于这些验收。
