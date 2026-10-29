
# gs-attack-action-cue-timing-static-r1-20261029/action-install-pair.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005ab0c7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x797f9>:
  5ab0c7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab0cb:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ab0ce:	89 90 40 01 00 00    	mov    DWORD PTR [rax+0x140],edx
  5ab0d4:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ab0d7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab0db:	48 63 d2             	movsxd rdx,edx
  5ab0de:	48 89 d1             	mov    rcx,rdx
  5ab0e1:	48 c1 e1 04          	shl    rcx,0x4
  5ab0e5:	48 8d 15 d4 74 67 01 	lea    rdx,[rip+0x16774d4]        # 1c225c0 <_ZTV4KNpc@@Base+0x60>
  5ab0ec:	48 8b 1c 11          	mov    rbx,QWORD PTR [rcx+rdx*1]
  5ab0f0:	48 89 98 48 01 00 00 	mov    QWORD PTR [rax+0x148],rbx
  5ab0f7:	48 8b 54 11 08       	mov    rdx,QWORD PTR [rcx+rdx*1+0x8]
  5ab0fc:	48 89 90 50 01 00 00 	mov    QWORD PTR [rax+0x150],rdx

# gs-attack-action-cue-timing-static-r1-20261029/duration-predicate.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005b55b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83ce8>:
  5b55b6:	55                   	push   rbp
  5b55b7:	48 89 e5             	mov    rbp,rsp
  5b55ba:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5b55be:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5b55c2:	8b 90 b0 18 00 00    	mov    edx,DWORD PTR [rax+0x18b0]
  5b55c8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5b55cc:	8b 80 ac 18 00 00    	mov    eax,DWORD PTR [rax+0x18ac]
  5b55d2:	39 c2                	cmp    edx,eax
  5b55d4:	7c 07                	jl     5b55dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83d0f>
  5b55d6:	b8 01 00 00 00       	mov    eax,0x1
  5b55db:	eb 05                	jmp    5b55e2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83d14>
  5b55dd:	b8 00 00 00 00       	mov    eax,0x0
  5b55e2:	c9                   	leave
  5b55e3:	c3                   	ret

# gs-attack-action-cue-timing-static-r1-20261029/skill-action7-callback.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005bea98 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d1ca>:
  5bea98:	55                   	push   rbp
  5bea99:	48 89 e5             	mov    rbp,rsp
  5bea9c:	41 54                	push   r12
  5bea9e:	53                   	push   rbx
  5bea9f:	48 81 ec a0 00 00 00 	sub    rsp,0xa0
  5beaa6:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  5beaaa:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beaae:	48 89 c7             	mov    rdi,rax
  5beab1:	e8 42 8a 01 00       	call   5d74f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5c2a>
  5beab6:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5beaba:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5beabf:	75 29                	jne    5beaea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d21c>
  5beac1:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beac5:	66 c7 80 88 13 00 00 	mov    WORD PTR [rax+0x1388],0x0
  5beacc:	00 00 
  5beace:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bead2:	c6 80 8a 13 00 00 00 	mov    BYTE PTR [rax+0x138a],0x0
  5bead9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beadd:	48 89 c7             	mov    rdi,rax
  5beae0:	e8 91 77 ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5beae5:	e9 5f 05 00 00       	jmp    5bf049 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d77b>
  5beaea:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5beaee:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5beaf1:	48 83 c0 10          	add    rax,0x10
  5beaf5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5beaf8:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5beafc:	be 04 00 00 00       	mov    esi,0x4
  5beb01:	48 89 d7             	mov    rdi,rdx
  5beb04:	ff d0                	call   rax
  5beb06:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5beb09:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb0d:	48 89 c7             	mov    rdi,rax
  5beb10:	e8 a1 6a ff ff       	call   5b55b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83ce8>
  5beb15:	85 c0                	test   eax,eax
  5beb17:	0f 95 c0             	setne  al
  5beb1a:	84 c0                	test   al,al
  5beb1c:	0f 84 cd 03 00 00    	je     5beeef <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d621>
  5beb22:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb26:	48 89 c7             	mov    rdi,rax
  5beb29:	e8 48 77 ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5beb2e:	83 7d bc 0a          	cmp    DWORD PTR [rbp-0x44],0xa
  5beb32:	75 21                	jne    5beb55 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d287>
  5beb34:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb38:	48 05 d8 14 00 00    	add    rax,0x14d8
  5beb3e:	b9 00 00 00 00       	mov    ecx,0x0
  5beb43:	ba 00 00 00 00       	mov    edx,0x0
  5beb48:	be 03 00 00 00       	mov    esi,0x3
  5beb4d:	48 89 c7             	mov    rdi,rax
  5beb50:	e8 bf 50 0f 00       	call   6b3c14 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x9e32>
  5beb55:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb59:	48 89 c7             	mov    rdi,rax
  5beb5c:	e8 33 10 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5beb61:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5beb65:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5beb6a:	74 21                	je     5beb8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d2bf>
  5beb6c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb70:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5beb77:	98                   	cwde
  5beb78:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  5beb7c:	48 81 c2 d8 14 00 00 	add    rdx,0x14d8
  5beb83:	89 c6                	mov    esi,eax
  5beb85:	48 89 d7             	mov    rdi,rdx
  5beb88:	e8 43 62 0f 00       	call   6b4dd0 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xafee>
  5beb8d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb91:	0f b7 90 88 13 00 00 	movzx  edx,WORD PTR [rax+0x1388]
  5beb98:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb9c:	66 89 90 a2 13 00 00 	mov    WORD PTR [rax+0x13a2],dx
  5beba3:	c6 45 cf 00          	mov    BYTE PTR [rbp-0x31],0x0
  5beba7:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5bebac:	74 4d                	je     5bebfb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d32d>
  5bebae:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bebb2:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5bebb9:	0f bf d0             	movsx  edx,ax
  5bebbc:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5bebc0:	89 d6                	mov    esi,edx
  5bebc2:	48 89 c7             	mov    rdi,rax
  5bebc5:	e8 48 7c f2 ff       	call   4e6812 <_ZN12KNpcTemplateD1Ev@@Base+0xe068>
  5bebca:	48 89 c1             	mov    rcx,rax
  5bebcd:	48 89 d0             	mov    rax,rdx
  5bebd0:	48 89 8d 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rcx
  5bebd7:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  5bebde:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5bebe5:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  5bebe9:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5bebf0:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5bebf4:	0f b6 45 a8          	movzx  eax,BYTE PTR [rbp-0x58]
  5bebf8:	88 45 cf             	mov    BYTE PTR [rbp-0x31],al
  5bebfb:	48 8b 05 c6 f8 8c 01 	mov    rax,QWORD PTR [rip+0x18cf8c6]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5bec02:	44 8b 60 1c          	mov    r12d,DWORD PTR [rax+0x1c]
  5bec06:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5bec0a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bec0d:	48 83 c0 18          	add    rax,0x18
  5bec11:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bec14:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  5bec18:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5bec1f:	0f be d2             	movsx  edx,dl
  5bec22:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  5bec26:	be 13 00 00 00       	mov    esi,0x13
  5bec2b:	48 89 cf             	mov    rdi,rcx
  5bec2e:	ff d0                	call   rax
  5bec30:	89 c3                	mov    ebx,eax
  5bec32:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bec36:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bec3c:	be 10 01 00 00       	mov    esi,0x110
  5bec41:	48 89 c7             	mov    rdi,rax
  5bec44:	e8 f1 5b f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bec49:	8d 14 03             	lea    edx,[rbx+rax*1]
  5bec4c:	0f be 45 cf          	movsx  eax,BYTE PTR [rbp-0x31]
  5bec50:	01 c2                	add    edx,eax
  5bec52:	48 8b 05 6f f8 8c 01 	mov    rax,QWORD PTR [rip+0x18cf86f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5bec59:	8b 80 08 ef 12 00    	mov    eax,DWORD PTR [rax+0x12ef08]
  5bec5f:	0f af c2             	imul   eax,edx
  5bec62:	41 8d 04 04          	lea    eax,[r12+rax*1]
  5bec66:	89 c2                	mov    edx,eax
  5bec68:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bec6c:	89 90 a4 13 00 00    	mov    DWORD PTR [rax+0x13a4],edx
  5bec72:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5bec77:	75 0e                	jne    5bec87 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d3b9>
  5bec79:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bec7d:	48 89 c7             	mov    rdi,rax
  5bec80:	e8 77 fa 00 00       	call   5ce6fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9ce2e>
  5bec85:	eb 04                	jmp    5bec8b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d3bd>
  5bec87:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5bec8b:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5bec8f:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5bec94:	0f 84 ce 00 00 00    	je     5bed68 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d49a>
  5bec9a:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bec9e:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5beca5:	98                   	cwde
  5beca6:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5beca9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5becad:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  5becb4:	3c 01                	cmp    al,0x1
  5becb6:	75 21                	jne    5becd9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d40b>
  5becb8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5becbc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5becbf:	48 83 c0 10          	add    rax,0x10
  5becc3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5becc6:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5becca:	be 16 00 00 00       	mov    esi,0x16
  5beccf:	48 89 d7             	mov    rdi,rdx
  5becd2:	ff d0                	call   rax
  5becd4:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5becd7:	eb 2e                	jmp    5bed07 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d439>
  5becd9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5becdd:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  5bece4:	3c 02                	cmp    al,0x2
  5bece6:	75 1f                	jne    5bed07 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d439>
  5bece8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5becec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5becef:	48 83 c0 10          	add    rax,0x10
  5becf3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5becf6:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5becfa:	be 17 00 00 00       	mov    esi,0x17
  5becff:	48 89 d7             	mov    rdi,rdx
  5bed02:	ff d0                	call   rax
  5bed04:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5bed07:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bed0b:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5bed12:	0f be d0             	movsx  edx,al
  5bed15:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  5bed19:	8b 5d dc             	mov    ebx,DWORD PTR [rbp-0x24]
  5bed1c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bed20:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5bed27:	ff 
  5bed28:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5bed2f:	41 b9 02 00 00 00    	mov    r9d,0x2
  5bed35:	41 b8 00 00 00 00    	mov    r8d,0x0
  5bed3b:	89 de                	mov    esi,ebx
  5bed3d:	48 89 c7             	mov    rdi,rax
  5bed40:	e8 6d 16 f2 ff       	call   4e03b2 <_ZN12KNpcTemplateD1Ev@@Base+0x7c08>
  5bed45:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  5bed49:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bed4d:	41 b8 0c 00 00 00    	mov    r8d,0xc
  5bed53:	b9 00 00 00 00       	mov    ecx,0x0
  5bed58:	ba 00 00 00 00       	mov    edx,0x0
  5bed5d:	48 89 de             	mov    rsi,rbx
  5bed60:	48 89 c7             	mov    rdi,rax
  5bed63:	e8 ee 16 f2 ff       	call   4e0456 <_ZN12KNpcTemplateD1Ev@@Base+0x7cac>
  5bed68:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bed6c:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5bed73:	0f be c8             	movsx  ecx,al
  5bed76:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bed7a:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5bed81:	0f bf d0             	movsx  edx,ax
  5bed84:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bed88:	41 b9 03 00 00 00    	mov    r9d,0x3
  5bed8e:	f3 0f 10 05 0e 4c dd 	movss  xmm0,DWORD PTR [rip+0xdd4c0e]        # 13939a4 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x304a4>
  5bed95:	00 
  5bed96:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5bed9c:	48 89 c6             	mov    rsi,rax
  5bed9f:	48 8b 05 7a eb 8c 01 	mov    rax,QWORD PTR [rip+0x18ceb7a]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5beda6:	48 89 c7             	mov    rdi,rax
  5beda9:	e8 9c 24 10 00       	call   6c124a <_ZN13KSkillManagerD1Ev@@Base+0x2f4e>
  5bedae:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5bedb2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bedb5:	48 83 c0 10          	add    rax,0x10
  5bedb9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bedbc:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5bedc0:	be 13 00 00 00       	mov    esi,0x13
  5bedc5:	48 89 d7             	mov    rdi,rdx
  5bedc8:	ff d0                	call   rax
  5bedca:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5bedcd:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5bedd1:	0f 8e fb 00 00 00    	jle    5beed2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d604>
  5bedd7:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5beddb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bedde:	48 83 c0 10          	add    rax,0x10
  5bede2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bede5:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5bede9:	be 14 00 00 00       	mov    esi,0x14
  5bedee:	48 89 d7             	mov    rdi,rdx
  5bedf1:	ff d0                	call   rax
  5bedf3:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5bedf6:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5bedfa:	74 0a                	je     5bee06 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d538>
  5bedfc:	83 7d e0 01          	cmp    DWORD PTR [rbp-0x20],0x1
  5bee00:	0f 85 cc 00 00 00    	jne    5beed2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d604>
  5bee06:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5bee0a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bee0d:	48 83 c0 10          	add    rax,0x10
  5bee11:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bee14:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5bee18:	be 15 00 00 00       	mov    esi,0x15
  5bee1d:	48 89 d7             	mov    rdi,rdx
  5bee20:	ff d0                	call   rax
  5bee22:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5bee25:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bee29:	75 31                	jne    5bee5c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d58e>
  5bee2b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee2f:	48 8d 55 98          	lea    rdx,[rbp-0x68]
  5bee33:	48 8d 4d 9c          	lea    rcx,[rbp-0x64]
  5bee37:	48 89 ce             	mov    rsi,rcx
  5bee3a:	48 89 c7             	mov    rdi,rax
  5bee3d:	e8 48 0e 04 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5bee42:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  5bee45:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee49:	89 90 f4 12 00 00    	mov    DWORD PTR [rax+0x12f4],edx
  5bee4f:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  5bee52:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee56:	89 90 f8 12 00 00    	mov    DWORD PTR [rax+0x12f8],edx
  5bee5c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee60:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5bee67:	0f be c0             	movsx  eax,al
  5bee6a:	c1 e0 10             	shl    eax,0x10
  5bee6d:	89 c2                	mov    edx,eax
  5bee6f:	03 55 d8             	add    edx,DWORD PTR [rbp-0x28]
  5bee72:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee76:	89 90 fc 12 00 00    	mov    DWORD PTR [rax+0x12fc],edx
  5bee7c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee80:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5bee87:	0f be c0             	movsx  eax,al
  5bee8a:	0f b6 d0             	movzx  edx,al
  5bee8d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee91:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5bee98:	0f b6 c0             	movzx  eax,al
  5bee9b:	c1 e0 08             	shl    eax,0x8
  5bee9e:	01 c2                	add    edx,eax
  5beea0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beea4:	89 90 00 13 00 00    	mov    DWORD PTR [rax+0x1300],edx
  5beeaa:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beeae:	48 89 c7             	mov    rdi,rax
  5beeb1:	e8 56 99 ff ff       	call   5b880c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86f3e>
  5beeb6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beeba:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5beec0:	8d 50 ff             	lea    edx,[rax-0x1]
  5beec3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beec7:	89 90 b0 18 00 00    	mov    DWORD PTR [rax+0x18b0],edx
  5beecd:	e9 77 01 00 00       	jmp    5bf049 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d77b>
  5beed2:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beed6:	66 c7 80 88 13 00 00 	mov    WORD PTR [rax+0x1388],0x0
  5beedd:	00 00 
  5beedf:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beee3:	c6 80 8a 13 00 00 00 	mov    BYTE PTR [rax+0x138a],0x0
  5beeea:	e9 5a 01 00 00       	jmp    5bf049 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d77b>
  5beeef:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beef3:	4c 8d 80 c4 13 00 00 	lea    r8,[rax+0x13c4]
  5beefa:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beefe:	8b b8 b0 18 00 00    	mov    edi,DWORD PTR [rax+0x18b0]
  5bef04:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef08:	8b b0 f8 12 00 00    	mov    esi,DWORD PTR [rax+0x12f8]
  5bef0e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef12:	8b 88 f4 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f4]
  5bef18:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef1c:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5bef23:	0f be d0             	movsx  edx,al
  5bef26:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef2a:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5bef2d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5bef31:	4c 89 04 24          	mov    QWORD PTR [rsp],r8
  5bef35:	41 89 f9             	mov    r9d,edi
  5bef38:	41 89 f0             	mov    r8d,esi
  5bef3b:	89 de                	mov    esi,ebx
  5bef3d:	48 89 c7             	mov    rdi,rax
  5bef40:	e8 d3 d8 0d 00       	call   69c818 <_ZN10KMissleSetD1Ev@@Base+0x7526>
  5bef45:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef49:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5bef4f:	83 f8 07             	cmp    eax,0x7
  5bef52:	75 2e                	jne    5bef82 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d6b4>
  5bef54:	83 7d bc 11          	cmp    DWORD PTR [rbp-0x44],0x11
  5bef58:	75 28                	jne    5bef82 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d6b4>
  5bef5a:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef5e:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5bef64:	85 c0                	test   eax,eax
  5bef66:	75 0e                	jne    5bef76 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d6a8>
  5bef68:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef6c:	c7 80 c8 18 00 00 00 	mov    DWORD PTR [rax+0x18c8],0x0
  5bef73:	00 00 00 
  5bef76:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef7a:	48 89 c7             	mov    rdi,rax
  5bef7d:	e8 82 de ff ff       	call   5bce04 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8b536>
  5bef82:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef86:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bef8c:	be 2d 01 00 00       	mov    esi,0x12d
  5bef91:	48 89 c7             	mov    rdi,rax
  5bef94:	e8 a1 58 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bef99:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5bef9c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5befa0:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5befa6:	85 c0                	test   eax,eax
  5befa8:	75 18                	jne    5befc2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d6f4>
  5befaa:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  5befae:	7e 12                	jle    5befc2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d6f4>
  5befb0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5befb4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5befba:	48 89 c7             	mov    rdi,rax
  5befbd:	e8 bc ab 04 00       	call   609b7e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xa5ea>
  5befc2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5befc6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5befc9:	48 83 c0 20          	add    rax,0x20
  5befcd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5befd0:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  5befd4:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5befdb:	0f be d2             	movsx  edx,dl
  5befde:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  5befe2:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  5befe6:	be 10 00 00 00       	mov    esi,0x10
  5befeb:	48 89 df             	mov    rdi,rbx
  5befee:	ff d0                	call   rax
  5beff0:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5beff3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beff7:	8b 80 98 13 00 00    	mov    eax,DWORD PTR [rax+0x1398]
  5beffd:	85 c0                	test   eax,eax
  5befff:	7e 26                	jle    5bf027 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d759>
  5bf001:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5bf004:	6b c0 64             	imul   eax,eax,0x64
  5bf007:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  5bf00b:	8b 92 98 13 00 00    	mov    edx,DWORD PTR [rdx+0x1398]
  5bf011:	89 95 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],edx
  5bf017:	89 c2                	mov    edx,eax
  5bf019:	c1 fa 1f             	sar    edx,0x1f
  5bf01c:	f7 bd 6c ff ff ff    	idiv   DWORD PTR [rbp-0x94]
  5bf022:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5bf025:	eb 07                	jmp    5bf02e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d760>
  5bf027:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  5bf02e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bf032:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5bf038:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5bf03b:	75 0c                	jne    5bf049 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d77b>
  5bf03d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bf041:	48 89 c7             	mov    rdi,rax
  5bf044:	e8 6f af ff ff       	call   5b9fb8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886ea>
  5bf049:	48 81 c4 a0 00 00 00 	add    rsp,0xa0
  5bf050:	5b                   	pop    rbx
  5bf051:	41 5c                	pop    r12
  5bf053:	c9                   	leave
  5bf054:	c3                   	ret

# gs-attack-action-cue-timing-static-r1-20261029/skill-action8-enter.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005b9fb8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886ea>:
  5b9fb8:	55                   	push   rbp
  5b9fb9:	48 89 e5             	mov    rbp,rsp
  5b9fbc:	53                   	push   rbx
  5b9fbd:	48 83 ec 28          	sub    rsp,0x28
  5b9fc1:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5b9fc5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b9fc9:	48 89 c7             	mov    rdi,rax
  5b9fcc:	e8 27 d5 01 00       	call   5d74f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5c2a>
  5b9fd1:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5b9fd5:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5b9fda:	75 0a                	jne    5b9fe6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88718>
  5b9fdc:	b8 00 00 00 00       	mov    eax,0x0
  5b9fe1:	e9 f2 00 00 00       	jmp    5ba0d8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8880a>
  5b9fe6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b9fea:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b9ff1:	0f be d0             	movsx  edx,al
  5b9ff4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b9ff8:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9fff:	98                   	cwde
  5ba000:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  5ba004:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5ba00b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ba011:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ba017:	b9 00 00 00 00       	mov    ecx,0x0
  5ba01c:	89 c6                	mov    esi,eax
  5ba01e:	48 89 df             	mov    rdi,rbx
  5ba021:	e8 f8 a1 0f 00       	call   6b421e <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa43c>
  5ba026:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba02a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba030:	be c2 00 00 00       	mov    esi,0xc2
  5ba035:	48 89 c7             	mov    rdi,rax
  5ba038:	e8 fd a7 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5ba03d:	83 e0 01             	and    eax,0x1
  5ba040:	84 c0                	test   al,al
  5ba042:	74 38                	je     5ba07c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x887ae>
  5ba044:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba048:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba04e:	be c2 00 00 00       	mov    esi,0xc2
  5ba053:	48 89 c7             	mov    rdi,rax
  5ba056:	e8 df a7 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5ba05b:	89 c2                	mov    edx,eax
  5ba05d:	83 e2 fe             	and    edx,0xfffffffe
  5ba060:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba064:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba06a:	b9 00 00 00 00       	mov    ecx,0x0
  5ba06f:	be c2 00 00 00       	mov    esi,0xc2
  5ba074:	48 89 c7             	mov    rdi,rax
  5ba077:	e8 64 0b 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5ba07c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba080:	be 08 00 00 00       	mov    esi,0x8
  5ba085:	48 89 c7             	mov    rdi,rax
  5ba088:	e8 39 0e ff ff       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5ba08d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba091:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ba098:	0f be c8             	movsx  ecx,al
  5ba09b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba09f:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ba0a6:	0f bf d0             	movsx  edx,ax
  5ba0a9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba0ad:	41 b9 02 00 00 00    	mov    r9d,0x2
  5ba0b3:	f3 0f 10 05 e9 98 dd 	movss  xmm0,DWORD PTR [rip+0xdd98e9]        # 13939a4 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x304a4>
  5ba0ba:	00 
  5ba0bb:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ba0c1:	48 89 c6             	mov    rsi,rax
  5ba0c4:	48 8b 05 55 38 8d 01 	mov    rax,QWORD PTR [rip+0x18d3855]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5ba0cb:	48 89 c7             	mov    rdi,rax
  5ba0ce:	e8 77 71 10 00       	call   6c124a <_ZN13KSkillManagerD1Ev@@Base+0x2f4e>
  5ba0d3:	b8 01 00 00 00       	mov    eax,0x1
  5ba0d8:	48 83 c4 28          	add    rsp,0x28
  5ba0dc:	5b                   	pop    rbx
  5ba0dd:	c9                   	leave
  5ba0de:	c3                   	ret

# gs-skill-target-normalization-static-r1-20261029/target-mode-admission-prefix.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006a0776 <_ZN10KMissleSetD1Ev@@Base+0xb484>:
  6a0776:	55                   	push   rbp
  6a0777:	48 89 e5             	mov    rbp,rsp
  6a077a:	53                   	push   rbx
  6a077b:	48 81 ec 88 02 00 00 	sub    rsp,0x288
  6a0782:	48 89 bd 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],rdi
  6a0789:	89 b5 94 fd ff ff    	mov    DWORD PTR [rbp-0x26c],esi
  6a078f:	89 95 90 fd ff ff    	mov    DWORD PTR [rbp-0x270],edx
  6a0795:	48 89 8d 88 fd ff ff 	mov    QWORD PTR [rbp-0x278],rcx
  6a079c:	4c 89 85 80 fd ff ff 	mov    QWORD PTR [rbp-0x280],r8
  6a07a3:	48 8b 05 1e dd 7e 01 	mov    rax,QWORD PTR [rip+0x17edd1e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6a07aa:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a07b1:	8b 95 94 fd ff ff    	mov    edx,DWORD PTR [rbp-0x26c]
  6a07b7:	89 d6                	mov    esi,edx
  6a07b9:	48 89 c7             	mov    rdi,rax
  6a07bc:	e8 6d ac e1 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6a07c1:	48 89 85 38 fe ff ff 	mov    QWORD PTR [rbp-0x1c8],rax
  6a07c8:	48 83 bd 38 fe ff ff 	cmp    QWORD PTR [rbp-0x1c8],0x0
  6a07cf:	00 
  6a07d0:	75 0a                	jne    6a07dc <_ZN10KMissleSetD1Ev@@Base+0xb4ea>
  6a07d2:	b8 00 00 00 00       	mov    eax,0x0
  6a07d7:	e9 1d 20 00 00       	jmp    6a27f9 <_ZN10KMissleSetD1Ev@@Base+0xd507>
  6a07dc:	83 bd 90 fd ff ff 00 	cmp    DWORD PTR [rbp-0x270],0x0
  6a07e3:	7e 28                	jle    6a080d <_ZN10KMissleSetD1Ev@@Base+0xb51b>
  6a07e5:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  6a07ec:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a07ef:	ba 01 00 00 00       	mov    edx,0x1
  6a07f4:	89 c6                	mov    esi,eax
  6a07f6:	48 8b 05 23 d1 7e 01 	mov    rax,QWORD PTR [rip+0x17ed123]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  6a07fd:	48 89 c7             	mov    rdi,rax
  6a0800:	e8 b3 69 f3 ff       	call   5d71b8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa58ea>
  6a0805:	3b 85 90 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x270]
  6a080b:	7d 07                	jge    6a0814 <_ZN10KMissleSetD1Ev@@Base+0xb522>
  6a080d:	b8 01 00 00 00       	mov    eax,0x1
  6a0812:	eb 05                	jmp    6a0819 <_ZN10KMissleSetD1Ev@@Base+0xb527>
  6a0814:	b8 00 00 00 00       	mov    eax,0x0
  6a0819:	84 c0                	test   al,al
  6a081b:	74 0a                	je     6a0827 <_ZN10KMissleSetD1Ev@@Base+0xb535>
  6a081d:	b8 00 00 00 00       	mov    eax,0x0
  6a0822:	e9 d2 1f 00 00       	jmp    6a27f9 <_ZN10KMissleSetD1Ev@@Base+0xd507>
  6a0827:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6a082e:	8b 00                	mov    eax,DWORD PTR [rax]
  6a0830:	83 f8 fe             	cmp    eax,0xfffffffe
  6a0833:	0f 84 f2 00 00 00    	je     6a092b <_ZN10KMissleSetD1Ev@@Base+0xb639>
  6a0839:	83 f8 ff             	cmp    eax,0xffffffff
  6a083c:	0f 85 6a 01 00 00    	jne    6a09ac <_ZN10KMissleSetD1Ev@@Base+0xb6ba>
  6a0842:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6a0849:	8b 00                	mov    eax,DWORD PTR [rax]
  6a084b:	89 c1                	mov    ecx,eax
  6a084d:	48 8b 85 38 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c8]
  6a0854:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  6a0857:	48 8b 85 38 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c8]
  6a085e:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a0861:	89 c6                	mov    esi,eax
  6a0863:	48 8b 05 7e c1 7e 01 	mov    rax,QWORD PTR [rip+0x17ec17e]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6a086a:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  6a0871:	e8 94 0b fa ff       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  6a0876:	89 85 f0 fd ff ff    	mov    DWORD PTR [rbp-0x210],eax
  6a087c:	8b 85 f0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x210]
  6a0882:	85 c0                	test   eax,eax
  6a0884:	7e 14                	jle    6a089a <_ZN10KMissleSetD1Ev@@Base+0xb5a8>
  6a0886:	48 8b 05 c3 a9 7e 01 	mov    rax,QWORD PTR [rip+0x17ea9c3]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6a088d:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  6a0890:	8b 85 f0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x210]
  6a0896:	39 c2                	cmp    edx,eax
  6a0898:	7f 0a                	jg     6a08a4 <_ZN10KMissleSetD1Ev@@Base+0xb5b2>
  6a089a:	b8 00 00 00 00       	mov    eax,0x0
  6a089f:	e9 55 1f 00 00       	jmp    6a27f9 <_ZN10KMissleSetD1Ev@@Base+0xd507>
  6a08a4:	8b 95 f0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x210]
  6a08aa:	48 8b 05 17 dc 7e 01 	mov    rax,QWORD PTR [rip+0x17edc17]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6a08b1:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a08b8:	89 d6                	mov    esi,edx
  6a08ba:	48 89 c7             	mov    rdi,rax
  6a08bd:	e8 6c ab e1 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6a08c2:	48 89 85 e0 fd ff ff 	mov    QWORD PTR [rbp-0x220],rax
  6a08c9:	48 8b 85 e0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x220]
  6a08d0:	48 85 c0             	test   rax,rax
  6a08d3:	75 0a                	jne    6a08df <_ZN10KMissleSetD1Ev@@Base+0xb5ed>
  6a08d5:	b8 00 00 00 00       	mov    eax,0x0
  6a08da:	e9 1a 1f 00 00       	jmp    6a27f9 <_ZN10KMissleSetD1Ev@@Base+0xd507>
  6a08df:	48 8b 85 e0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x220]
  6a08e6:	48 89 c7             	mov    rdi,rax
  6a08e9:	e8 2c 03 f3 ff       	call   5d0c1a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f34c>
  6a08ee:	85 c0                	test   eax,eax
  6a08f0:	0f 95 c0             	setne  al
  6a08f3:	84 c0                	test   al,al
  6a08f5:	0f 84 56 01 00 00    	je     6a0a51 <_ZN10KMissleSetD1Ev@@Base+0xb75f>
  6a08fb:	48 8b 85 e0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x220]
  6a0902:	48 8b 95 38 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1c8]
  6a0909:	48 89 d6             	mov    rsi,rdx
  6a090c:	48 89 c7             	mov    rdi,rax
  6a090f:	e8 58 06 f3 ff       	call   5d0f6c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f69e>
  6a0914:	85 c0                	test   eax,eax
  6a0916:	0f 94 c0             	sete   al
  6a0919:	84 c0                	test   al,al
  6a091b:	0f 84 33 01 00 00    	je     6a0a54 <_ZN10KMissleSetD1Ev@@Base+0xb762>
  6a0921:	b8 00 00 00 00       	mov    eax,0x0
  6a0926:	e9 ce 1e 00 00       	jmp    6a27f9 <_ZN10KMissleSetD1Ev@@Base+0xd507>
  6a092b:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6a0932:	8b 00                	mov    eax,DWORD PTR [rax]
  6a0934:	89 c6                	mov    esi,eax
  6a0936:	48 8b 05 c3 d6 7e 01 	mov    rax,QWORD PTR [rip+0x17ed6c3]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a093d:	48 89 c7             	mov    rdi,rax
  6a0940:	e8 63 6f f3 ff       	call   5d78a8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5fda>
  6a0945:	89 85 f0 fd ff ff    	mov    DWORD PTR [rbp-0x210],eax
  6a094b:	8b 85 f0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x210]
  6a0951:	85 c0                	test   eax,eax
  6a0953:	7e 14                	jle    6a0969 <_ZN10KMissleSetD1Ev@@Base+0xb677>
  6a0955:	48 8b 05 f4 a8 7e 01 	mov    rax,QWORD PTR [rip+0x17ea8f4]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6a095c:	8b 50 14             	mov    edx,DWORD PTR [rax+0x14]
  6a095f:	8b 85 f0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x210]
  6a0965:	39 c2                	cmp    edx,eax
  6a0967:	7f 0a                	jg     6a0973 <_ZN10KMissleSetD1Ev@@Base+0xb681>
  6a0969:	b8 00 00 00 00       	mov    eax,0x0
  6a096e:	e9 86 1e 00 00       	jmp    6a27f9 <_ZN10KMissleSetD1Ev@@Base+0xd507>
  6a0973:	48 8b 05 86 d6 7e 01 	mov    rax,QWORD PTR [rip+0x17ed686]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a097a:	48 89 c7             	mov    rdi,rax
  6a097d:	e8 50 6f f3 ff       	call   5d78d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6004>
  6a0982:	48 89 c1             	mov    rcx,rax
  6a0985:	8b 85 f0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x210]
  6a098b:	48 63 d0             	movsxd rdx,eax
  6a098e:	48 89 d0             	mov    rax,rdx
  6a0991:	48 c1 e0 03          	shl    rax,0x3
  6a0995:	48 01 d0             	add    rax,rdx
  6a0998:	48 c1 e0 05          	shl    rax,0x5
  6a099c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a09a0:	48 89 85 e0 fd ff ff 	mov    QWORD PTR [rbp-0x220],rax
  6a09a7:	e9 a9 00 00 00       	jmp    6a0a55 <_ZN10KMissleSetD1Ev@@Base+0xb763>

# gs-skill-target-normalization-static-r1-20261029/type11-self-rewrite.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006a0afa <_ZN10KMissleSetD1Ev@@Base+0xb808>:
  6a0afa:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  6a0b01:	48 89 85 60 fe ff ff 	mov    QWORD PTR [rbp-0x1a0],rax
  6a0b08:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  6a0b0f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6a0b12:	83 e8 05             	sub    eax,0x5
  6a0b15:	83 f8 1a             	cmp    eax,0x1a
  6a0b18:	0f 87 1e 09 00 00    	ja     6a143c <_ZN10KMissleSetD1Ev@@Base+0xc14a>
  6a0b1e:	89 c0                	mov    eax,eax
  6a0b20:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6a0b27:	00 
  6a0b28:	48 8d 05 dd 34 d1 00 	lea    rax,[rip+0xd134dd]        # 13b400c <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x50b0c>
  6a0b2f:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  6a0b32:	48 63 d0             	movsxd rdx,eax
  6a0b35:	48 8d 05 d0 34 d1 00 	lea    rax,[rip+0xd134d0]        # 13b400c <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x50b0c>
  6a0b3c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a0b40:	ff e0                	jmp    rax
  6a0b42:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6a0b49:	8b 00                	mov    eax,DWORD PTR [rax]
  6a0b4b:	83 f8 ff             	cmp    eax,0xffffffff
  6a0b4e:	74 41                	je     6a0b91 <_ZN10KMissleSetD1Ev@@Base+0xb89f>
  6a0b50:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6a0b57:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  6a0b5d:	48 8b 85 38 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c8]
  6a0b64:	48 89 c7             	mov    rdi,rax
  6a0b67:	e8 5e 93 e1 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  6a0b6c:	89 c2                	mov    edx,eax
  6a0b6e:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6a0b75:	89 10                	mov    DWORD PTR [rax],edx
  6a0b77:	8b 85 94 fd ff ff    	mov    eax,DWORD PTR [rbp-0x26c]
  6a0b7d:	89 85 f0 fd ff ff    	mov    DWORD PTR [rbp-0x210],eax
  6a0b83:	48 8b 85 38 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c8]
  6a0b8a:	48 89 85 e0 fd ff ff 	mov    QWORD PTR [rbp-0x220],rax

# gs-skill-phase-script-boundary-static-r2-20261029/phase-script-dispatch.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006c124a <_ZN13KSkillManagerD1Ev@@Base+0x2f4e>:
  6c124a:	55                   	push   rbp
  6c124b:	48 89 e5             	mov    rbp,rsp
  6c124e:	53                   	push   rbx
  6c124f:	48 81 ec e8 00 00 00 	sub    rsp,0xe8
  6c1256:	48 89 bd 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdi
  6c125d:	48 89 b5 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rsi
  6c1264:	89 95 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],edx
  6c126a:	89 8d 38 ff ff ff    	mov    DWORD PTR [rbp-0xc8],ecx
  6c1270:	44 89 85 34 ff ff ff 	mov    DWORD PTR [rbp-0xcc],r8d
  6c1277:	f3 0f 11 85 30 ff ff 	movss  DWORD PTR [rbp-0xd0],xmm0
  6c127e:	ff 
  6c127f:	44 89 8d 2c ff ff ff 	mov    DWORD PTR [rbp-0xd4],r9d
  6c1286:	48 83 bd 40 ff ff ff 	cmp    QWORD PTR [rbp-0xc0],0x0
  6c128d:	00 
  6c128e:	0f 84 e4 05 00 00    	je     6c1878 <_ZN13KSkillManagerD1Ev@@Base+0x357c>
  6c1294:	48 c7 45 b8 00 00 00 	mov    QWORD PTR [rbp-0x48],0x0
  6c129b:	00 
  6c129c:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  6c12a3:	00 
  6c12a4:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  6c12ab:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c12ae:	48 83 c0 08          	add    rax,0x8
  6c12b2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c12b5:	48 8b 95 40 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc0]
  6c12bc:	48 89 d7             	mov    rdi,rdx
  6c12bf:	ff d0                	call   rax
  6c12c1:	85 c0                	test   eax,eax
  6c12c3:	0f 95 c0             	setne  al
  6c12c6:	84 c0                	test   al,al
  6c12c8:	74 1d                	je     6c12e7 <_ZN13KSkillManagerD1Ev@@Base+0x2feb>
  6c12ca:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  6c12d1:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6c12d5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6c12d9:	48 89 c7             	mov    rdi,rax
  6c12dc:	e8 71 21 e2 ff       	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  6c12e1:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  6c12e5:	eb 41                	jmp    6c1328 <_ZN13KSkillManagerD1Ev@@Base+0x302c>
  6c12e7:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  6c12ee:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c12f1:	48 83 c0 10          	add    rax,0x10
  6c12f5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c12f8:	48 8b 95 40 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc0]
  6c12ff:	48 89 d7             	mov    rdi,rdx
  6c1302:	ff d0                	call   rax
  6c1304:	85 c0                	test   eax,eax
  6c1306:	0f 95 c0             	setne  al
  6c1309:	84 c0                	test   al,al
  6c130b:	74 1b                	je     6c1328 <_ZN13KSkillManagerD1Ev@@Base+0x302c>
  6c130d:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  6c1314:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  6c1318:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6c131c:	48 89 c7             	mov    rdi,rax
  6c131f:	e8 70 e8 f3 ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  6c1324:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6c1328:	48 8d 35 a9 0c d0 00 	lea    rsi,[rip+0xd00ca9]        # 13c1fd8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x378>
  6c132f:	48 8b 05 6a bf 7c 01 	mov    rax,QWORD PTR [rip+0x17cbf6a]        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  6c1336:	48 89 c7             	mov    rdi,rax
  6c1339:	e8 4e 51 03 00       	call   6f648c <_ZN11KSortScriptD1Ev@@Base+0xba0>
  6c133e:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6c1342:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  6c1347:	0f 84 2e 05 00 00    	je     6c187b <_ZN13KSkillManagerD1Ev@@Base+0x357f>
  6c134d:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6c1352:	74 1e                	je     6c1372 <_ZN13KSkillManagerD1Ev@@Base+0x3076>
  6c1354:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6c1358:	48 89 c7             	mov    rdi,rax
  6c135b:	e8 94 bb e1 ff       	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  6c1360:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  6c1364:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c1368:	48 89 c7             	mov    rdi,rax
  6c136b:	e8 36 68 8a 00       	call   f67ba6 <_ZN8KMemListD1Ev@@Base+0x6f64>
  6c1370:	eb 14                	jmp    6c1386 <_ZN13KSkillManagerD1Ev@@Base+0x308a>
  6c1372:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c1376:	f2 0f 10 05 82 cd d0 	movsd  xmm0,QWORD PTR [rip+0xd0cd82]        # 13ce100 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xc4a0>
  6c137d:	00 
  6c137e:	48 89 c7             	mov    rdi,rax
  6c1381:	e8 20 68 8a 00       	call   f67ba6 <_ZN8KMemListD1Ev@@Base+0x6f64>
  6c1386:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c138a:	48 8d 35 31 0d d0 00 	lea    rsi,[rip+0xd00d31]        # 13c20c2 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x462>
  6c1391:	48 89 c7             	mov    rdi,rax
  6c1394:	e8 11 67 8a 00       	call   f67aaa <_ZN8KMemListD1Ev@@Base+0x6e68>
  6c1399:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  6c13a0:	00 00 00 
  6c13a3:	83 bd 34 ff ff ff 00 	cmp    DWORD PTR [rbp-0xcc],0x0
  6c13aa:	0f 88 a7 01 00 00    	js     6c1557 <_ZN13KSkillManagerD1Ev@@Base+0x325b>
  6c13b0:	0f 57 c9             	xorps  xmm1,xmm1
  6c13b3:	f3 0f 10 85 30 ff ff 	movss  xmm0,DWORD PTR [rbp-0xd0]
  6c13ba:	ff 
  6c13bb:	0f 2e c1             	ucomiss xmm0,xmm1
  6c13be:	0f 97 c0             	seta   al
  6c13c1:	84 c0                	test   al,al
  6c13c3:	0f 84 8e 01 00 00    	je     6c1557 <_ZN13KSkillManagerD1Ev@@Base+0x325b>
  6c13c9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6c13d0:	48 05 c8 01 00 00    	add    rax,0x1c8
  6c13d6:	48 89 c7             	mov    rdi,rax
  6c13d9:	e8 8c 3e e3 ff       	call   4f526a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1ec4>
  6c13de:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  6c13e5:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6c13ec:	48 8d 90 c8 01 00 00 	lea    rdx,[rax+0x1c8]
  6c13f3:	48 8d 85 3c ff ff ff 	lea    rax,[rbp-0xc4]
  6c13fa:	48 89 c6             	mov    rsi,rax
  6c13fd:	48 89 d7             	mov    rdi,rdx
  6c1400:	e8 3f 3e e3 ff       	call   4f5244 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1e9e>
  6c1405:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  6c140c:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  6c1413:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  6c141a:	48 89 d6             	mov    rsi,rdx
  6c141d:	48 89 c7             	mov    rdi,rax
  6c1420:	e8 81 5d f5 ff       	call   6171a6 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x17c12>
  6c1425:	84 c0                	test   al,al
  6c1427:	0f 84 2a 01 00 00    	je     6c1557 <_ZN13KSkillManagerD1Ev@@Base+0x325b>
  6c142d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6c1434:	48 8d 90 c8 01 00 00 	lea    rdx,[rax+0x1c8]
  6c143b:	48 8d 85 3c ff ff ff 	lea    rax,[rbp-0xc4]
  6c1442:	48 89 c6             	mov    rsi,rax
  6c1445:	48 89 d7             	mov    rdi,rdx
  6c1448:	e8 85 3c e3 ff       	call   4f50d2 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1d2c>
  6c144d:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6c1451:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  6c1458:	e9 e0 00 00 00       	jmp    6c153d <_ZN13KSkillManagerD1Ev@@Base+0x3241>
  6c145d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6c1460:	48 63 d0             	movsxd rdx,eax
  6c1463:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c1467:	48 89 d6             	mov    rsi,rdx
  6c146a:	48 89 c7             	mov    rdi,rax
  6c146d:	e8 70 39 e1 ff       	call   4d4de2 <_ZN9KBlueBossD1Ev@@Base+0x2fc>
  6c1472:	8b 00                	mov    eax,DWORD PTR [rax]
  6c1474:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  6c1478:	f3 0f 5e 85 30 ff ff 	divss  xmm0,DWORD PTR [rbp-0xd0]
  6c147f:	ff 
  6c1480:	f3 0f 2c c0          	cvttss2si eax,xmm0
  6c1484:	3b 85 34 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xcc]
  6c148a:	0f 94 c0             	sete   al
  6c148d:	84 c0                	test   al,al
  6c148f:	0f 84 a4 00 00 00    	je     6c1539 <_ZN13KSkillManagerD1Ev@@Base+0x323d>
  6c1495:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6c149a:	74 16                	je     6c14b2 <_ZN13KSkillManagerD1Ev@@Base+0x31b6>
  6c149c:	48 8d 3d 35 0b d0 00 	lea    rdi,[rip+0xd00b35]        # 13c1fd8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x378>
  6c14a3:	e8 63 53 89 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  6c14a8:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6c14ac:	89 82 a8 75 08 00    	mov    DWORD PTR [rdx+0x875a8],eax
  6c14b2:	48 8d 95 5c ff ff ff 	lea    rdx,[rbp-0xa4]
  6c14b9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c14bd:	48 89 d6             	mov    rsi,rdx
  6c14c0:	48 89 c7             	mov    rdi,rax
  6c14c3:	e8 86 64 8a 00       	call   f6794e <_ZN8KMemListD1Ev@@Base+0x6d0c>
  6c14c8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c14cc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c14cf:	48 83 c0 38          	add    rax,0x38
  6c14d3:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6c14d6:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6c14d9:	48 63 d0             	movsxd rdx,eax
  6c14dc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c14e0:	48 89 d6             	mov    rsi,rdx
  6c14e3:	48 89 c7             	mov    rdi,rax
  6c14e6:	e8 f7 38 e1 ff       	call   4d4de2 <_ZN9KBlueBossD1Ev@@Base+0x2fc>
  6c14eb:	8b 30                	mov    esi,DWORD PTR [rax]
  6c14ed:	8b 8d 3c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xc4]
  6c14f3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c14f7:	8b 95 38 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc8]
  6c14fd:	89 14 24             	mov    DWORD PTR [rsp],edx
  6c1500:	41 89 f1             	mov    r9d,esi
  6c1503:	41 89 c8             	mov    r8d,ecx
  6c1506:	48 8d 0d c1 0b d0 00 	lea    rcx,[rip+0xd00bc1]        # 13c20ce <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x46e>
  6c150d:	ba 00 00 00 00       	mov    edx,0x0
  6c1512:	48 8d 35 b9 0b d0 00 	lea    rsi,[rip+0xd00bb9]        # 13c20d2 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x472>
  6c1519:	48 89 c7             	mov    rdi,rax
  6c151c:	b8 00 00 00 00       	mov    eax,0x0
  6c1521:	ff d3                	call   rbx
  6c1523:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  6c1529:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c152d:	89 d6                	mov    esi,edx
  6c152f:	48 89 c7             	mov    rdi,rax
  6c1532:	e8 57 64 8a 00       	call   f6798e <_ZN8KMemListD1Ev@@Base+0x6d4c>
  6c1537:	eb 1e                	jmp    6c1557 <_ZN13KSkillManagerD1Ev@@Base+0x325b>
  6c1539:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  6c153d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c1541:	48 89 c7             	mov    rdi,rax
  6c1544:	e8 6f 38 e1 ff       	call   4d4db8 <_ZN9KBlueBossD1Ev@@Base+0x2d2>
  6c1549:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  6c154c:	0f 9f c0             	setg   al
  6c154f:	84 c0                	test   al,al
  6c1551:	0f 85 06 ff ff ff    	jne    6c145d <_ZN13KSkillManagerD1Ev@@Base+0x3161>
  6c1557:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  6c155d:	85 c0                	test   eax,eax
  6c155f:	0f 88 17 03 00 00    	js     6c187c <_ZN13KSkillManagerD1Ev@@Base+0x3580>
  6c1565:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  6c156b:	83 f8 03             	cmp    eax,0x3
  6c156e:	0f 8f 08 03 00 00    	jg     6c187c <_ZN13KSkillManagerD1Ev@@Base+0x3580>
  6c1574:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6c157b:	48 05 f8 01 00 00    	add    rax,0x1f8
  6c1581:	48 89 c7             	mov    rdi,rax
  6c1584:	e8 f5 22 e3 ff       	call   4f387e <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x4d8>
  6c1589:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  6c158d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6c1594:	48 8d 90 f8 01 00 00 	lea    rdx,[rax+0x1f8]
  6c159b:	48 8d 85 3c ff ff ff 	lea    rax,[rbp-0xc4]
  6c15a2:	48 89 c6             	mov    rsi,rax
  6c15a5:	48 89 d7             	mov    rdi,rdx
  6c15a8:	e8 ab 22 e3 ff       	call   4f3858 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x4b2>
  6c15ad:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6c15b1:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  6c15b5:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6c15b9:	48 89 d6             	mov    rsi,rdx
  6c15bc:	48 89 c7             	mov    rdi,rax
  6c15bf:	e8 fa 99 e8 ff       	call   54afbe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x196f0>
  6c15c4:	84 c0                	test   al,al
  6c15c6:	0f 84 df 00 00 00    	je     6c16ab <_ZN13KSkillManagerD1Ev@@Base+0x33af>
  6c15cc:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6c15d3:	48 8d 90 f8 01 00 00 	lea    rdx,[rax+0x1f8]
  6c15da:	48 8d 85 3c ff ff ff 	lea    rax,[rbp-0xc4]
  6c15e1:	48 89 c6             	mov    rsi,rax
  6c15e4:	48 89 d7             	mov    rdi,rdx
  6c15e7:	e8 84 21 e3 ff       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  6c15ec:	8b 10                	mov    edx,DWORD PTR [rax]
  6c15ee:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  6c15f4:	89 d3                	mov    ebx,edx
  6c15f6:	89 c1                	mov    ecx,eax
  6c15f8:	d3 fb                	sar    ebx,cl
  6c15fa:	89 d8                	mov    eax,ebx
  6c15fc:	83 e0 01             	and    eax,0x1
  6c15ff:	84 c0                	test   al,al
  6c1601:	0f 84 a4 00 00 00    	je     6c16ab <_ZN13KSkillManagerD1Ev@@Base+0x33af>
  6c1607:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6c160c:	74 16                	je     6c1624 <_ZN13KSkillManagerD1Ev@@Base+0x3328>
  6c160e:	48 8d 3d c3 09 d0 00 	lea    rdi,[rip+0xd009c3]        # 13c1fd8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x378>
  6c1615:	e8 f1 51 89 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  6c161a:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6c161e:	89 82 a8 75 08 00    	mov    DWORD PTR [rdx+0x875a8],eax
  6c1624:	48 8d 95 5c ff ff ff 	lea    rdx,[rbp-0xa4]
  6c162b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c162f:	48 89 d6             	mov    rsi,rdx
  6c1632:	48 89 c7             	mov    rdi,rax
  6c1635:	e8 14 63 8a 00       	call   f6794e <_ZN8KMemListD1Ev@@Base+0x6d0c>
  6c163a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c163e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c1641:	48 83 c0 38          	add    rax,0x38
  6c1645:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6c1648:	8b 8d 3c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xc4]
  6c164e:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  6c1654:	48 98                	cdqe
  6c1656:	48 89 c2             	mov    rdx,rax
  6c1659:	48 c1 e2 05          	shl    rdx,0x5
  6c165d:	48 8b 05 bc af 7c 01 	mov    rax,QWORD PTR [rip+0x17cafbc]        # 1e8c620 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xaca9c0>
  6c1664:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c1668:	48 89 c6             	mov    rsi,rax
  6c166b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c166f:	8b 95 38 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc8]
  6c1675:	89 14 24             	mov    DWORD PTR [rsp],edx
  6c1678:	41 b9 ff ff ff ff    	mov    r9d,0xffffffff
  6c167e:	41 89 c8             	mov    r8d,ecx
  6c1681:	48 8d 0d 46 0a d0 00 	lea    rcx,[rip+0xd00a46]        # 13c20ce <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x46e>
  6c1688:	ba 00 00 00 00       	mov    edx,0x0
  6c168d:	48 89 c7             	mov    rdi,rax
  6c1690:	b8 00 00 00 00       	mov    eax,0x0
  6c1695:	ff d3                	call   rbx
  6c1697:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  6c169d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c16a1:	89 d6                	mov    esi,edx
  6c16a3:	48 89 c7             	mov    rdi,rax
  6c16a6:	e8 e3 62 8a 00       	call   f6798e <_ZN8KMemListD1Ev@@Base+0x6d4c>
  6c16ab:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  6c16b1:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6c16b8:	89 d6                	mov    esi,edx
  6c16ba:	48 89 c7             	mov    rdi,rax
  6c16bd:	e8 8e 5b f1 ff       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  6c16c2:	89 85 58 ff ff ff    	mov    DWORD PTR [rbp-0xa8],eax
  6c16c8:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6c16cf:	48 05 28 02 00 00    	add    rax,0x228
  6c16d5:	48 89 c7             	mov    rdi,rax
  6c16d8:	e8 8d 3b e3 ff       	call   4f526a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1ec4>
  6c16dd:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  6c16e1:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6c16e8:	48 8d 90 28 02 00 00 	lea    rdx,[rax+0x228]
  6c16ef:	48 8d 85 58 ff ff ff 	lea    rax,[rbp-0xa8]
  6c16f6:	48 89 c6             	mov    rsi,rax
  6c16f9:	48 89 d7             	mov    rdi,rdx
  6c16fc:	e8 43 3b e3 ff       	call   4f5244 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1e9e>
  6c1701:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  6c1705:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  6c1709:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6c170d:	48 89 d6             	mov    rsi,rdx
  6c1710:	48 89 c7             	mov    rdi,rax
  6c1713:	e8 8e 5a f5 ff       	call   6171a6 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x17c12>
  6c1718:	84 c0                	test   al,al
  6c171a:	0f 84 5c 01 00 00    	je     6c187c <_ZN13KSkillManagerD1Ev@@Base+0x3580>
  6c1720:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6c1727:	48 8d 90 28 02 00 00 	lea    rdx,[rax+0x228]
  6c172e:	48 8d 85 58 ff ff ff 	lea    rax,[rbp-0xa8]
  6c1735:	48 89 c6             	mov    rsi,rax
  6c1738:	48 89 d7             	mov    rdi,rdx
  6c173b:	e8 92 39 e3 ff       	call   4f50d2 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1d2c>
  6c1740:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6c1744:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6c1748:	be 00 00 00 00       	mov    esi,0x0
  6c174d:	48 89 c7             	mov    rdi,rax
  6c1750:	e8 8d 36 e1 ff       	call   4d4de2 <_ZN9KBlueBossD1Ev@@Base+0x2fc>
  6c1755:	8b 10                	mov    edx,DWORD PTR [rax]
  6c1757:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  6c175d:	89 d3                	mov    ebx,edx
  6c175f:	89 c1                	mov    ecx,eax
  6c1761:	d3 fb                	sar    ebx,cl
  6c1763:	89 d8                	mov    eax,ebx
  6c1765:	83 e0 01             	and    eax,0x1
  6c1768:	84 c0                	test   al,al
  6c176a:	0f 84 0c 01 00 00    	je     6c187c <_ZN13KSkillManagerD1Ev@@Base+0x3580>
  6c1770:	c6 45 eb 00          	mov    BYTE PTR [rbp-0x15],0x0
  6c1774:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  6c177b:	eb 30                	jmp    6c17ad <_ZN13KSkillManagerD1Ev@@Base+0x34b1>
  6c177d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6c1780:	48 63 d0             	movsxd rdx,eax
  6c1783:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6c1787:	48 89 d6             	mov    rsi,rdx
  6c178a:	48 89 c7             	mov    rdi,rax
  6c178d:	e8 50 36 e1 ff       	call   4d4de2 <_ZN9KBlueBossD1Ev@@Base+0x2fc>
  6c1792:	8b 10                	mov    edx,DWORD PTR [rax]
  6c1794:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  6c179a:	39 c2                	cmp    edx,eax
  6c179c:	0f 94 c0             	sete   al
  6c179f:	84 c0                	test   al,al
  6c17a1:	74 06                	je     6c17a9 <_ZN13KSkillManagerD1Ev@@Base+0x34ad>
  6c17a3:	c6 45 eb 01          	mov    BYTE PTR [rbp-0x15],0x1
  6c17a7:	eb 1a                	jmp    6c17c3 <_ZN13KSkillManagerD1Ev@@Base+0x34c7>
  6c17a9:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6c17ad:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6c17b1:	48 89 c7             	mov    rdi,rax
  6c17b4:	e8 ff 35 e1 ff       	call   4d4db8 <_ZN9KBlueBossD1Ev@@Base+0x2d2>
  6c17b9:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6c17bc:	0f 9f c0             	setg   al
  6c17bf:	84 c0                	test   al,al
  6c17c1:	75 ba                	jne    6c177d <_ZN13KSkillManagerD1Ev@@Base+0x3481>
  6c17c3:	0f b6 45 eb          	movzx  eax,BYTE PTR [rbp-0x15]
  6c17c7:	83 f0 01             	xor    eax,0x1
  6c17ca:	84 c0                	test   al,al
  6c17cc:	0f 84 aa 00 00 00    	je     6c187c <_ZN13KSkillManagerD1Ev@@Base+0x3580>
  6c17d2:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6c17d7:	74 16                	je     6c17ef <_ZN13KSkillManagerD1Ev@@Base+0x34f3>
  6c17d9:	48 8d 3d f8 07 d0 00 	lea    rdi,[rip+0xd007f8]        # 13c1fd8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x378>
  6c17e0:	e8 26 50 89 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  6c17e5:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6c17e9:	89 82 a8 75 08 00    	mov    DWORD PTR [rdx+0x875a8],eax
  6c17ef:	48 8d 95 5c ff ff ff 	lea    rdx,[rbp-0xa4]
  6c17f6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c17fa:	48 89 d6             	mov    rsi,rdx
  6c17fd:	48 89 c7             	mov    rdi,rax
  6c1800:	e8 49 61 8a 00       	call   f6794e <_ZN8KMemListD1Ev@@Base+0x6d0c>
  6c1805:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c1809:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c180c:	48 83 c0 38          	add    rax,0x38
  6c1810:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6c1813:	8b 8d 58 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xa8]
  6c1819:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  6c181f:	48 98                	cdqe
  6c1821:	48 89 c2             	mov    rdx,rax
  6c1824:	48 c1 e2 05          	shl    rdx,0x5
  6c1828:	48 8b 05 f1 ad 7c 01 	mov    rax,QWORD PTR [rip+0x17cadf1]        # 1e8c620 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xaca9c0>
  6c182f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c1833:	48 89 c6             	mov    rsi,rax
  6c1836:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c183a:	8b 95 38 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc8]
  6c1840:	89 14 24             	mov    DWORD PTR [rsp],edx
  6c1843:	41 89 c9             	mov    r9d,ecx
  6c1846:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6c184c:	48 8d 0d 7b 08 d0 00 	lea    rcx,[rip+0xd0087b]        # 13c20ce <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x46e>
  6c1853:	ba 00 00 00 00       	mov    edx,0x0
  6c1858:	48 89 c7             	mov    rdi,rax
  6c185b:	b8 00 00 00 00       	mov    eax,0x0
  6c1860:	ff d3                	call   rbx
  6c1862:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  6c1868:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c186c:	89 d6                	mov    esi,edx
  6c186e:	48 89 c7             	mov    rdi,rax
  6c1871:	e8 18 61 8a 00       	call   f6798e <_ZN8KMemListD1Ev@@Base+0x6d4c>
  6c1876:	eb 04                	jmp    6c187c <_ZN13KSkillManagerD1Ev@@Base+0x3580>
  6c1878:	90                   	nop
  6c1879:	eb 01                	jmp    6c187c <_ZN13KSkillManagerD1Ev@@Base+0x3580>
  6c187b:	90                   	nop
  6c187c:	48 81 c4 e8 00 00 00 	add    rsp,0xe8
  6c1883:	5b                   	pop    rbx
  6c1884:	c9                   	leave
  6c1885:	c3                   	ret
