
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000720430 <_ZN17KSpecialAttribute6ReviveEiP4KNpci@@Base>:
  720430:	55                   	push   rbp
  720431:	48 89 e5             	mov    rbp,rsp
  720434:	48 83 ec 30          	sub    rsp,0x30
  720438:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  72043c:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72043f:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  720443:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  720446:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72044a:	be 05 00 00 00       	mov    esi,0x5
  72044f:	48 89 c7             	mov    rdi,rax
  720452:	e8 af 44 db ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  720457:	85 c0                	test   eax,eax
  720459:	0f 94 c0             	sete   al
  72045c:	84 c0                	test   al,al
  72045e:	0f 85 a4 00 00 00    	jne    720508 <_ZN17KSpecialAttribute6ReviveEiP4KNpci@@Base+0xd8>
  720464:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  720468:	48 89 c7             	mov    rdi,rax
  72046b:	e8 24 f7 ed ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  720470:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  720474:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  720479:	0f 84 8a 00 00 00    	je     720509 <_ZN17KSpecialAttribute6ReviveEiP4KNpci@@Base+0xd9>
  72047f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  720483:	c7 80 64 71 08 00 32 	mov    DWORD PTR [rax+0x87164],0x132
  72048a:	01 00 00 
  72048d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  720491:	8b 80 70 71 08 00    	mov    eax,DWORD PTR [rax+0x87170]
  720497:	89 c6                	mov    esi,eax
  720499:	48 8b 05 80 d4 76 01 	mov    rax,QWORD PTR [rip+0x176d480]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  7204a0:	48 89 c7             	mov    rdi,rax
  7204a3:	e8 a8 6d eb ff       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  7204a8:	83 f8 1b             	cmp    eax,0x1b
  7204ab:	0f 95 c0             	setne  al
  7204ae:	84 c0                	test   al,al
  7204b0:	74 2b                	je     7204dd <_ZN17KSpecialAttribute6ReviveEiP4KNpci@@Base+0xad>
  7204b2:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  7204b5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7204b9:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  7204bf:	89 d1                	mov    ecx,edx
  7204c1:	ba 1b 00 00 00       	mov    edx,0x1b
  7204c6:	89 c6                	mov    esi,eax
  7204c8:	48 8b 05 19 c5 76 01 	mov    rax,QWORD PTR [rip+0x176c519]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  7204cf:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  7204d6:	e8 9f f2 f2 ff       	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  7204db:	eb 2c                	jmp    720509 <_ZN17KSpecialAttribute6ReviveEiP4KNpci@@Base+0xd9>
  7204dd:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  7204e0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7204e4:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  7204ea:	89 d1                	mov    ecx,edx
  7204ec:	ba 30 00 00 00       	mov    edx,0x30
  7204f1:	89 c6                	mov    esi,eax
  7204f3:	48 8b 05 ee c4 76 01 	mov    rax,QWORD PTR [rip+0x176c4ee]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  7204fa:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  720501:	e8 74 f2 f2 ff       	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  720506:	eb 01                	jmp    720509 <_ZN17KSpecialAttribute6ReviveEiP4KNpci@@Base+0xd9>
  720508:	90                   	nop
  720509:	c9                   	leave
  72050a:	c3                   	ret
