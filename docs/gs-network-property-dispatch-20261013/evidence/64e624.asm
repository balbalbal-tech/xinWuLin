
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064e624 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3b04>:
  64e624:	55                   	push   rbp
  64e625:	48 89 e5             	mov    rbp,rsp
  64e628:	48 83 ec 20          	sub    rsp,0x20
  64e62c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  64e630:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  64e634:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  64e63b:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  64e640:	0f 84 c0 01 00 00    	je     64e806 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3ce6>
  64e646:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e64a:	be 04 00 00 00       	mov    esi,0x4
  64e64f:	48 89 c7             	mov    rdi,rax
  64e652:	e8 8b 62 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e657:	85 c0                	test   eax,eax
  64e659:	0f 95 c0             	setne  al
  64e65c:	84 c0                	test   al,al
  64e65e:	74 04                	je     64e664 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3b44>
  64e660:	83 45 fc 02          	add    DWORD PTR [rbp-0x4],0x2
  64e664:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e668:	be 00 08 00 00       	mov    esi,0x800
  64e66d:	48 89 c7             	mov    rdi,rax
  64e670:	e8 6d 62 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e675:	85 c0                	test   eax,eax
  64e677:	0f 95 c0             	setne  al
  64e67a:	84 c0                	test   al,al
  64e67c:	74 04                	je     64e682 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3b62>
  64e67e:	83 45 fc 20          	add    DWORD PTR [rbp-0x4],0x20
  64e682:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e686:	be 00 20 00 00       	mov    esi,0x2000
  64e68b:	48 89 c7             	mov    rdi,rax
  64e68e:	e8 4f 62 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e693:	85 c0                	test   eax,eax
  64e695:	0f 95 c0             	setne  al
  64e698:	84 c0                	test   al,al
  64e69a:	74 04                	je     64e6a0 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3b80>
  64e69c:	83 45 fc 10          	add    DWORD PTR [rbp-0x4],0x10
  64e6a0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e6a4:	be 02 00 00 00       	mov    esi,0x2
  64e6a9:	48 89 c7             	mov    rdi,rax
  64e6ac:	e8 31 62 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e6b1:	85 c0                	test   eax,eax
  64e6b3:	0f 95 c0             	setne  al
  64e6b6:	84 c0                	test   al,al
  64e6b8:	74 04                	je     64e6be <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3b9e>
  64e6ba:	83 45 fc 08          	add    DWORD PTR [rbp-0x4],0x8
  64e6be:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e6c2:	be 00 01 00 00       	mov    esi,0x100
  64e6c7:	48 89 c7             	mov    rdi,rax
  64e6ca:	e8 13 62 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e6cf:	85 c0                	test   eax,eax
  64e6d1:	0f 95 c0             	setne  al
  64e6d4:	84 c0                	test   al,al
  64e6d6:	74 04                	je     64e6dc <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3bbc>
  64e6d8:	83 45 fc 04          	add    DWORD PTR [rbp-0x4],0x4
  64e6dc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e6e0:	be 00 40 00 00       	mov    esi,0x4000
  64e6e5:	48 89 c7             	mov    rdi,rax
  64e6e8:	e8 f5 61 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e6ed:	85 c0                	test   eax,eax
  64e6ef:	0f 95 c0             	setne  al
  64e6f2:	84 c0                	test   al,al
  64e6f4:	74 04                	je     64e6fa <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3bda>
  64e6f6:	83 45 fc 40          	add    DWORD PTR [rbp-0x4],0x40
  64e6fa:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e6fe:	be 08 00 00 00       	mov    esi,0x8
  64e703:	48 89 c7             	mov    rdi,rax
  64e706:	e8 d7 61 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e70b:	85 c0                	test   eax,eax
  64e70d:	0f 95 c0             	setne  al
  64e710:	84 c0                	test   al,al
  64e712:	74 07                	je     64e71b <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3bfb>
  64e714:	81 45 fc 00 01 00 00 	add    DWORD PTR [rbp-0x4],0x100
  64e71b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e71f:	0f b6 80 d1 00 00 00 	movzx  eax,BYTE PTR [rax+0xd1]
  64e726:	3c 01                	cmp    al,0x1
  64e728:	75 04                	jne    64e72e <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3c0e>
  64e72a:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  64e72e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e732:	be 20 00 00 00       	mov    esi,0x20
  64e737:	48 89 c7             	mov    rdi,rax
  64e73a:	e8 a3 61 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e73f:	85 c0                	test   eax,eax
  64e741:	0f 95 c0             	setne  al
  64e744:	84 c0                	test   al,al
  64e746:	74 04                	je     64e74c <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3c2c>
  64e748:	83 6d fc 80          	sub    DWORD PTR [rbp-0x4],0xffffff80
  64e74c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e750:	be 40 00 00 00       	mov    esi,0x40
  64e755:	48 89 c7             	mov    rdi,rax
  64e758:	e8 85 61 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e75d:	85 c0                	test   eax,eax
  64e75f:	0f 95 c0             	setne  al
  64e762:	84 c0                	test   al,al
  64e764:	74 07                	je     64e76d <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3c4d>
  64e766:	81 45 fc 00 02 00 00 	add    DWORD PTR [rbp-0x4],0x200
  64e76d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e771:	be 00 00 20 00       	mov    esi,0x200000
  64e776:	48 89 c7             	mov    rdi,rax
  64e779:	e8 64 61 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e77e:	85 c0                	test   eax,eax
  64e780:	0f 95 c0             	setne  al
  64e783:	84 c0                	test   al,al
  64e785:	74 07                	je     64e78e <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3c6e>
  64e787:	81 45 fc 00 04 00 00 	add    DWORD PTR [rbp-0x4],0x400
  64e78e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e792:	be 00 00 80 00       	mov    esi,0x800000
  64e797:	48 89 c7             	mov    rdi,rax
  64e79a:	e8 43 61 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e79f:	85 c0                	test   eax,eax
  64e7a1:	0f 95 c0             	setne  al
  64e7a4:	84 c0                	test   al,al
  64e7a6:	74 07                	je     64e7af <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3c8f>
  64e7a8:	81 45 fc 00 08 00 00 	add    DWORD PTR [rbp-0x4],0x800
  64e7af:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e7b3:	be 00 00 00 20       	mov    esi,0x20000000
  64e7b8:	48 89 c7             	mov    rdi,rax
  64e7bb:	e8 22 61 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e7c0:	85 c0                	test   eax,eax
  64e7c2:	0f 95 c0             	setne  al
  64e7c5:	84 c0                	test   al,al
  64e7c7:	74 07                	je     64e7d0 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3cb0>
  64e7c9:	81 45 fc 00 40 00 00 	add    DWORD PTR [rbp-0x4],0x4000
  64e7d0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e7d4:	be 00 80 00 00       	mov    esi,0x8000
  64e7d9:	48 89 c7             	mov    rdi,rax
  64e7dc:	e8 01 61 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64e7e1:	85 c0                	test   eax,eax
  64e7e3:	0f 95 c0             	setne  al
  64e7e6:	84 c0                	test   al,al
  64e7e8:	74 07                	je     64e7f1 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3cd1>
  64e7ea:	81 45 fc 00 20 00 00 	add    DWORD PTR [rbp-0x4],0x2000
  64e7f1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64e7f5:	8b 80 d8 19 00 00    	mov    eax,DWORD PTR [rax+0x19d8]
  64e7fb:	85 c0                	test   eax,eax
  64e7fd:	74 07                	je     64e806 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3ce6>
  64e7ff:	81 45 fc 00 10 00 00 	add    DWORD PTR [rbp-0x4],0x1000
  64e806:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  64e809:	c9                   	leave
  64e80a:	c3                   	ret
