
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000072b188 <_ZN17KSpecialAttribute16NpcCorpseRevivalEiP4KNpci@@Base>:
  72b188:	55                   	push   rbp
  72b189:	48 89 e5             	mov    rbp,rsp
  72b18c:	48 83 ec 30          	sub    rsp,0x30
  72b190:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  72b194:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72b197:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  72b19b:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  72b19e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b1a2:	8b 80 58 13 00 00    	mov    eax,DWORD PTR [rax+0x1358]
  72b1a8:	8d 50 01             	lea    edx,[rax+0x1]
  72b1ab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b1af:	89 90 58 13 00 00    	mov    DWORD PTR [rax+0x1358],edx
  72b1b5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b1b9:	8b 80 58 13 00 00    	mov    eax,DWORD PTR [rax+0x1358]
  72b1bf:	85 c0                	test   eax,eax
  72b1c1:	7e 3c                	jle    72b1ff <_ZN17KSpecialAttribute16NpcCorpseRevivalEiP4KNpci@@Base+0x77>
  72b1c3:	c6 45 f0 29          	mov    BYTE PTR [rbp-0x10],0x29
  72b1c7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b1cb:	48 89 c7             	mov    rdi,rax
  72b1ce:	e8 f7 ec d8 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  72b1d3:	89 45 f1             	mov    DWORD PTR [rbp-0xf],eax
  72b1d6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b1da:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  72b1de:	41 b8 64 00 00 00    	mov    r8d,0x64
  72b1e4:	b9 09 00 00 00       	mov    ecx,0x9
  72b1e9:	48 89 c6             	mov    rsi,rax
  72b1ec:	48 8b 05 f5 17 76 01 	mov    rax,QWORD PTR [rip+0x17617f5]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  72b1f3:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  72b1fa:	e8 4b d2 f1 ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  72b1ff:	c9                   	leave
  72b200:	c3                   	ret
