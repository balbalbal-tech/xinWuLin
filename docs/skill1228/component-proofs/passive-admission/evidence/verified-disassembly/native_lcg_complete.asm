
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000f628c6 <KMemList::~KMemList()@@Base+0x1c84>:
  f628c6:	55                   	push   %rbp
  f628c7:	48 89 e5             	mov    %rsp,%rbp
  f628ca:	89 7d fc             	mov    %edi,-0x4(%rbp)
  f628cd:	83 7d fc 00          	cmpl   $0x0,-0x4(%rbp)
  f628d1:	74 29                	je     f628fc <KMemList::~KMemList()@@Base+0x1cba>
  f628d3:	8b 05 c7 a4 f3 00    	mov    0xf3a4c7(%rip),%eax        # 1e9cda0 <g_BitMaskTable@@Base+0x440>
  f628d9:	69 c0 25 0f 00 00    	imul   $0xf25,%eax,%eax
  f628df:	05 85 73 00 00       	add    $0x7385,%eax
  f628e4:	89 05 b6 a4 f3 00    	mov    %eax,0xf3a4b6(%rip)        # 1e9cda0 <g_BitMaskTable@@Base+0x440>
  f628ea:	8b 05 b0 a4 f3 00    	mov    0xf3a4b0(%rip),%eax        # 1e9cda0 <g_BitMaskTable@@Base+0x440>
  f628f0:	ba 00 00 00 00       	mov    $0x0,%edx
  f628f5:	f7 75 fc             	divl   -0x4(%rbp)
  f628f8:	89 d0                	mov    %edx,%eax
  f628fa:	eb 05                	jmp    f62901 <KMemList::~KMemList()@@Base+0x1cbf>
  f628fc:	b8 00 00 00 00       	mov    $0x0,%eax
  f62901:	c9                   	leave
  f62902:	c3                   	ret
