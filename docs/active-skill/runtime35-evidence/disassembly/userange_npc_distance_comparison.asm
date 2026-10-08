
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a2370 <_ZN10KMissleSetD1Ev@@Base+0xd07e>:
  6a2370:	c7 45 b0 01 00 00 00 	mov    DWORD PTR [rbp-0x50],0x1
  6a2377:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6a237e:	8b 00                	mov    eax,DWORD PTR [rax]
  6a2380:	83 f8 fe             	cmp    eax,0xfffffffe
  6a2383:	74 41                	je     6a23c6 <_ZN10KMissleSetD1Ev@@Base+0xd0d4>
  6a2385:	83 f8 ff             	cmp    eax,0xffffffff
  6a2388:	0f 85 b3 00 00 00    	jne    6a2441 <_ZN10KMissleSetD1Ev@@Base+0xd14f>
  6a238e:	8b 95 f0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x210]
  6a2394:	8b 85 94 fd ff ff    	mov    eax,DWORD PTR [rbp-0x26c]
  6a239a:	89 c6                	mov    esi,eax
  6a239c:	48 8b 05 25 c1 7e 01 	mov    rax,QWORD PTR [rip+0x17ec125]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6a23a3:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6a23a7:	e8 f8 7c e2 ff       	call   4ca0a4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb02a>
  6a23ac:	3b 45 ac             	cmp    eax,DWORD PTR [rbp-0x54]
  6a23af:	0f 9f c0             	setg   al
  6a23b2:	84 c0                	test   al,al
  6a23b4:	0f 84 96 01 00 00    	je     6a2550 <_ZN10KMissleSetD1Ev@@Base+0xd25e>
  6a23ba:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  6a23c1:	e9 91 01 00 00       	jmp    6a2557 <_ZN10KMissleSetD1Ev@@Base+0xd265>
