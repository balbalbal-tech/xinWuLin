
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006ceb90 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4886>:
  6ceb90:	48 8b 05 31 f9 7b 01 	mov    rax,QWORD PTR [rip+0x17bf931]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ceb97:	48 8d b8 b8 a9 12 00 	lea    rdi,[rax+0x12a9b8]
  6ceb9e:	e8 fb 3d 89 00       	call   f6299e <_ZN8KMemListD1Ev@@Base+0x1d5c>
  6ceba3:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  6ceba6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cebaa:	48 83 c0 68          	add    rax,0x68
  6cebae:	48 89 c7             	mov    rdi,rax
  6cebb1:	e8 f2 37 e2 ff       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6cebb6:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6cebba:	e9 9c 00 00 00       	jmp    6cec5b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4951>
  6cebbf:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6cebc3:	48 89 c7             	mov    rdi,rax
  6cebc6:	e8 41 37 e2 ff       	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cebcb:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  6cebcf:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cebd3:	8b 80 78 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f78]
  6cebd9:	89 c2                	mov    edx,eax
  6cebdb:	c1 ea 1f             	shr    edx,0x1f
  6cebde:	8d 04 02             	lea    eax,[rdx+rax*1]
  6cebe1:	d1 f8                	sar    eax,1
  6cebe3:	3b 45 a4             	cmp    eax,DWORD PTR [rbp-0x5c]
  6cebe6:	75 3c                	jne    6cec24 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x491a>
  6cebe8:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cebec:	8b 80 78 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f78]
  6cebf2:	83 e0 01             	and    eax,0x1
  6cebf5:	84 c0                	test   al,al
  6cebf7:	74 2b                	je     6cec24 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x491a>
  6cebf9:	48 8b 05 20 d7 7b 01 	mov    rax,QWORD PTR [rip+0x17bd720]        # 1e8c320 <g_ObjSet@@Base-0xb4da40>
  6cec00:	48 89 c7             	mov    rdi,rax
  6cec03:	e8 0a 38 e2 ff       	call   4f2412 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9590>
  6cec08:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  6cec0c:	8b 52 18             	mov    edx,DWORD PTR [rdx+0x18]
  6cec0f:	48 63 d2             	movsxd rdx,edx
  6cec12:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cec19:	48 01 d0             	add    rax,rdx
  6cec1c:	48 89 c7             	mov    rdi,rax
  6cec1f:	e8 60 c9 0d 00       	call   7ab584 <_ZN13KItemTemplateD1Ev@@Base+0x2159a>
  6cec24:	83 45 a4 01          	add    DWORD PTR [rbp-0x5c],0x1
  6cec28:	48 8b 05 f1 d6 7b 01 	mov    rax,QWORD PTR [rip+0x17bd6f1]        # 1e8c320 <g_ObjSet@@Base-0xb4da40>
  6cec2f:	48 89 c7             	mov    rdi,rax
  6cec32:	e8 db 37 e2 ff       	call   4f2412 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9590>
  6cec37:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  6cec3b:	8b 52 18             	mov    edx,DWORD PTR [rdx+0x18]
  6cec3e:	48 63 d2             	movsxd rdx,edx
  6cec41:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cec48:	48 01 d0             	add    rax,rdx
  6cec4b:	48 89 c7             	mov    rdi,rax
  6cec4e:	e8 b5 c1 0d 00       	call   7aae08 <_ZN13KItemTemplateD1Ev@@Base+0x20e1e>
  6cec53:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6cec57:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6cec5b:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  6cec60:	0f 95 c0             	setne  al
  6cec63:	84 c0                	test   al,al
  6cec65:	0f 85 54 ff ff ff    	jne    6cebbf <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x48b5>
  6cec6b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cec6f:	8b 80 78 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f78]
  6cec75:	8d 50 01             	lea    edx,[rax+0x1]
  6cec78:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cec7c:	89 90 78 1f 00 00    	mov    DWORD PTR [rax+0x1f78],edx
  6cec82:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cec86:	8b 98 78 1f 00 00    	mov    ebx,DWORD PTR [rax+0x1f78]
  6cec8c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cec90:	48 83 c0 68          	add    rax,0x68
  6cec94:	48 89 c7             	mov    rdi,rax
  6cec97:	e8 90 d8 e5 ff       	call   52c52c <_ZN15KPlayerEventManD1Ev@@Base+0x1c4d6>
  6cec9c:	01 c0                	add    eax,eax
  6cec9e:	39 c3                	cmp    ebx,eax
  6ceca0:	0f 9f c0             	setg   al
  6ceca3:	84 c0                	test   al,al
  6ceca5:	74 0e                	je     6cecb5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x49ab>
  6ceca7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cecab:	c7 80 78 1f 00 00 00 	mov    DWORD PTR [rax+0x1f78],0x0
  6cecb2:	00 00 00 
  6cecb5:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cecb9:	48 05 98 00 00 00    	add    rax,0x98
  6cecbf:	48 89 c7             	mov    rdi,rax
  6cecc2:	e8 e1 36 e2 ff       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6cecc7:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6ceccb:	e9 b9 00 00 00       	jmp    6ced89 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4a7f>
  6cecd0:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6cecd4:	48 89 c7             	mov    rdi,rax
  6cecd7:	e8 30 36 e2 ff       	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cecdc:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  6cece0:	48 8b 05 19 f3 7b 01 	mov    rax,QWORD PTR [rip+0x17bf319]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6cece7:	48 89 c7             	mov    rdi,rax
  6cecea:	e8 e3 8b f0 ff       	call   5d78d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6004>
  6cecef:	48 89 c1             	mov    rcx,rax
  6cecf2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6cecf6:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6cecf9:	48 63 d0             	movsxd rdx,eax
  6cecfc:	48 89 d0             	mov    rax,rdx
  6cecff:	48 c1 e0 03          	shl    rax,0x3
  6ced03:	48 01 d0             	add    rax,rdx
  6ced06:	48 c1 e0 05          	shl    rax,0x5
  6ced0a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6ced0e:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6ced11:	89 c6                	mov    esi,eax
  6ced13:	48 8b 05 e6 a8 7b 01 	mov    rax,QWORD PTR [rip+0x17ba8e6]        # 1e89600 <g_MissleManager@@Base-0x841d00>
  6ced1a:	48 89 c7             	mov    rdi,rax
  6ced1d:	e8 fe cc fc ff       	call   69ba20 <_ZN10KMissleSetD1Ev@@Base+0x672e>
  6ced22:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6ced25:	83 f8 01             	cmp    eax,0x1
  6ced28:	0f 94 c0             	sete   al
  6ced2b:	84 c0                	test   al,al
  6ced2d:	74 1c                	je     6ced4b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4a41>
  6ced2f:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6ced33:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6ced36:	89 c6                	mov    esi,eax
  6ced38:	48 8b 05 a9 dc 7b 01 	mov    rax,QWORD PTR [rip+0x17bdca9]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6ced3f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6ced46:	e8 f3 c0 f7 ff       	call   64ae3e <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x31e>
  6ced4b:	48 8b 05 ae f2 7b 01 	mov    rax,QWORD PTR [rip+0x17bf2ae]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6ced52:	48 89 c7             	mov    rdi,rax
  6ced55:	e8 78 8b f0 ff       	call   5d78d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6004>
  6ced5a:	48 89 c1             	mov    rcx,rax
  6ced5d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6ced61:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6ced64:	48 63 d0             	movsxd rdx,eax
  6ced67:	48 89 d0             	mov    rax,rdx
  6ced6a:	48 c1 e0 03          	shl    rax,0x3
  6ced6e:	48 01 d0             	add    rax,rdx
  6ced71:	48 c1 e0 05          	shl    rax,0x5
  6ced75:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6ced79:	48 89 c7             	mov    rdi,rax
  6ced7c:	e8 2d 49 75 00       	call   e236ae <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x17e2a>
  6ced81:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6ced85:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6ced89:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  6ced8e:	0f 95 c0             	setne  al
  6ced91:	84 c0                	test   al,al
  6ced93:	0f 85 37 ff ff ff    	jne    6cecd0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x49c6>
  6ced99:	bf 00 00 00 00       	mov    edi,0x0
  6ced9e:	e8 35 cc d7 ff       	call   44b9d8 <time@plt>
  6ceda3:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  6ceda7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cedab:	48 05 c8 00 00 00    	add    rax,0xc8
  6cedb1:	48 89 c7             	mov    rdi,rax
  6cedb4:	e8 ef 35 e2 ff       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6cedb9:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6cedbd:	eb 46                	jmp    6cee05 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4afb>
  6cedbf:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6cedc3:	48 89 c7             	mov    rdi,rax
  6cedc6:	e8 41 35 e2 ff       	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cedcb:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  6cedcf:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6cedd3:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  6cedd6:	48 8b 05 eb f6 7b 01 	mov    rax,QWORD PTR [rip+0x17bf6eb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ceddd:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6cede4:	89 d6                	mov    esi,edx
  6cede6:	48 89 c7             	mov    rdi,rax
  6cede9:	e8 4e 61 e0 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6cedee:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  6cedf2:	48 89 d6             	mov    rsi,rdx
  6cedf5:	48 89 c7             	mov    rdi,rax
  6cedf8:	e8 c5 d2 e0 ff       	call   4dc0c2 <_ZN12KNpcTemplateD1Ev@@Base+0x3918>
  6cedfd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6cee01:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6cee05:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  6cee0a:	0f 95 c0             	setne  al
  6cee0d:	84 c0                	test   al,al
  6cee0f:	75 ae                	jne    6cedbf <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4ab5>
  6cee11:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cee15:	48 05 f8 00 00 00    	add    rax,0xf8
  6cee1b:	48 89 c7             	mov    rdi,rax
  6cee1e:	e8 85 35 e2 ff       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6cee23:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6cee27:	eb 3f                	jmp    6cee68 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4b5e>
  6cee29:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6cee2d:	48 89 c7             	mov    rdi,rax
  6cee30:	e8 d7 34 e2 ff       	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cee35:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  6cee39:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6cee3d:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  6cee40:	48 8b 05 81 f6 7b 01 	mov    rax,QWORD PTR [rip+0x17bf681]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6cee47:	48 8b 80 a8 07 13 00 	mov    rax,QWORD PTR [rax+0x1307a8]
  6cee4e:	89 d6                	mov    esi,edx
  6cee50:	48 89 c7             	mov    rdi,rax
  6cee53:	e8 88 65 e0 ff       	call   4d53e0 <_ZN9KBlueBossD1Ev@@Base+0x8fa>
  6cee58:	48 89 c7             	mov    rdi,rax
  6cee5b:	e8 9c 0b 72 00       	call   def9fc <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x5e06>
  6cee60:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6cee64:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6cee68:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  6cee6d:	0f 95 c0             	setne  al
  6cee70:	84 c0                	test   al,al
  6cee72:	75 b5                	jne    6cee29 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4b1f>
  6cee74:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cee78:	8b 80 80 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f80]
  6cee7e:	85 c0                	test   eax,eax
  6cee80:	0f 8e 6e 01 00 00    	jle    6ceff4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cea>
  6cee86:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cee8a:	8b 80 80 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f80]
  6cee90:	83 f8 12             	cmp    eax,0x12
  6cee93:	0f 8f 5b 01 00 00    	jg     6ceff4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cea>
  6cee99:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6cee9d:	8b 80 80 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f80]
  6ceea3:	8d 50 ff             	lea    edx,[rax-0x1]
  6ceea6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ceeaa:	89 90 80 1f 00 00    	mov    DWORD PTR [rax+0x1f80],edx
  6ceeb0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ceeb4:	8b 80 80 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f80]
  6ceeba:	85 c0                	test   eax,eax
  6ceebc:	0f 85 32 01 00 00    	jne    6ceff4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cea>
  6ceec2:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  6ceec9:	00 
  6ceeca:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6ceece:	48 05 98 00 00 00    	add    rax,0x98
  6ceed4:	48 89 c7             	mov    rdi,rax
  6ceed7:	e8 cc 34 e2 ff       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6ceedc:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6ceee0:	e9 ff 00 00 00       	jmp    6cefe4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cda>
  6ceee5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6ceee9:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6ceeec:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6ceeef:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  6ceef3:	7e 71                	jle    6cef66 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4c5c>
  6ceef5:	48 8b 05 54 c3 7b 01 	mov    rax,QWORD PTR [rip+0x17bc354]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6ceefc:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  6ceeff:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6cef02:	7e 62                	jle    6cef66 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4c5c>
  6cef04:	48 8b 05 f5 f0 7b 01 	mov    rax,QWORD PTR [rip+0x17bf0f5]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6cef0b:	48 89 c7             	mov    rdi,rax
  6cef0e:	e8 bf 89 f0 ff       	call   5d78d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6004>
  6cef13:	48 89 c1             	mov    rcx,rax
  6cef16:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6cef19:	48 63 d0             	movsxd rdx,eax
  6cef1c:	48 89 d0             	mov    rax,rdx
  6cef1f:	48 c1 e0 03          	shl    rax,0x3
  6cef23:	48 01 d0             	add    rax,rdx
  6cef26:	48 c1 e0 05          	shl    rax,0x5
  6cef2a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6cef2e:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6cef31:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6cef34:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  6cef38:	7e 2c                	jle    6cef66 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4c5c>
  6cef3a:	81 7d ec ff ff 00 00 	cmp    DWORD PTR [rbp-0x14],0xffff
  6cef41:	7f 23                	jg     6cef66 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4c5c>
  6cef43:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6cef46:	89 c6                	mov    esi,eax
  6cef48:	48 8b 05 b1 a6 7b 01 	mov    rax,QWORD PTR [rip+0x17ba6b1]        # 1e89600 <g_MissleManager@@Base-0x841d00>
  6cef4f:	48                   	rex.W
