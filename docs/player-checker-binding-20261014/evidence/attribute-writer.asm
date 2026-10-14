
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000060abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>:
  60abe0:	55                   	push   rbp
  60abe1:	48 89 e5             	mov    rbp,rsp
  60abe4:	41 54                	push   r12
  60abe6:	53                   	push   rbx
  60abe7:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
  60abee:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  60abf2:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  60abf5:	89 55 90             	mov    DWORD PTR [rbp-0x70],edx
  60abf8:	89 4d 8c             	mov    DWORD PTR [rbp-0x74],ecx
  60abfb:	83 7d 8c 00          	cmp    DWORD PTR [rbp-0x74],0x0
  60abff:	0f 84 dc 00 00 00    	je     60ace1 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb74d>
  60ac05:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac08:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac0c:	48 63 d2             	movsxd rdx,edx
  60ac0f:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60ac12:	85 c0                	test   eax,eax
  60ac14:	7e 50                	jle    60ac66 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb6d2>
  60ac16:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  60ac1a:	7e 4a                	jle    60ac66 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb6d2>
  60ac1c:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  60ac1f:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac22:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac26:	48 63 d2             	movsxd rdx,edx
  60ac29:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60ac2c:	89 c1                	mov    ecx,eax
  60ac2e:	03 4d 90             	add    ecx,DWORD PTR [rbp-0x70]
  60ac31:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac35:	48 63 d3             	movsxd rdx,ebx
  60ac38:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  60ac3b:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac3e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac42:	48 63 d2             	movsxd rdx,edx
  60ac45:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60ac48:	85 c0                	test   eax,eax
  60ac4a:	0f 8f a3 00 00 00    	jg     60acf3 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb75f>
  60ac50:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac53:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac57:	48 63 d2             	movsxd rdx,edx
  60ac5a:	c7 04 90 ff ff ff 7f 	mov    DWORD PTR [rax+rdx*4],0x7fffffff
  60ac61:	e9 91 00 00 00       	jmp    60acf7 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb763>
  60ac66:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac69:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac6d:	48 63 d2             	movsxd rdx,edx
  60ac70:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60ac73:	85 c0                	test   eax,eax
  60ac75:	79 49                	jns    60acc0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb72c>
  60ac77:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  60ac7b:	79 43                	jns    60acc0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb72c>
  60ac7d:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  60ac80:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac83:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac87:	48 63 d2             	movsxd rdx,edx
  60ac8a:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60ac8d:	89 c1                	mov    ecx,eax
  60ac8f:	03 4d 90             	add    ecx,DWORD PTR [rbp-0x70]
  60ac92:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ac96:	48 63 d3             	movsxd rdx,ebx
  60ac99:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  60ac9c:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60ac9f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60aca3:	48 63 d2             	movsxd rdx,edx
  60aca6:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60aca9:	85 c0                	test   eax,eax
  60acab:	78 49                	js     60acf6 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb762>
  60acad:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60acb0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60acb4:	48 63 d2             	movsxd rdx,edx
  60acb7:	c7 04 90 00 00 00 80 	mov    DWORD PTR [rax+rdx*4],0x80000000
  60acbe:	eb 37                	jmp    60acf7 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb763>
  60acc0:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  60acc3:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  60acc6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60acca:	48 63 d2             	movsxd rdx,edx
  60accd:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  60acd0:	89 c1                	mov    ecx,eax
  60acd2:	03 4d 90             	add    ecx,DWORD PTR [rbp-0x70]
  60acd5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60acd9:	48 63 d3             	movsxd rdx,ebx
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
  60adce:	48 89 c7             	mov    rdi,rax
  60add1:	e8 26 9b ed ff       	call   4e48fc <_ZN12KNpcTemplateD1Ev@@Base+0xc152>
  60add6:	e9 6a 04 00 00       	jmp    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60addb:	83 7d 94 02          	cmp    DWORD PTR [rbp-0x6c],0x2
  60addf:	0f 85 29 02 00 00    	jne    60b00e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xba7a>
  60ade5:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  60ade9:	79 4a                	jns    60ae35 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb8a1>
  60adeb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60adef:	8b 80 a0 02 00 00    	mov    eax,DWORD PTR [rax+0x2a0]
  60adf5:	c1 f8 06             	sar    eax,0x6
  60adf8:	83 f8 03             	cmp    eax,0x3
  60adfb:	75 38                	jne    60ae35 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb8a1>
  60adfd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae01:	8b 80 d4 05 00 00    	mov    eax,DWORD PTR [rax+0x5d4]
  60ae07:	89 c7                	mov    edi,eax
  60ae09:	e8 f2 9b ec ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  60ae0e:	85 c0                	test   eax,eax
  60ae10:	0f 94 c0             	sete   al
  60ae13:	84 c0                	test   al,al
  60ae15:	74 1e                	je     60ae35 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb8a1>
  60ae17:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae1b:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ae22:	48 05 c0 01 00 00    	add    rax,0x1c0
  60ae28:	be 64 00 00 00       	mov    esi,0x64
  60ae2d:	48 89 c7             	mov    rdi,rax
  60ae30:	e8 5f 39 00 00       	call   60e794 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf200>
  60ae35:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae39:	8b 80 20 06 00 00    	mov    eax,DWORD PTR [rax+0x620]
  60ae3f:	85 c0                	test   eax,eax
  60ae41:	75 0e                	jne    60ae51 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb8bd>
  60ae43:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae47:	8b 80 24 06 00 00    	mov    eax,DWORD PTR [rax+0x624]
  60ae4d:	85 c0                	test   eax,eax
  60ae4f:	74 0c                	je     60ae5d <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb8c9>
  60ae51:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae55:	48 89 c7             	mov    rdi,rax
  60ae58:	e8 21 ed ff ff       	call   609b7e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xa5ea>
  60ae5d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae61:	8b 80 6c 04 00 00    	mov    eax,DWORD PTR [rax+0x46c]
  60ae67:	85 c0                	test   eax,eax
  60ae69:	7e 4c                	jle    60aeb7 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb923>
  60ae6b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae6f:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  60ae72:	85 c0                	test   eax,eax
  60ae74:	7f 41                	jg     60aeb7 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb923>
  60ae76:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae7a:	c7 40 08 01 00 00 00 	mov    DWORD PTR [rax+0x8],0x1
  60ae81:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae85:	8b 80 6c 04 00 00    	mov    eax,DWORD PTR [rax+0x46c]
  60ae8b:	8d 50 ff             	lea    edx,[rax-0x1]
  60ae8e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae92:	89 90 6c 04 00 00    	mov    DWORD PTR [rax+0x46c],edx
  60ae98:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae9c:	8b 80 6c 04 00 00    	mov    eax,DWORD PTR [rax+0x46c]
  60aea2:	85 c0                	test   eax,eax
  60aea4:	7f 11                	jg     60aeb7 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb923>
  60aea6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60aeaa:	be 17 01 00 00       	mov    esi,0x117
  60aeaf:	48 89 c7             	mov    rdi,rax
  60aeb2:	e8 dd 38 00 00       	call   60e794 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf200>
  60aeb7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60aebb:	8b 80 70 04 00 00    	mov    eax,DWORD PTR [rax+0x470]
  60aec1:	85 c0                	test   eax,eax
  60aec3:	7e 2d                	jle    60aef2 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb95e>
  60aec5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60aec9:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  60aecc:	85 c0                	test   eax,eax
  60aece:	7f 22                	jg     60aef2 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb95e>
  60aed0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60aed4:	8b 90 70 04 00 00    	mov    edx,DWORD PTR [rax+0x470]
  60aeda:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60aede:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  60aee1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60aee5:	be 18 01 00 00       	mov    esi,0x118
  60aeea:	48 89 c7             	mov    rdi,rax
  60aeed:	e8 a2 38 00 00       	call   60e794 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf200>
  60aef2:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  60aef6:	79 35                	jns    60af2d <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb999>
  60aef8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60aefc:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  60aeff:	85 c0                	test   eax,eax
  60af01:	7e 2a                	jle    60af2d <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb999>
  60af03:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  60af06:	f7 d8                	neg    eax
  60af08:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  60af0c:	48 8d 9a 70 0a 00 00 	lea    rbx,[rdx+0xa70]
  60af13:	41 b8 00 00 00 00    	mov    r8d,0x0
  60af19:	89 c1                	mov    ecx,eax
  60af1b:	ba 00 00 00 00       	mov    edx,0x0
  60af20:	be 00 00 00 00       	mov    esi,0x0
  60af25:	48 89 df             	mov    rdi,rbx
  60af28:	e8 37 cf 50 00       	call   b17e64 <_ZN17KEventObserveableD1Ev@@Base+0x7fd0>
  60af2d:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  60af31:	0f 89 0e 03 00 00    	jns    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60af37:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60af3b:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60af42:	8b 80 04 11 00 00    	mov    eax,DWORD PTR [rax+0x1104]
  60af48:	85 c0                	test   eax,eax
  60af4a:	0f 84 f5 02 00 00    	je     60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60af50:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60af54:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60af5b:	8b 90 40 12 00 00    	mov    edx,DWORD PTR [rax+0x1240]
  60af61:	48 8b 05 60 35 88 01 	mov    rax,QWORD PTR [rip+0x1883560]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  60af68:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  60af6f:	89 d6                	mov    esi,edx
  60af71:	48 89 c7             	mov    rdi,rax
  60af74:	e8 b5 04 eb ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  60af79:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60af7d:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60af82:	74 0e                	je     60af92 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb9fe>
  60af84:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60af88:	48 89 c7             	mov    rdi,rax
  60af8b:	e8 fc 5b fc ff       	call   5d0b8c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f2be>
  60af90:	eb 04                	jmp    60af96 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xba02>
  60af92:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60af96:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60af9a:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60af9f:	74 0e                	je     60afaf <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xba1b>
  60afa1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60afa5:	48 89 c7             	mov    rdi,rax
  60afa8:	e8 2f ef ea ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  60afad:	eb 05                	jmp    60afb4 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xba20>
  60afaf:	b8 00 00 00 00       	mov    eax,0x0
  60afb4:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  60afb7:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  60afba:	89 c3                	mov    ebx,eax
  60afbc:	f7 db                	neg    ebx
  60afbe:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60afc2:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60afc9:	48 89 c7             	mov    rdi,rax
  60afcc:	e8 eb 98 ec ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  60afd1:	89 c2                	mov    edx,eax
  60afd3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60afd7:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60afde:	8b 80 04 11 00 00    	mov    eax,DWORD PTR [rax+0x1104]
  60afe4:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  60afe7:	41 89 c9             	mov    r9d,ecx
  60afea:	41 89 d8             	mov    r8d,ebx
  60afed:	89 d1                	mov    ecx,edx
  60afef:	48 8d 15 0a 1a d9 00 	lea    rdx,[rip+0xd91a0a]        # 139ca00 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x39500>
  60aff6:	48 8d 35 07 1a d9 00 	lea    rsi,[rip+0xd91a07]        # 139ca04 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x39504>
  60affd:	89 c7                	mov    edi,eax
  60afff:	b8 00 00 00 00       	mov    eax,0x0
  60b004:	e8 0c 2c 1e 00       	call   7edc15 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x6e7b>
  60b009:	e9 37 02 00 00       	jmp    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60b00e:	81 7d 94 5f 01 00 00 	cmp    DWORD PTR [rbp-0x6c],0x15f
  60b015:	0f 85 00 02 00 00    	jne    60b21b <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbc87>
  60b01b:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  60b01f:	0f 89 20 02 00 00    	jns    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60b025:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b029:	8b 80 7c 05 00 00    	mov    eax,DWORD PTR [rax+0x57c]
  60b02f:	85 c0                	test   eax,eax
  60b031:	0f 88 e8 00 00 00    	js     60b11f <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbb8b>
  60b037:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b03b:	8b 80 c4 05 00 00    	mov    eax,DWORD PTR [rax+0x5c4]
  60b041:	85 c0                	test   eax,eax
  60b043:	0f 8e d6 00 00 00    	jle    60b11f <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbb8b>
  60b049:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  60b04c:	89 c2                	mov    edx,eax
  60b04e:	f7 da                	neg    edx
  60b050:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b054:	8b 80 c4 05 00 00    	mov    eax,DWORD PTR [rax+0x5c4]
  60b05a:	0f af c2             	imul   eax,edx
  60b05d:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  60b060:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  60b063:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b067:	b9 01 00 00 00       	mov    ecx,0x1
  60b06c:	be 02 00 00 00       	mov    esi,0x2
  60b071:	48 89 c7             	mov    rdi,rax
  60b074:	e8 67 fb ff ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  60b079:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b07d:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b084:	48 85 c0             	test   rax,rax
  60b087:	74 32                	je     60b0bb <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbb27>
  60b089:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b08d:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b094:	48 89 c7             	mov    rdi,rax
  60b097:	e8 f8 4a ff ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  60b09c:	48 85 c0             	test   rax,rax
  60b09f:	74 1a                	je     60b0bb <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbb27>
  60b0a1:	48 8b 05 20 34 88 01 	mov    rax,QWORD PTR [rip+0x1883420]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  60b0a8:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  60b0af:	48 85 c0             	test   rax,rax
  60b0b2:	74 07                	je     60b0bb <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbb27>
  60b0b4:	b8 01 00 00 00       	mov    eax,0x1
  60b0b9:	eb 05                	jmp    60b0c0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbb2c>
  60b0bb:	b8 00 00 00 00       	mov    eax,0x0
  60b0c0:	84 c0                	test   al,al
  60b0c2:	74 5b                	je     60b11f <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbb8b>
  60b0c4:	c6 45 b0 35          	mov    BYTE PTR [rbp-0x50],0x35
  60b0c8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b0cc:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b0d3:	48 89 c7             	mov    rdi,rax
  60b0d6:	e8 ef ed ea ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  60b0db:	89 45 b1             	mov    DWORD PTR [rbp-0x4f],eax
  60b0de:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  60b0e1:	89 45 b5             	mov    DWORD PTR [rbp-0x4b],eax
  60b0e4:	c6 45 b9 01          	mov    BYTE PTR [rbp-0x47],0x1
  60b0e8:	48 8b 05 d9 33 88 01 	mov    rax,QWORD PTR [rip+0x18833d9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  60b0ef:	48 8b 98 20 0b 13 00 	mov    rbx,QWORD PTR [rax+0x130b20]
  60b0f6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b0fa:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b101:	48 89 c7             	mov    rdi,rax
  60b104:	e8 8b 4a ff ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  60b109:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60b10f:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  60b113:	ba 0a 00 00 00       	mov    edx,0xa
  60b118:	48 89 ce             	mov    rsi,rcx
  60b11b:	89 c7                	mov    edi,eax
  60b11d:	ff d3                	call   rbx
  60b11f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b123:	8b 80 7c 05 00 00    	mov    eax,DWORD PTR [rax+0x57c]
  60b129:	85 c0                	test   eax,eax
  60b12b:	0f 88 14 01 00 00    	js     60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60b131:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b135:	8b 80 14 06 00 00    	mov    eax,DWORD PTR [rax+0x614]
  60b13b:	85 c0                	test   eax,eax
  60b13d:	0f 84 02 01 00 00    	je     60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60b143:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b147:	8b 80 14 06 00 00    	mov    eax,DWORD PTR [rax+0x614]
  60b14d:	25 ff ff 00 00       	and    eax,0xffff
  60b152:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  60b155:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b159:	8b 80 14 06 00 00    	mov    eax,DWORD PTR [rax+0x614]
  60b15f:	c1 e8 10             	shr    eax,0x10
  60b162:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  60b165:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  60b169:	0f 8e d6 00 00 00    	jle    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60b16f:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  60b173:	0f 8e cc 00 00 00    	jle    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60b179:	66 c7 45 a0 01 00    	mov    WORD PTR [rbp-0x60],0x1
  60b17f:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60b182:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  60b185:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60b188:	89 d0                	mov    eax,edx
  60b18a:	c1 e0 03             	shl    eax,0x3
  60b18d:	01 d0                	add    eax,edx
  60b18f:	01 c0                	add    eax,eax
  60b191:	41 89 c4             	mov    r12d,eax
  60b194:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b198:	be a4 01 00 00       	mov    esi,0x1a4
  60b19d:	48 89 c7             	mov    rdi,rax
  60b1a0:	e8 37 35 00 00       	call   60e6dc <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf148>
  60b1a5:	05 00 00 01 00       	add    eax,0x10000
  60b1aa:	89 c3                	mov    ebx,eax
  60b1ac:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b1b0:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b1b7:	48 89 c7             	mov    rdi,rax
  60b1ba:	e8 fd 96 ec ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  60b1bf:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  60b1c3:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  60b1ca:	00 
  60b1cb:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  60b1d2:	00 
  60b1d3:	c7 44 24 20 00 00 00 	mov    DWORD PTR [rsp+0x20],0x0
  60b1da:	00 
  60b1db:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  60b1e2:	00 
  60b1e3:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  60b1ea:	00 
  60b1eb:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  60b1f2:	00 
  60b1f3:	44 89 24 24          	mov    DWORD PTR [rsp],r12d
  60b1f7:	41 b9 01 00 00 00    	mov    r9d,0x1
  60b1fd:	49 89 d0             	mov    r8,rdx
  60b200:	b9 01 00 00 00       	mov    ecx,0x1
  60b205:	89 da                	mov    edx,ebx
  60b207:	89 c6                	mov    esi,eax
  60b209:	48 8b 05 d8 17 88 01 	mov    rax,QWORD PTR [rip+0x18817d8]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  60b210:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60b214:	e8 8b 41 10 00       	call   70f3a4 <_ZN8KBuySellD1Ev@@Base+0x1305a>
  60b219:	eb 2a                	jmp    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60b21b:	83 7d 94 2a          	cmp    DWORD PTR [rbp-0x6c],0x2a
  60b21f:	74 18                	je     60b239 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbca5>
  60b221:	83 7d 94 30          	cmp    DWORD PTR [rbp-0x6c],0x30
  60b225:	74 12                	je     60b239 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbca5>
  60b227:	81 7d 94 d2 01 00 00 	cmp    DWORD PTR [rbp-0x6c],0x1d2
  60b22e:	74 09                	je     60b239 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbca5>
  60b230:	81 7d 94 d0 01 00 00 	cmp    DWORD PTR [rbp-0x6c],0x1d0
  60b237:	75 0c                	jne    60b245 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbcb1>
  60b239:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60b23d:	48 89 c7             	mov    rdi,rax
  60b240:	e8 93 f4 ff ff       	call   60a6d8 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb144>
  60b245:	48 81 c4 b0 00 00 00 	add    rsp,0xb0
  60b24c:	5b                   	pop    rbx
  60b24d:	41 5c                	pop    r12
  60b24f:	c9                   	leave
  60b250:	c3                   	ret
