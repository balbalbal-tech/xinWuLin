# 由原指令独立派生的字节黄金值

这些固定 literal 先根据归档 asm 的字段位置和原固定表手工列出，再独立解码复核长度、ID和每对内容。它们不是调用 C# 编码器生成；源码及测试通过本身也不是原版等价证明。原始证据的字节来源另由 `verify_evidence.py` 对原 ELF 复核。

## 普通应用消息

`0x64c290..0x64c2a1`：长度 `((N-1)<<2)+13`，即 `9+4N`。
`0x64c2be/2cd/2e3`：偏移 0 写34，偏移1写32位长度减1，偏移5写32位NPC原始ID。
`0x64c312/337`：偏移9+4i写type WORD，偏移11+4i写value WORD。x86小端，无独立N字段。

NPC原始ID `0x89abcdef` 写为 `ef cd ab 89`；以下pairs有意包含未知type、最高位和0，不推测业务枚举：
`(0x0a0b,0x1234),(0xabcd,0x8000),(0xffff,0xffff),(0,0),(0x81,0xabcd)`。

|N|总字节数|完整消息hex，空格仅分隔字段|
|---|---|---|
|1|13|34 0c000000 efcdab89 0b0a3412|
|2|17|34 10000000 efcdab89 0b0a3412 cdab0080|
|3|21|34 14000000 efcdab89 0b0a3412 cdab0080 ffffffff|
|4|25|34 18000000 efcdab89 0b0a3412 cdab0080 ffffffff 00000000|
|5|29|34 1c000000 efcdab89 0b0a3412 cdab0080 ffffffff 00000000 8100cdab|

## 0x53326c三pair helper

`raw64=0xabcd123456789abc`：
- `0x53330e..32f`：`(v & 0x0000ffff00000000)>>32 = 0x1234`，type0x0a
- `0x533385..3a2`：DWORD掩码0xffff0000使高DWORD清零，再逻辑右移16，得到0x5678，type0x0e
- `0x5333bf..418`：`v & 0xffff = 0x9abc`，type为selector低WORD；成功分支已证完整selector必等于15
- `0x5332ca`仍保存完整QWORD `0xabcd123456789abc`

从count0成功后count3，完整消息为21 B：

`34 14 00 00 00 ef cd ab 89 0a 00 34 12 0e 00 78 56 0f 00 bc 9a`

此前cache若为 `0x0000123456789abc`，新的高16位改变仍更新完整cache，wire低48位相同。直接调用helper时，即使cache已等于新值，仍追加三对；相等比较属于caller，不属于这个helper。

## fixed full18

`0x52f9f2`写lengthMinus1=0x50；`0x52fa95`发送长度0x51，即81 B。
原表 `0x1e95560` 的18 DWORD被 `0x52fa37` 截成WORD；`0x52fa53`从checker+0x17c+2i读取已有cache WORD，`0x52fa68`遍历i=0..17。使用固定索引序，不能用slot0检查顺序替代。

NPC同上，cache[i]=0x8100+i时完整81 B：

`34 50 00 00 00 ef cd ab 89 1e 00 00 81 1f 00 01 81 2c 00 02 81 20 00 03 81 21 00 04 81 22 00 05 81 23 00 06 81 50 00 07 81 3c 00 08 81 54 00 09 81 55 00 0a 81 45 00 0b 81 52 00 0c 81 64 00 0d 81 66 00 0e 81 67 00 0f 81 80 00 10 81 81 00 11 81`

每个value保留原16位，不变成32位符号扩展。已有cache是旧值或初始零也照写；编码器没有getter接口，不更新cache、不推进slot、不清pending。
