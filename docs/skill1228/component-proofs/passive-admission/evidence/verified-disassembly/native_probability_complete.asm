
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000004d4a00 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x15986>:
  4d4a00:	55                   	push   %rbp
  4d4a01:	48 89 e5             	mov    %rsp,%rbp
  4d4a04:	48 83 ec 10          	sub    $0x10,%rsp
  4d4a08:	89 7d fc             	mov    %edi,-0x4(%rbp)
  4d4a0b:	bf 64 00 00 00       	mov    $0x64,%edi
  4d4a10:	e8 b1 de a8 00       	call   f628c6 <KMemList::~KMemList()@@Base+0x1c84>
  4d4a15:	3b 45 fc             	cmp    -0x4(%rbp),%eax
  4d4a18:	0f 9c c0             	setl   %al
  4d4a1b:	0f b6 c0             	movzbl %al,%eax
  4d4a1e:	c9                   	leave
  4d4a1f:	c3                   	ret
