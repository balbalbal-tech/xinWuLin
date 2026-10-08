
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000005d816b <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa689d>:
  5d816b:	55                   	push   %rbp
  5d816c:	48 89 e5             	mov    %rsp,%rbp
  5d816f:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  5d8173:	48 89 75 f0          	mov    %rsi,-0x10(%rbp)
  5d8177:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  5d817b:	8b 10                	mov    (%rax),%edx
  5d817d:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  5d8181:	8b 00                	mov    (%rax),%eax
  5d8183:	39 c2                	cmp    %eax,%edx
  5d8185:	7d 06                	jge    5d818d <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa68bf>
  5d8187:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  5d818b:	eb 04                	jmp    5d8191 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa68c3>
  5d818d:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  5d8191:	c9                   	leave
  5d8192:	c3                   	ret
