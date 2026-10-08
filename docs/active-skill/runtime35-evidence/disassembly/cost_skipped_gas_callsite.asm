
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

000000000069c9a6 <_ZN10KMissleSetD1Ev@@Base+0x76b4>:
  69c9a6:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  69c9a9:	8b 9d 04 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xfc]
  69c9af:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  69c9b3:	41 b8 01 00 00 00    	mov    r8d,0x1
  69c9b9:	b9 00 00 00 00       	mov    ecx,0x0
  69c9be:	89 de                	mov    esi,ebx
  69c9c0:	48 89 c7             	mov    rdi,rax
  69c9c3:	e8 54 20 00 00       	call   69ea1c <_ZN10KMissleSetD1Ev@@Base+0x972a>
  69c9c8:	85 c0                	test   eax,eax
  69c9ca:	0f 94 c0             	sete   al
  69c9cd:	84 c0                	test   al,al
  69c9cf:	74 3b                	je     69ca0c <_ZN10KMissleSetD1Ev@@Base+0x771a>
