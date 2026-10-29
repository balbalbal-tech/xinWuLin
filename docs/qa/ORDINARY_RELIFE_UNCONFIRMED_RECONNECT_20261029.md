# 原复活窗口：未知结果可重连核对

修复真实体验缺口：原窗口全屏拦输入，过去在复活未知时让玩家“重新连接核对”，却把唯一原按钮禁用、遮住header重连。现在原免费按钮在 **Unconfirmed** 时改为“重新连接／核对生命”，只调用已有Main Connect；不重发Revive、不清authority pending、不本地heal。正常Pending且未超时仍禁连点。点击前重核window generation、transport/local generation、完整scope、life和nonce，旧窗口不能重连新owner。

实际Main state超时仍Pending=true，因此以Unconfirmed恢复路径优先；早期r1冷稿误要求Pending=false，已在编译前审查阻断并保留。最终r2未改任何权威状态规则。

与攻击cue同一次完整Client编译PASS122.070秒，0警告/0错误，Client1271/167refs/10资源/9分析器，Shared215/163/9/8。本图只交这两个UI产品源，不捆另一owner的cue源。实际Client SHA bbede815da2f60d41262f670484e900859fc8727bcfd226aec502aa36db7b61d，Shared35089fac0e15bdb2cc14acd863673a68a8c54d55eec5a932ea3e54b5009bc9c4。

必要原生回归 **14/14 PASS，13.772秒**：保原11，新增正常pending仍拒、实际双true超时下旧owner按钮拒绝、原按钮只重连一次不再Revive并退休窗口。50input pins、9stage+32assets、4Debug DLL前后hash、零ctex、三step0/无错误日志、所有owned PG/双锁已释放。结果SHA c9cf43ddee7f78dac4687bce567406dc3a6c27d5cee61450e2df46178b9c31a3，ordered observations SHA347129dff254620408b3162d7fe531744b0c8482412f543fb062a8b706846077。

范围是受控已接纳display加真实原UI输入/callback，不是制造网络丢包的Main重连整链，不是Windows/栅格截图。已有生产反击Main24/139另列，不重复或扩大其成绩；正常服务器复活权限/HP数据源保持不变。
