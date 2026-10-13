
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f566e9 <_ZN17KStateChessConfigD1Ev@@Base+0x2823>:
  f566e9:	55                   	push   rbp
  f566ea:	48 89 e5             	mov    rbp,rsp
  f566ed:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f566f1:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  f566f8:	c6 45 fb 00          	mov    BYTE PTR [rbp-0x5],0x0
  f566fc:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f56703:	eb 4b                	jmp    f56750 <_ZN17KStateChessConfigD1Ev@@Base+0x288a>
  f56705:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56708:	48 98                	cdqe
  f5670a:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  f5670e:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f56711:	88 45 fb             	mov    BYTE PTR [rbp-0x5],al
  f56714:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56717:	8d 50 01             	lea    edx,[rax+0x1]
  f5671a:	0f be 45 fb          	movsx  eax,BYTE PTR [rbp-0x5]
  f5671e:	0f af c2             	imul   eax,edx
  f56721:	89 c2                	mov    edx,eax
  f56723:	03 55 f4             	add    edx,DWORD PTR [rbp-0xc]
  f56726:	81 fa 0b 00 00 80    	cmp    edx,0x8000000b
  f5672c:	0f 93 c0             	setae  al
  f5672f:	0f b6 c0             	movzx  eax,al
  f56732:	69 c0 0b 00 00 80    	imul   eax,eax,0x8000000b
  f56738:	89 d1                	mov    ecx,edx
  f5673a:	29 c1                	sub    ecx,eax
  f5673c:	89 c8                	mov    eax,ecx
  f5673e:	89 c2                	mov    edx,eax
  f56740:	c1 e2 04             	shl    edx,0x4
  f56743:	8d 04 02             	lea    eax,[rdx+rax*1]
  f56746:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f56749:	f7 5d f4             	neg    DWORD PTR [rbp-0xc]
  f5674c:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f56750:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56753:	48 98                	cdqe
  f56755:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  f56759:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5675c:	84 c0                	test   al,al
  f5675e:	0f 95 c0             	setne  al
  f56761:	84 c0                	test   al,al
  f56763:	75 a0                	jne    f56705 <_ZN17KStateChessConfigD1Ev@@Base+0x283f>
  f56765:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f56768:	35 78 56 34 12       	xor    eax,0x12345678
  f5676d:	c9                   	leave
  f5676e:	c3                   	ret
