
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a1cb7 <_ZN10KMissleSetD1Ev@@Base+0xc9c5>:
  6a1cb7:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  6a1cbd:	8b 9d 94 fd ff ff    	mov    ebx,DWORD PTR [rbp-0x26c]
  6a1cc3:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  6a1cca:	41 b8 00 00 00 00    	mov    r8d,0x0
  6a1cd0:	b9 01 00 00 00       	mov    ecx,0x1
  6a1cd5:	89 de                	mov    esi,ebx
  6a1cd7:	48 89 c7             	mov    rdi,rax
  6a1cda:	e8 3d cd ff ff       	call   69ea1c <_ZN10KMissleSetD1Ev@@Base+0x972a>
  6a1cdf:	85 c0                	test   eax,eax
  6a1ce1:	0f 94 c0             	sete   al
  6a1ce4:	84 c0                	test   al,al
  6a1ce6:	74 0a                	je     6a1cf2 <_ZN10KMissleSetD1Ev@@Base+0xca00>
  6a1ce8:	b8 00 00 00 00       	mov    eax,0x0
  6a1ced:	e9 07 0b 00 00       	jmp    6a27f9 <_ZN10KMissleSetD1Ev@@Base+0xd507>
