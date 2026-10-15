
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000060acdc <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb748>:
  60acdc:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  60acdf:	eb 16                	jmp    60acf7 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb763>
  60ace1:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ace4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ace8:	48 63 d2             	movsxd rdx,edx
  60aceb:	8b 4d 90             	mov    ecx,DWORD PTR [rbp-0x70]
  60acee:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  60acf1:	eb 04                	jmp    60acf7 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb763>
  60acf3:	90                   	nop
  60acf4:	eb 01                	jmp    60acf7 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb763>
  60acf6:	90                   	nop
  60acf7:	81 7d 94 c1 00 00 00 	cmp    DWORD PTR [rbp-0x6c],0xc1
  60acfe:	75 69                	jne    60ad69 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb7d5>
  60ad00:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ad04:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ad0b:	48 89 c7             	mov    rdi,rax
  60ad0e:	e8 81 4e ff ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  60ad13:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60ad17:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  60ad1c:	0f 84 23 05 00 00    	je     60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60ad22:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ad26:	8b 80 04 03 00 00    	mov    eax,DWORD PTR [rax+0x304]
  60ad2c:	83 e0 08             	and    eax,0x8
  60ad2f:	85 c0                	test   eax,eax
  60ad31:	74 1b                	je     60ad4e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb7ba>
  60ad33:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ad37:	ba 01 00 00 00       	mov    edx,0x1
  60ad3c:	be 02 00 00 00       	mov    esi,0x2
  60ad41:	48 89 c7             	mov    rdi,rax
  60ad44:	e8 b3 9b ed ff       	call   4e48fc <_ZN12KNpcTemplateD1Ev@@Base+0xc152>
  60ad49:	e9 f7 04 00 00       	jmp    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60ad4e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ad52:	ba 00 00 00 00       	mov    edx,0x0
  60ad57:	be 02 00 00 00       	mov    esi,0x2
  60ad5c:	48 89 c7             	mov    rdi,rax
  60ad5f:	e8 98 9b ed ff       	call   4e48fc <_ZN12KNpcTemplateD1Ev@@Base+0xc152>
  60ad64:	e9 dc 04 00 00       	jmp    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60ad69:	81 7d 94 c2 00 00 00 	cmp    DWORD PTR [rbp-0x6c],0xc2
  60ad70:	75 69                	jne    60addb <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb847>
  60ad72:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ad76:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ad7d:	48 89 c7             	mov    rdi,rax
  60ad80:	e8 0f 4e ff ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  60ad85:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60ad89:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60ad8e:	0f 84 b1 04 00 00    	je     60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60ad94:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ad98:	8b 80 08 03 00 00    	mov    eax,DWORD PTR [rax+0x308]
  60ad9e:	83 e0 01             	and    eax,0x1
  60ada1:	84 c0                	test   al,al
  60ada3:	74 1b                	je     60adc0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb82c>
  60ada5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60ada9:	ba 01 00 00 00       	mov    edx,0x1
  60adae:	be 02 00 00 00       	mov    esi,0x2
  60adb3:	48 89 c7             	mov    rdi,rax
  60adb6:	e8 41 9b ed ff       	call   4e48fc <_ZN12KNpcTemplateD1Ev@@Base+0xc152>
  60adbb:	e9 85 04 00 00       	jmp    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60adc0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60adc4:	ba 00 00 00 00       	mov    edx,0x0
  60adc9:	be 02 00 00 00       	mov    esi,0x2

/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e4988 <_ZN12KNpcTemplateD1Ev@@Base+0xc1de>:
  4e4988:	e8 75 00 00 00       	call   4e4a02 <_ZN12KNpcTemplateD1Ev@@Base+0xc258>
  4e498d:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  4e4990:	0f 94 c0             	sete   al
  4e4993:	84 c0                	test   al,al
  4e4995:	75 67                	jne    4e49fe <_ZN12KNpcTemplateD1Ev@@Base+0xc254>
  4e4997:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  4e499b:	74 1b                	je     4e49b8 <_ZN12KNpcTemplateD1Ev@@Base+0xc20e>
  4e499d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49a1:	8b 90 1c 72 08 00    	mov    edx,DWORD PTR [rax+0x8721c]
  4e49a7:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4e49aa:	09 c2                	or     edx,eax
  4e49ac:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49b0:	89 90 1c 72 08 00    	mov    DWORD PTR [rax+0x8721c],edx
  4e49b6:	eb 1b                	jmp    4e49d3 <_ZN12KNpcTemplateD1Ev@@Base+0xc229>
  4e49b8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49bc:	8b 80 1c 72 08 00    	mov    eax,DWORD PTR [rax+0x8721c]
  4e49c2:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4e49c5:	f7 d2                	not    edx
  4e49c7:	21 c2                	and    edx,eax
  4e49c9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49cd:	89 90 1c 72 08 00    	mov    DWORD PTR [rax+0x8721c],edx
  4e49d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49d7:	8b 90 1c 72 08 00    	mov    edx,DWORD PTR [rax+0x8721c]
  4e49dd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e49e1:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4e49e7:	89 c6                	mov    esi,eax
  4e49e9:	48 8b 05 f8 7f 9a 01 	mov    rax,QWORD PTR [rip+0x19a7ff8]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4e49f0:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4e49f7:	e8 64 b7 16 00       	call   650160 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5640>
  4e49fc:	eb 01                	jmp    4e49ff <_ZN12KNpcTemplateD1Ev@@Base+0xc255>
  4e49fe:	90                   	nop
  4e49ff:	c9                   	leave
  4e4a00:	c3                   	ret
  4e4a01:	90                   	nop
  4e4a02:	55                   	push   rbp
  4e4a03:	48 89 e5             	mov    rbp,rsp
  4e4a06:	48 83 ec 10          	sub    rsp,0x10
  4e4a0a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4e4a0e:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4e4a11:	83 7d f4 20          	cmp    DWORD PTR [rbp-0xc],0x20
  4e4a15:	75 2b                	jne    4e4a42 <_ZN12KNpcTemplateD1Ev@@Base+0xc298>
  4e4a17:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e4a1b:	48 05 f8 68 00 00    	add    rax,0x68f8
  4e4a21:	be db 09 00 00       	mov    esi,0x9db
  4e4a26:	48 89 c7             	mov    rdi,rax
  4e4a29:	e8 b4 17 30 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  4e4a2e:	48 8b 15 93 9a 9a 01 	mov    rdx,QWORD PTR [rip+0x19a9a93]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e4a35:	8b 52 24             	mov    edx,DWORD PTR [rdx+0x24]
  4e4a38:	39 d0                	cmp    eax,edx
  4e4a3a:	0f 9f c0             	setg   al
  4e4a3d:	0f b6 c0             	movzx  eax,al
  4e4a40:	eb 17                	jmp    4e4a59 <_ZN12KNpcTemplateD1Ev@@Base+0xc2af>
  4e4a42:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e4a46:	8b 90 1c 72 08 00    	mov    edx,DWORD PTR [rax+0x8721c]
  4e4a4c:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4e4a4f:	21 d0                	and    eax,edx
  4e4a51:	85 c0                	test   eax,eax
  4e4a53:	0f 95 c0             	setne  al
  4e4a56:	0f b6 c0             	movzx  eax,al
  4e4a59:	c9                   	leave
  4e4a5a:	c3                   	ret
  4e4a5b:	90                   	nop
  4e4a5c:	55                   	push   rbp
  4e4a5d:	48 89 e5             	mov    rbp,rsp
  4e4a60:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4e4a64:	48                   	rex.W
