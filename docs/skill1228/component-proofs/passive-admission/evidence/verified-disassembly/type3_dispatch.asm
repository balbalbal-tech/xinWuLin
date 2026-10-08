
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a2f43 <KMissleSet::~KMissleSet()@@Base+0xdc51>:
  6a2f43:	83 7d 8c ff          	cmpl   $0xffffffff,-0x74(%rbp)
  6a2f47:	75 25                	jne    6a2f6e <KMissleSet::~KMissleSet()@@Base+0xdc7c>
  6a2f49:	8b 45 88             	mov    -0x78(%rbp),%eax
  6a2f4c:	3b 45 94             	cmp    -0x6c(%rbp),%eax
  6a2f4f:	75 1d                	jne    6a2f6e <KMissleSet::~KMissleSet()@@Base+0xdc7c>
  6a2f51:	8b 55 90             	mov    -0x70(%rbp),%edx
  6a2f54:	8b 4d 94             	mov    -0x6c(%rbp),%ecx
  6a2f57:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a2f5b:	89 ce                	mov    %ecx,%esi
  6a2f5d:	48 89 c7             	mov    %rax,%rdi
  6a2f60:	e8 f7 4b 00 00       	call   6a7b5c <KMissleSet::~KMissleSet()@@Base+0x1286a>
  6a2f65:	89 45 d4             	mov    %eax,-0x2c(%rbp)
  6a2f68:	90                   	nop
  6a2f69:	e9 bc 01 00 00       	jmp    6a312a <KMissleSet::~KMissleSet()@@Base+0xde38>
  6a2f6e:	c7 45 d4 00 00 00 00 	movl   $0x0,-0x2c(%rbp)
  6a2f75:	e9 b0 01 00 00       	jmp    6a312a <KMissleSet::~KMissleSet()@@Base+0xde38>
