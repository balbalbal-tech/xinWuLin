
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000072b6b4 <_ZN17KSpecialAttribute13CollectCorpseEiP4KNpci@@Base>:
  72b6b4:	55                   	push   rbp
  72b6b5:	48 89 e5             	mov    rbp,rsp
  72b6b8:	48 83 ec 30          	sub    rsp,0x30
  72b6bc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  72b6c0:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72b6c3:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  72b6c7:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  72b6ca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b6ce:	48 89 c7             	mov    rdi,rax
  72b6d1:	e8 18 e8 d8 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  72b6d6:	85 c0                	test   eax,eax
  72b6d8:	75 2a                	jne    72b704 <_ZN17KSpecialAttribute13CollectCorpseEiP4KNpci@@Base+0x50>
  72b6da:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b6de:	be 05 00 00 00       	mov    esi,0x5
  72b6e3:	48 89 c7             	mov    rdi,rax
  72b6e6:	e8 1b 92 da ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  72b6eb:	85 c0                	test   eax,eax
  72b6ed:	75 1c                	jne    72b70b <_ZN17KSpecialAttribute13CollectCorpseEiP4KNpci@@Base+0x57>
  72b6ef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b6f3:	be 06 00 00 00       	mov    esi,0x6
  72b6f8:	48 89 c7             	mov    rdi,rax
  72b6fb:	e8 06 92 da ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  72b700:	85 c0                	test   eax,eax
  72b702:	75 07                	jne    72b70b <_ZN17KSpecialAttribute13CollectCorpseEiP4KNpci@@Base+0x57>
  72b704:	b8 01 00 00 00       	mov    eax,0x1
  72b709:	eb 05                	jmp    72b710 <_ZN17KSpecialAttribute13CollectCorpseEiP4KNpci@@Base+0x5c>
  72b70b:	b8 00 00 00 00       	mov    eax,0x0
  72b710:	84 c0                	test   al,al
  72b712:	75 6c                	jne    72b780 <_ZN17KSpecialAttribute13CollectCorpseEiP4KNpci@@Base+0xcc>
  72b714:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b718:	8b 80 5c 13 00 00    	mov    eax,DWORD PTR [rax+0x135c]
  72b71e:	8d 50 01             	lea    edx,[rax+0x1]
  72b721:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b725:	89 90 5c 13 00 00    	mov    DWORD PTR [rax+0x135c],edx
  72b72b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b72f:	8b 80 58 13 00 00    	mov    eax,DWORD PTR [rax+0x1358]
  72b735:	8d 50 01             	lea    edx,[rax+0x1]
  72b738:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b73c:	89 90 58 13 00 00    	mov    DWORD PTR [rax+0x1358],edx
  72b742:	c6 45 f0 29          	mov    BYTE PTR [rbp-0x10],0x29
  72b746:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b74a:	48 89 c7             	mov    rdi,rax
  72b74d:	e8 78 e7 d8 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  72b752:	89 45 f1             	mov    DWORD PTR [rbp-0xf],eax
  72b755:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b759:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  72b75d:	41 b8 64 00 00 00    	mov    r8d,0x64
  72b763:	b9 09 00 00 00       	mov    ecx,0x9
  72b768:	48 89 c6             	mov    rsi,rax
  72b76b:	48 8b 05 76 12 76 01 	mov    rax,QWORD PTR [rip+0x1761276]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  72b772:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  72b779:	e8 cc cc f1 ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  72b77e:	eb 01                	jmp    72b781 <_ZN17KSpecialAttribute13CollectCorpseEiP4KNpci@@Base+0xcd>
  72b780:	90                   	nop
  72b781:	c9                   	leave
  72b782:	c3                   	ret
