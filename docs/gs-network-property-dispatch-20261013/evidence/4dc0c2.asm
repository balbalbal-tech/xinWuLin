
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc0c2 <_ZN12KNpcTemplateD1Ev@@Base+0x3918>:
  4dc0c2:	55                   	push   rbp
  4dc0c3:	48 89 e5             	mov    rbp,rsp
  4dc0c6:	53                   	push   rbx
  4dc0c7:	48 83 ec 78          	sub    rsp,0x78
  4dc0cb:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  4dc0cf:	48 89 75 80          	mov    QWORD PTR [rbp-0x80],rsi
  4dc0d3:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4dc0d7:	48 8d 88 30 49 ff ff 	lea    rcx,[rax-0xb6d0]
  4dc0de:	48 ba 57 29 51 ce a0 	movabs rdx,0x1845c8a0ce512957
  4dc0e5:	c8 45 18 
  4dc0e8:	48 89 c8             	mov    rax,rcx
  4dc0eb:	48 f7 ea             	imul   rdx
  4dc0ee:	48 c1 fa 0d          	sar    rdx,0xd
  4dc0f2:	48 89 c8             	mov    rax,rcx
  4dc0f5:	48 c1 f8 3f          	sar    rax,0x3f
  4dc0f9:	48 89 d3             	mov    rbx,rdx
  4dc0fc:	48 29 c3             	sub    rbx,rax
  4dc0ff:	48 89 d8             	mov    rax,rbx
  4dc102:	48 69 c0 80 51 01 00 	imul   rax,rax,0x15180
  4dc109:	48 89 ca             	mov    rdx,rcx
  4dc10c:	48 29 c2             	sub    rdx,rax
  4dc10f:	48 89 d0             	mov    rax,rdx
  4dc112:	48 85 c0             	test   rax,rax
  4dc115:	75 70                	jne    4dc187 <_ZN12KNpcTemplateD1Ev@@Base+0x39dd>
  4dc117:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc11b:	0f b6 80 bc 00 00 00 	movzx  eax,BYTE PTR [rax+0xbc]
  4dc122:	84 c0                	test   al,al
  4dc124:	74 6c                	je     4dc192 <_ZN12KNpcTemplateD1Ev@@Base+0x39e8>
  4dc126:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc12a:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4dc130:	85 c0                	test   eax,eax
  4dc132:	78 5e                	js     4dc192 <_ZN12KNpcTemplateD1Ev@@Base+0x39e8>
  4dc134:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc138:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4dc13e:	b9 00 00 00 00       	mov    ecx,0x0
  4dc143:	ba 22 00 00 00       	mov    edx,0x22
  4dc148:	89 c6                	mov    esi,eax
  4dc14a:	48 8b 05 97 08 9b 01 	mov    rax,QWORD PTR [rip+0x19b0897]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dc151:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4dc158:	e8 1d 36 17 00       	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  4dc15d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc161:	c6 80 bc 00 00 00 00 	mov    BYTE PTR [rax+0xbc],0x0
  4dc168:	48 8b 05 59 23 9b 01 	mov    rax,QWORD PTR [rip+0x19b2359]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc16f:	8b 80 e0 2c 17 00    	mov    eax,DWORD PTR [rax+0x172ce0]
  4dc175:	8d 50 01             	lea    edx,[rax+0x1]
  4dc178:	48 8b 05 49 23 9b 01 	mov    rax,QWORD PTR [rip+0x19b2349]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc17f:	89 90 e0 2c 17 00    	mov    DWORD PTR [rax+0x172ce0],edx
  4dc185:	eb 0b                	jmp    4dc192 <_ZN12KNpcTemplateD1Ev@@Base+0x39e8>
  4dc187:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc18b:	c6 80 bc 00 00 00 01 	mov    BYTE PTR [rax+0xbc],0x1
  4dc192:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc196:	be 00 80 00 00       	mov    esi,0x8000
  4dc19b:	48 89 c7             	mov    rdi,rax
  4dc19e:	e8 15 88 ff ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4dc1a3:	85 c0                	test   eax,eax
  4dc1a5:	0f 94 c0             	sete   al
  4dc1a8:	84 c0                	test   al,al
  4dc1aa:	0f 84 a7 00 00 00    	je     4dc257 <_ZN12KNpcTemplateD1Ev@@Base+0x3aad>
  4dc1b0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc1b4:	48 05 f8 68 00 00    	add    rax,0x68f8
  4dc1ba:	be 39 03 00 00       	mov    esi,0x339
  4dc1bf:	48 89 c7             	mov    rdi,rax
  4dc1c2:	e8 1b a0 30 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  4dc1c7:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  4dc1ca:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  4dc1ce:	74 5a                	je     4dc22a <_ZN12KNpcTemplateD1Ev@@Base+0x3a80>
  4dc1d0:	48 8b 05 f1 22 9b 01 	mov    rax,QWORD PTR [rip+0x19b22f1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc1d7:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dc1da:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  4dc1df:	89 c8                	mov    eax,ecx
  4dc1e1:	f7 ea                	imul   edx
  4dc1e3:	c1 fa 02             	sar    edx,0x2
  4dc1e6:	89 c8                	mov    eax,ecx
  4dc1e8:	c1 f8 1f             	sar    eax,0x1f
  4dc1eb:	29 c2                	sub    edx,eax
  4dc1ed:	89 d0                	mov    eax,edx
  4dc1ef:	c1 e0 03             	shl    eax,0x3
  4dc1f2:	01 d0                	add    eax,edx
  4dc1f4:	01 c0                	add    eax,eax
  4dc1f6:	89 ca                	mov    edx,ecx
  4dc1f8:	29 c2                	sub    edx,eax
  4dc1fa:	85 d2                	test   edx,edx
  4dc1fc:	75 2c                	jne    4dc22a <_ZN12KNpcTemplateD1Ev@@Base+0x3a80>
  4dc1fe:	83 6d b8 01          	sub    DWORD PTR [rbp-0x48],0x1
  4dc202:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc206:	48 8d 98 f8 68 00 00 	lea    rbx,[rax+0x68f8]
  4dc20d:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4dc210:	41 b8 00 00 00 00    	mov    r8d,0x0
  4dc216:	b9 01 00 00 00       	mov    ecx,0x1
  4dc21b:	89 c2                	mov    edx,eax
  4dc21d:	be 39 03 00 00       	mov    esi,0x339
  4dc222:	48 89 df             	mov    rdi,rbx
  4dc225:	e8 e8 9f 30 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  4dc22a:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  4dc22e:	75 27                	jne    4dc257 <_ZN12KNpcTemplateD1Ev@@Base+0x3aad>
  4dc230:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc234:	48 05 f8 68 00 00    	add    rax,0x68f8
  4dc23a:	41 b8 00 00 00 00    	mov    r8d,0x0
  4dc240:	b9 01 00 00 00       	mov    ecx,0x1
  4dc245:	ba 00 00 00 00       	mov    edx,0x0
  4dc24a:	be 3a 03 00 00       	mov    esi,0x33a
  4dc24f:	48 89 c7             	mov    rdi,rax
  4dc252:	e8 bb 9f 30 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  4dc257:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc25b:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  4dc261:	48 8b 05 60 22 9b 01 	mov    rax,QWORD PTR [rip+0x19b2260]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc268:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4dc26f:	89 d6                	mov    esi,edx
  4dc271:	48 89 c7             	mov    rdi,rax
  4dc274:	e8 b5 f1 fd ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  4dc279:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  4dc27d:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  4dc282:	0f 84 0b 0c 00 00    	je     4dce93 <_ZN12KNpcTemplateD1Ev@@Base+0x46e9>
  4dc288:	48 8b 05 39 22 9b 01 	mov    rax,QWORD PTR [rip+0x19b2239]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc28f:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dc292:	ba 49 d6 b9 f2       	mov    edx,0xf2b9d649
  4dc297:	89 c8                	mov    eax,ecx
  4dc299:	f7 ea                	imul   edx
  4dc29b:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  4dc29e:	89 c2                	mov    edx,eax
  4dc2a0:	c1 fa 0a             	sar    edx,0xa
  4dc2a3:	89 c8                	mov    eax,ecx
  4dc2a5:	c1 f8 1f             	sar    eax,0x1f
  4dc2a8:	89 d3                	mov    ebx,edx
  4dc2aa:	29 c3                	sub    ebx,eax
  4dc2ac:	89 d8                	mov    eax,ebx
  4dc2ae:	69 c0 38 04 00 00    	imul   eax,eax,0x438
  4dc2b4:	89 ca                	mov    edx,ecx
  4dc2b6:	29 c2                	sub    edx,eax
  4dc2b8:	89 d0                	mov    eax,edx
  4dc2ba:	85 c0                	test   eax,eax
  4dc2bc:	75 32                	jne    4dc2f0 <_ZN12KNpcTemplateD1Ev@@Base+0x3b46>
  4dc2be:	48 8b 05 03 22 9b 01 	mov    rax,QWORD PTR [rip+0x19b2203]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc2c5:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  4dc2c8:	89 c2                	mov    edx,eax
  4dc2ca:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc2ce:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4dc2d4:	89 d1                	mov    ecx,edx
  4dc2d6:	ba 46 00 00 00       	mov    edx,0x46
  4dc2db:	89 c6                	mov    esi,eax
  4dc2dd:	48 8b 05 04 07 9b 01 	mov    rax,QWORD PTR [rip+0x19b0704]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dc2e4:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4dc2eb:	e8 8a 34 17 00       	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  4dc2f0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc2f4:	48 89 c7             	mov    rdi,rax
  4dc2f7:	e8 c4 af 00 00       	call   4e72c0 <_ZN12KNpcTemplateD1Ev@@Base+0xeb16>
  4dc2fc:	e8 c6 e0 fd ff       	call   4ba3c7 <Decrypt@@Base+0xcbf8>
  4dc301:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4dc305:	48 89 d6             	mov    rsi,rdx
  4dc308:	48 89 c7             	mov    rdi,rax
  4dc30b:	e8 5a a7 50 00       	call   9e6a6a <_ZN9KChatCtrlD1Ev@@Base+0x28e>
  4dc310:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc314:	0f b6 80 44 01 00 00 	movzx  eax,BYTE PTR [rax+0x144]
  4dc31b:	84 c0                	test   al,al
  4dc31d:	74 34                	je     4dc353 <_ZN12KNpcTemplateD1Ev@@Base+0x3ba9>
  4dc31f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc323:	8b 80 b0 00 00 00    	mov    eax,DWORD PTR [rax+0xb0]
  4dc329:	85 c0                	test   eax,eax
  4dc32b:	74 13                	je     4dc340 <_ZN12KNpcTemplateD1Ev@@Base+0x3b96>
  4dc32d:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4dc331:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc335:	48 89 d6             	mov    rsi,rdx
  4dc338:	48 89 c7             	mov    rdi,rax
  4dc33b:	e8 d8 aa 00 00       	call   4e6e18 <_ZN12KNpcTemplateD1Ev@@Base+0xe66e>
  4dc340:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4dc344:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc348:	48 89 d6             	mov    rsi,rdx
  4dc34b:	48 89 c7             	mov    rdi,rax
  4dc34e:	e8 55 ab 00 00       	call   4e6ea8 <_ZN12KNpcTemplateD1Ev@@Base+0xe6fe>
  4dc353:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc357:	8b 80 0c 72 08 00    	mov    eax,DWORD PTR [rax+0x8720c]
  4dc35d:	83 e0 10             	and    eax,0x10
  4dc360:	85 c0                	test   eax,eax
  4dc362:	0f 85 2e 0b 00 00    	jne    4dce96 <_ZN12KNpcTemplateD1Ev@@Base+0x46ec>
  4dc368:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc36c:	8b 80 30 68 00 00    	mov    eax,DWORD PTR [rax+0x6830]
  4dc372:	83 f8 01             	cmp    eax,0x1
  4dc375:	75 1d                	jne    4dc394 <_ZN12KNpcTemplateD1Ev@@Base+0x3bea>
  4dc377:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc37b:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  4dc382:	66 83 f8 36          	cmp    ax,0x36
  4dc386:	7e 0c                	jle    4dc394 <_ZN12KNpcTemplateD1Ev@@Base+0x3bea>
  4dc388:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc38c:	48 89 c7             	mov    rdi,rax
  4dc38f:	e8 ee a8 00 00       	call   4e6c82 <_ZN12KNpcTemplateD1Ev@@Base+0xe4d8>
  4dc394:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc398:	48 89 c7             	mov    rdi,rax
  4dc39b:	e8 0e 5f 00 00       	call   4e22ae <_ZN12KNpcTemplateD1Ev@@Base+0x9b04>
  4dc3a0:	48 8b 05 21 21 9b 01 	mov    rax,QWORD PTR [rip+0x19b2121]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc3a7:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dc3aa:	ba 07 45 2e c2       	mov    edx,0xc22e4507
  4dc3af:	89 c8                	mov    eax,ecx
  4dc3b1:	f7 ea                	imul   edx
  4dc3b3:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  4dc3b6:	89 c2                	mov    edx,eax
  4dc3b8:	c1 fa 0d             	sar    edx,0xd
  4dc3bb:	89 c8                	mov    eax,ecx
  4dc3bd:	c1 f8 1f             	sar    eax,0x1f
  4dc3c0:	89 d3                	mov    ebx,edx
  4dc3c2:	29 c3                	sub    ebx,eax
  4dc3c4:	89 d8                	mov    eax,ebx
  4dc3c6:	69 c0 30 2a 00 00    	imul   eax,eax,0x2a30
  4dc3cc:	89 ca                	mov    edx,ecx
  4dc3ce:	29 c2                	sub    edx,eax
  4dc3d0:	89 d0                	mov    eax,edx
  4dc3d2:	85 c0                	test   eax,eax
  4dc3d4:	0f 85 91 00 00 00    	jne    4dc46b <_ZN12KNpcTemplateD1Ev@@Base+0x3cc1>
  4dc3da:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc3de:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  4dc3e5:	98                   	cwde
  4dc3e6:	89 c6                	mov    esi,eax
  4dc3e8:	48 8b 05 d9 20 9b 01 	mov    rax,QWORD PTR [rip+0x19b20d9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc3ef:	48 8d 78 28          	lea    rdi,[rax+0x28]
  4dc3f3:	e8 fe 19 ff ff       	call   4cddf6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xed7c>
  4dc3f8:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4dc3fb:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc3ff:	48 89 c7             	mov    rdi,rax
  4dc402:	e8 5d 84 00 00       	call   4e4864 <_ZN12KNpcTemplateD1Ev@@Base+0xc0ba>
  4dc407:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4dc40b:	8b 92 98 2a 09 00    	mov    edx,DWORD PTR [rdx+0x92a98]
  4dc411:	83 c2 01             	add    edx,0x1
  4dc414:	6b d2 64             	imul   edx,edx,0x64
  4dc417:	89 c1                	mov    ecx,eax
  4dc419:	0f af ca             	imul   ecx,edx
  4dc41c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  4dc421:	89 c8                	mov    eax,ecx
  4dc423:	f7 ea                	imul   edx
  4dc425:	c1 fa 05             	sar    edx,0x5
  4dc428:	89 c8                	mov    eax,ecx
  4dc42a:	c1 f8 1f             	sar    eax,0x1f
  4dc42d:	89 d1                	mov    ecx,edx
  4dc42f:	29 c1                	sub    ecx,eax
  4dc431:	89 c8                	mov    eax,ecx
  4dc433:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  4dc436:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc43a:	8b 80 90 2a 09 00    	mov    eax,DWORD PTR [rax+0x92a90]
  4dc440:	89 c2                	mov    edx,eax
  4dc442:	03 55 c0             	add    edx,DWORD PTR [rbp-0x40]
  4dc445:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc449:	89 90 90 2a 09 00    	mov    DWORD PTR [rax+0x92a90],edx
  4dc44f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc453:	8b 80 90 2a 09 00    	mov    eax,DWORD PTR [rax+0x92a90]
  4dc459:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  4dc45c:	7e 0d                	jle    4dc46b <_ZN12KNpcTemplateD1Ev@@Base+0x3cc1>
  4dc45e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc462:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  4dc465:	89 90 90 2a 09 00    	mov    DWORD PTR [rax+0x92a90],edx
  4dc46b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc46f:	be 00 80 00 00       	mov    esi,0x8000
  4dc474:	48 89 c7             	mov    rdi,rax
  4dc477:	e8 3c 85 ff ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4dc47c:	85 c0                	test   eax,eax
  4dc47e:	0f 94 c0             	sete   al
  4dc481:	84 c0                	test   al,al
  4dc483:	0f 84 f9 00 00 00    	je     4dc582 <_ZN12KNpcTemplateD1Ev@@Base+0x3dd8>
  4dc489:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc48d:	48 05 f8 68 00 00    	add    rax,0x68f8
  4dc493:	be 26 0a 00 00       	mov    esi,0xa26
  4dc498:	48 89 c7             	mov    rdi,rax
  4dc49b:	e8 42 9d 30 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  4dc4a0:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  4dc4a3:	48 8d 45 80          	lea    rax,[rbp-0x80]
  4dc4a7:	48 89 c7             	mov    rdi,rax
  4dc4aa:	e8 b9 f3 f6 ff       	call   44b868 <localtime@plt>
  4dc4af:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  4dc4b3:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  4dc4ba:	00 
  4dc4bb:	c6 45 98 00          	mov    BYTE PTR [rbp-0x68],0x0
  4dc4bf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4dc4c3:	8b 48 0c             	mov    ecx,DWORD PTR [rax+0xc]
  4dc4c6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4dc4ca:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  4dc4cd:	8d 58 01             	lea    ebx,[rax+0x1]
  4dc4d0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4dc4d4:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4dc4d7:	8d 90 6c 07 00 00    	lea    edx,[rax+0x76c]
  4dc4dd:	48 8d 45 90          	lea    rax,[rbp-0x70]
  4dc4e1:	41 89 c9             	mov    r9d,ecx
  4dc4e4:	41 89 d8             	mov    r8d,ebx
  4dc4e7:	89 d1                	mov    ecx,edx
  4dc4e9:	48 8d 15 2d 70 e8 00 	lea    rdx,[rip+0xe8702d]        # 136351d <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x1d>
  4dc4f0:	be 09 00 00 00       	mov    esi,0x9
  4dc4f5:	48 89 c7             	mov    rdi,rax
  4dc4f8:	b8 00 00 00 00       	mov    eax,0x0
  4dc4fd:	e8 86 f0 f6 ff       	call   44b588 <snprintf@plt>
  4dc502:	48 8d 45 90          	lea    rax,[rbp-0x70]
  4dc506:	48 89 c7             	mov    rdi,rax
  4dc509:	e8 8a ed f6 ff       	call   44b298 <atoi@plt>
  4dc50e:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  4dc511:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4dc514:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4dc517:	7e 69                	jle    4dc582 <_ZN12KNpcTemplateD1Ev@@Base+0x3dd8>
  4dc519:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc51d:	48 8d 98 f8 68 00 00 	lea    rbx,[rax+0x68f8]
  4dc524:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4dc527:	41 b8 00 00 00 00    	mov    r8d,0x0
  4dc52d:	b9 01 00 00 00       	mov    ecx,0x1
  4dc532:	89 c2                	mov    edx,eax
  4dc534:	be 26 0a 00 00       	mov    esi,0xa26
  4dc539:	48 89 df             	mov    rdi,rbx
  4dc53c:	e8 d1 9c 30 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  4dc541:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc545:	48 05 f8 68 00 00    	add    rax,0x68f8
  4dc54b:	41 b8 00 00 00 00    	mov    r8d,0x0
  4dc551:	b9 01 00 00 00       	mov    ecx,0x1
  4dc556:	ba 00 00 00 00       	mov    edx,0x0
  4dc55b:	be 25 0a 00 00       	mov    esi,0xa25
  4dc560:	48 89 c7             	mov    rdi,rax
  4dc563:	e8 aa 9c 30 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  4dc568:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc56c:	48 89 c6             	mov    rsi,rax
  4dc56f:	48 8b 05 72 04 9b 01 	mov    rax,QWORD PTR [rip+0x19b0472]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dc576:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4dc57d:	e8 ec cc 16 00       	call   64926e <_ZN11KResListSvrD1Ev@@Base+0x1f0be>
  4dc582:	48 8b 05 3f 1f 9b 01 	mov    rax,QWORD PTR [rip+0x19b1f3f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc589:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dc58c:	ba b7 60 0b b6       	mov    edx,0xb60b60b7
  4dc591:	89 c8                	mov    eax,ecx
  4dc593:	f7 ea                	imul   edx
  4dc595:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  4dc598:	89 c2                	mov    edx,eax
  4dc59a:	c1 fa 06             	sar    edx,0x6
  4dc59d:	89 c8                	mov    eax,ecx
  4dc59f:	c1 f8 1f             	sar    eax,0x1f
  4dc5a2:	89 d3                	mov    ebx,edx
  4dc5a4:	29 c3                	sub    ebx,eax
  4dc5a6:	89 d8                	mov    eax,ebx
  4dc5a8:	6b c0 5a             	imul   eax,eax,0x5a
  4dc5ab:	89 ca                	mov    edx,ecx
  4dc5ad:	29 c2                	sub    edx,eax
  4dc5af:	89 d0                	mov    eax,edx
  4dc5b1:	85 c0                	test   eax,eax
  4dc5b3:	0f 85 87 00 00 00    	jne    4dc640 <_ZN12KNpcTemplateD1Ev@@Base+0x3e96>
  4dc5b9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc5bd:	be 00 80 00 00       	mov    esi,0x8000
  4dc5c2:	48 89 c7             	mov    rdi,rax
  4dc5c5:	e8 ee 83 ff ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4dc5ca:	85 c0                	test   eax,eax
  4dc5cc:	0f 94 c0             	sete   al
  4dc5cf:	84 c0                	test   al,al
  4dc5d1:	74 6d                	je     4dc640 <_ZN12KNpcTemplateD1Ev@@Base+0x3e96>
  4dc5d3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc5d7:	48 05 f8 68 00 00    	add    rax,0x68f8
  4dc5dd:	be 25 0a 00 00       	mov    esi,0xa25
  4dc5e2:	48 89 c7             	mov    rdi,rax
  4dc5e5:	e8 f8 9b 30 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  4dc5ea:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  4dc5ed:	83 45 d8 05          	add    DWORD PTR [rbp-0x28],0x5
  4dc5f1:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc5f5:	48 8d 98 f8 68 00 00 	lea    rbx,[rax+0x68f8]
  4dc5fc:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  4dc5ff:	41 b8 00 00 00 00    	mov    r8d,0x0
  4dc605:	b9 01 00 00 00       	mov    ecx,0x1
  4dc60a:	89 c2                	mov    edx,eax
  4dc60c:	be 25 0a 00 00       	mov    esi,0xa25
  4dc611:	48 89 df             	mov    rdi,rbx
  4dc614:	e8 f9 9b 30 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  4dc619:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  4dc61c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc620:	89 90 3c 68 00 00    	mov    DWORD PTR [rax+0x683c],edx
  4dc626:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc62a:	48 89 c6             	mov    rsi,rax
  4dc62d:	48 8b 05 b4 03 9b 01 	mov    rax,QWORD PTR [rip+0x19b03b4]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dc634:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4dc63b:	e8 2e cc 16 00       	call   64926e <_ZN11KResListSvrD1Ev@@Base+0x1f0be>
  4dc640:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc644:	be 00 00 04 00       	mov    esi,0x40000
  4dc649:	48 89 c7             	mov    rdi,rax
  4dc64c:	e8 67 83 ff ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4dc651:	85 c0                	test   eax,eax
  4dc653:	0f 95 c0             	setne  al
  4dc656:	84 c0                	test   al,al
  4dc658:	0f 84 a3 00 00 00    	je     4dc701 <_ZN12KNpcTemplateD1Ev@@Base+0x3f57>
  4dc65e:	48 8b 05 63 1e 9b 01 	mov    rax,QWORD PTR [rip+0x19b1e63]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc665:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  4dc668:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc66c:	8b 80 08 72 08 00    	mov    eax,DWORD PTR [rax+0x87208]
  4dc672:	39 c2                	cmp    edx,eax
  4dc674:	7e 1c                	jle    4dc692 <_ZN12KNpcTemplateD1Ev@@Base+0x3ee8>
  4dc676:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc67a:	be 00 00 08 00       	mov    esi,0x80000
  4dc67f:	48 89 c7             	mov    rdi,rax
  4dc682:	e8 31 83 ff ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4dc687:	85 c0                	test   eax,eax
  4dc689:	75 07                	jne    4dc692 <_ZN12KNpcTemplateD1Ev@@Base+0x3ee8>
  4dc68b:	b8 01 00 00 00       	mov    eax,0x1
  4dc690:	eb 05                	jmp    4dc697 <_ZN12KNpcTemplateD1Ev@@Base+0x3eed>
  4dc692:	b8 00 00 00 00       	mov    eax,0x0
  4dc697:	84 c0                	test   al,al
  4dc699:	0f 84 01 01 00 00    	je     4dc7a0 <_ZN12KNpcTemplateD1Ev@@Base+0x3ff6>
  4dc69f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc6a3:	ba 01 00 00 00       	mov    edx,0x1
  4dc6a8:	be 00 00 08 00       	mov    esi,0x80000
  4dc6ad:	48 89 c7             	mov    rdi,rax
  4dc6b0:	e8 f3 07 00 00       	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  4dc6b5:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc6b9:	48 89 c7             	mov    rdi,rax
  4dc6bc:	e8 63 a9 00 00       	call   4e7024 <_ZN12KNpcTemplateD1Ev@@Base+0xe87a>
  4dc6c1:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc6c5:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4dc6cb:	85 c0                	test   eax,eax
  4dc6cd:	0f 88 c6 07 00 00    	js     4dce99 <_ZN12KNpcTemplateD1Ev@@Base+0x46ef>
  4dc6d3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc6d7:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4dc6dd:	b9 00 00 00 00       	mov    ecx,0x0
  4dc6e2:	ba 20 00 00 00       	mov    edx,0x20
  4dc6e7:	89 c6                	mov    esi,eax
  4dc6e9:	48 8b 05 f8 02 9b 01 	mov    rax,QWORD PTR [rip+0x19b02f8]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dc6f0:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4dc6f7:	e8 7e 30 17 00       	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  4dc6fc:	e9 9f 07 00 00       	jmp    4dcea0 <_ZN12KNpcTemplateD1Ev@@Base+0x46f6>
  4dc701:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc705:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4dc70b:	83 f8 ff             	cmp    eax,0xffffffff
  4dc70e:	75 7e                	jne    4dc78e <_ZN12KNpcTemplateD1Ev@@Base+0x3fe4>
  4dc710:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc714:	be 00 80 00 00       	mov    esi,0x8000
  4dc719:	48 89 c7             	mov    rdi,rax
  4dc71c:	e8 97 82 ff ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4dc721:	85 c0                	test   eax,eax
  4dc723:	0f 95 c0             	setne  al
  4dc726:	84 c0                	test   al,al
  4dc728:	0f 84 6e 07 00 00    	je     4dce9c <_ZN12KNpcTemplateD1Ev@@Base+0x46f2>
  4dc72e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc732:	48 05 20 71 04 00    	add    rax,0x47120
  4dc738:	48 89 c7             	mov    rdi,rax
  4dc73b:	e8 d0 24 04 00       	call   51ec10 <_ZN15KPlayerEventManD1Ev@@Base+0xebba>
  4dc740:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4dc744:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4dc748:	48 81 c2 08 10 09 00 	add    rdx,0x91008
  4dc74f:	48 89 c6             	mov    rsi,rax
  4dc752:	48 89 d7             	mov    rdi,rdx
  4dc755:	e8 62 fc 45 00       	call   93c3bc <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0xe0d1>
  4dc75a:	85 c0                	test   eax,eax
  4dc75c:	0f 94 c0             	sete   al
  4dc75f:	84 c0                	test   al,al
  4dc761:	0f 84 38 07 00 00    	je     4dce9f <_ZN12KNpcTemplateD1Ev@@Base+0x46f5>
  4dc767:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc76b:	ba 01 00 00 00       	mov    edx,0x1
  4dc770:	be 00 00 01 00       	mov    esi,0x10000
  4dc775:	48 89 c7             	mov    rdi,rax
  4dc778:	e8 2b 07 00 00       	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  4dc77d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc781:	48 89 c7             	mov    rdi,rax
  4dc784:	e8 9b a8 00 00       	call   4e7024 <_ZN12KNpcTemplateD1Ev@@Base+0xe87a>
  4dc789:	e9 12 07 00 00       	jmp    4dcea0 <_ZN12KNpcTemplateD1Ev@@Base+0x46f6>
  4dc78e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc792:	48 05 20 71 04 00    	add    rax,0x47120
  4dc798:	48 89 c7             	mov    rdi,rax
  4dc79b:	e8 70 24 04 00       	call   51ec10 <_ZN15KPlayerEventManD1Ev@@Base+0xebba>
  4dc7a0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7a4:	8b 80 1c 73 08 00    	mov    eax,DWORD PTR [rax+0x8731c]
  4dc7aa:	85 c0                	test   eax,eax
  4dc7ac:	7e 38                	jle    4dc7e6 <_ZN12KNpcTemplateD1Ev@@Base+0x403c>
  4dc7ae:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7b2:	8b 80 1c 73 08 00    	mov    eax,DWORD PTR [rax+0x8731c]
  4dc7b8:	8d 50 ff             	lea    edx,[rax-0x1]
  4dc7bb:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7bf:	89 90 1c 73 08 00    	mov    DWORD PTR [rax+0x8731c],edx
  4dc7c5:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7c9:	8b 80 1c 73 08 00    	mov    eax,DWORD PTR [rax+0x8731c]
  4dc7cf:	85 c0                	test   eax,eax
  4dc7d1:	75 13                	jne    4dc7e6 <_ZN12KNpcTemplateD1Ev@@Base+0x403c>
  4dc7d3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7d7:	c7 80 fc 02 00 00 ff 	mov    DWORD PTR [rax+0x2fc],0xffffffff
  4dc7de:	ff ff ff 
  4dc7e1:	e9 ba 06 00 00       	jmp    4dcea0 <_ZN12KNpcTemplateD1Ev@@Base+0x46f6>
  4dc7e6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7ea:	48 05 f0 5c 00 00    	add    rax,0x5cf0
  4dc7f0:	48 89 c7             	mov    rdi,rax
  4dc7f3:	e8 56 2f 05 00       	call   52f74e <_ZN15KPlayerEventManD1Ev@@Base+0x1f6f8>
  4dc7f8:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7fc:	48 05 b0 5e 00 00    	add    rax,0x5eb0
  4dc802:	48 89 c7             	mov    rdi,rax
  4dc805:	e8 34 c8 8d 00       	call   db903e <_ZN20KGlobalValuesGsCacheD1Ev@@Base+0x629e>
  4dc80a:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4dc811:	eb 16                	jmp    4dc829 <_ZN12KNpcTemplateD1Ev@@Base+0x407f>
  4dc813:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc817:	48 05 f8 68 00 00    	add    rax,0x68f8
  4dc81d:	48 89 c7             	mov    rdi,rax
  4dc820:	e8 59 9f 30 00       	call   7e677e <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x74f0>
  4dc825:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  4dc829:	83 7d dc 09          	cmp    DWORD PTR [rbp-0x24],0x9
  4dc82d:	0f 9e c0             	setle  al
  4dc830:	84 c0                	test   al,al
  4dc832:	75 df                	jne    4dc813 <_ZN12KNpcTemplateD1Ev@@Base+0x4069>
  4dc834:	e8 a3 67 01 00       	call   4f2fdc <_ZN19KPlayerRestrictions27_ProcessUseItemRestrictionsEi@@Base+0x1d0>
  4dc839:	89 c2                	mov    edx,eax
  4dc83b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc83f:	89 d6                	mov    esi,edx
  4dc841:	48 89 c7             	mov    rdi,rax
  4dc844:	e8 25 7c 00 00       	call   4e446e <_ZN12KNpcTemplateD1Ev@@Base+0xbcc4>
  4dc849:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc84d:	8b 80 c0 68 00 00    	mov    eax,DWORD PTR [rax+0x68c0]
  4dc853:	85 c0                	test   eax,eax
  4dc855:	74 0c                	je     4dc863 <_ZN12KNpcTemplateD1Ev@@Base+0x40b9>
  4dc857:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc85b:	48 89 c7             	mov    rdi,rax
  4dc85e:	e8 f3 5f 00 00       	call   4e2856 <_ZN12KNpcTemplateD1Ev@@Base+0xa0ac>
  4dc863:	48 8b 05 5e 1c 9b 01 	mov    rax,QWORD PTR [rip+0x19b1c5e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc86a:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dc86d:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  4dc872:	89 c8                	mov    eax,ecx
  4dc874:	f7 ea                	imul   edx
  4dc876:	c1 fa 02             	sar    edx,0x2
  4dc879:	89 c8                	mov    eax,ecx
  4dc87b:	c1 f8 1f             	sar    eax,0x1f
  4dc87e:	29 c2                	sub    edx,eax
  4dc880:	89 d0                	mov    eax,edx
  4dc882:	c1 e0 03             	shl    eax,0x3
  4dc885:	01 d0                	add    eax,edx
  4dc887:	01 c0                	add    eax,eax
  4dc889:	89 ca                	mov    edx,ecx
  4dc88b:	29 c2                	sub    edx,eax
  4dc88d:	85 d2                	test   edx,edx
  4dc88f:	0f 85 4b 01 00 00    	jne    4dc9e0 <_ZN12KNpcTemplateD1Ev@@Base+0x4236>
  4dc895:	48 8b 05 2c 1c 9b 01 	mov    rax,QWORD PTR [rip+0x19b1c2c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc89c:	8b 58 1c             	mov    ebx,DWORD PTR [rax+0x1c]
  4dc89f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc8a3:	48 89 c7             	mov    rdi,rax
  4dc8a6:	e8 a3 16 0f 00       	call   5cdf4e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c680>
  4dc8ab:	89 da                	mov    edx,ebx
  4dc8ad:	29 c2                	sub    edx,eax
  4dc8af:	48 8b 05 12 1c 9b 01 	mov    rax,QWORD PTR [rip+0x19b1c12]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc8b6:	8b 80 50 6f 12 00    	mov    eax,DWORD PTR [rax+0x126f50]
  4dc8bc:	39 c2                	cmp    edx,eax
  4dc8be:	0f 9f c0             	setg   al
  4dc8c1:	84 c0                	test   al,al
  4dc8c3:	74 18                	je     4dc8dd <_ZN12KNpcTemplateD1Ev@@Base+0x4133>
  4dc8c5:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc8c9:	ba 01 00 00 00       	mov    edx,0x1
  4dc8ce:	be 04 00 00 00       	mov    esi,0x4
  4dc8d3:	48 89 c7             	mov    rdi,rax
  4dc8d6:	e8 cd 05 00 00       	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  4dc8db:	eb 16                	jmp    4dc8f3 <_ZN12KNpcTemplateD1Ev@@Base+0x4149>
  4dc8dd:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc8e1:	ba 00 00 00 00       	mov    edx,0x0
  4dc8e6:	be 04 00 00 00       	mov    esi,0x4
  4dc8eb:	48 89 c7             	mov    rdi,rax
  4dc8ee:	e8 b5 05 00 00       	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  4dc8f3:	48 8b 05 ce 1b 9b 01 	mov    rax,QWORD PTR [rip+0x19b1bce]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc8fa:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dc8fd:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  4dc902:	89 c8                	mov    eax,ecx
  4dc904:	f7 ea                	imul   edx
  4dc906:	c1 fa 02             	sar    edx,0x2
  4dc909:	89 c8                	mov    eax,ecx
  4dc90b:	c1 f8 1f             	sar    eax,0x1f
  4dc90e:	29 c2                	sub    edx,eax
  4dc910:	89 d0                	mov    eax,edx
  4dc912:	c1 e0 03             	shl    eax,0x3
  4dc915:	01 d0                	add    eax,edx
  4dc917:	01 c0                	add    eax,eax
  4dc919:	89 ca                	mov    edx,ecx
  4dc91b:	29 c2                	sub    edx,eax
  4dc91d:	85 d2                	test   edx,edx
  4dc91f:	0f 85 bb 00 00 00    	jne    4dc9e0 <_ZN12KNpcTemplateD1Ev@@Base+0x4236>
  4dc925:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc929:	8b 80 f4 18 00 00    	mov    eax,DWORD PTR [rax+0x18f4]
  4dc92f:	85 c0                	test   eax,eax
  4dc931:	7e 19                	jle    4dc94c <_ZN12KNpcTemplateD1Ev@@Base+0x41a2>
  4dc933:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc937:	8b 80 f4 18 00 00    	mov    eax,DWORD PTR [rax+0x18f4]
  4dc93d:	8d 50 ff             	lea    edx,[rax-0x1]
  4dc940:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc944:	89 90 f4 18 00 00    	mov    DWORD PTR [rax+0x18f4],edx
  4dc94a:	eb 61                	jmp    4dc9ad <_ZN12KNpcTemplateD1Ev@@Base+0x4203>
  4dc94c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc950:	8b 80 f4 18 00 00    	mov    eax,DWORD PTR [rax+0x18f4]
  4dc956:	85 c0                	test   eax,eax
  4dc958:	75 53                	jne    4dc9ad <_ZN12KNpcTemplateD1Ev@@Base+0x4203>
  4dc95a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc95e:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  4dc961:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc965:	48 8d 88 80 03 00 00 	lea    rcx,[rax+0x380]
  4dc96c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc970:	48 05 ac 00 00 00    	add    rax,0xac
  4dc976:	41 89 d1             	mov    r9d,edx
  4dc979:	49 89 c8             	mov    r8,rcx
  4dc97c:	48 89 c1             	mov    rcx,rax
  4dc97f:	48 8d 15 a2 6b e8 00 	lea    rdx,[rip+0xe86ba2]        # 1363528 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x28>
  4dc986:	be 01 00 00 00       	mov    esi,0x1
  4dc98b:	48 8b 05 de f6 9a 01 	mov    rax,QWORD PTR [rip+0x19af6de]        # 1e8c070 <g_WhatLog@@Base-0x2c8210>
  4dc992:	48 89 c7             	mov    rdi,rax
  4dc995:	b8 00 00 00 00       	mov    eax,0x0
  4dc99a:	e8 b7 2d a8 00       	call   f5f756 <_ZN8KLogFileD1Ev@@Base+0x5b6>
  4dc99f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc9a3:	c7 80 f4 18 00 00 ff 	mov    DWORD PTR [rax+0x18f4],0xffffffff
  4dc9aa:	ff ff ff 
  4dc9ad:	48 8b 05 14 1b 9b 01 	mov    rax,QWORD PTR [rip+0x19b1b14]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc9b4:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  4dc9b7:	89 c2                	mov    edx,eax
  4dc9b9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc9bd:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  4dc9c1:	48 8d 99 c8 51 00 00 	lea    rbx,[rcx+0x51c8]
  4dc9c8:	41 b8 01 00 00 00    	mov    r8d,0x1
  4dc9ce:	89 d1                	mov    ecx,edx
  4dc9d0:	48 89 c2             	mov    rdx,rax
  4dc9d3:	be 01 00 00 00       	mov    esi,0x1
  4dc9d8:	48 89 df             	mov    rdi,rbx
  4dc9db:	e8 16 4b 32 00       	call   8014f6 <_ZN8KTrigger14CommandTriggerEP11KCoreObjectji@@Base+0x6124>
  4dc9e0:	48 8b 05 e1 1a 9b 01 	mov    rax,QWORD PTR [rip+0x19b1ae1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc9e7:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dc9ea:	ba b7 60 0b b6       	mov    edx,0xb60b60b7
  4dc9ef:	89 c8                	mov    eax,ecx
  4dc9f1:	f7 ea                	imul   edx
  4dc9f3:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  4dc9f6:	89 c2                	mov    edx,eax
  4dc9f8:	c1 fa 07             	sar    edx,0x7
  4dc9fb:	89 c8                	mov    eax,ecx
  4dc9fd:	c1 f8 1f             	sar    eax,0x1f
  4dca00:	89 d3                	mov    ebx,edx
  4dca02:	29 c3                	sub    ebx,eax
  4dca04:	89 d8                	mov    eax,ebx
  4dca06:	69 c0 b4 00 00 00    	imul   eax,eax,0xb4
  4dca0c:	89 ca                	mov    edx,ecx
  4dca0e:	29 c2                	sub    edx,eax
  4dca10:	89 d0                	mov    eax,edx
  4dca12:	85 c0                	test   eax,eax
  4dca14:	75 17                	jne    4dca2d <_ZN12KNpcTemplateD1Ev@@Base+0x4283>
  4dca16:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dca1a:	48 05 d8 5c 00 00    	add    rax,0x5cd8
  4dca20:	be 0a 00 00 00       	mov    esi,0xa
  4dca25:	48 89 c7             	mov    rdi,rax
  4dca28:	e8 33 72 58 00       	call   a63c60 <_ZN16KPlayerTitleData9CreateInsEv@@Base+0xc5aa>
  4dca2d:	48 8b 05 94 1a 9b 01 	mov    rax,QWORD PTR [rip+0x19b1a94]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dca34:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dca37:	ba 07 45 2e c2       	mov    edx,0xc22e4507
  4dca3c:	89 c8                	mov    eax,ecx
  4dca3e:	f7 ea                	imul   edx
  4dca40:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  4dca43:	89 c2                	mov    edx,eax
  4dca45:	c1 fa 0e             	sar    edx,0xe
  4dca48:	89 c8                	mov    eax,ecx
  4dca4a:	c1 f8 1f             	sar    eax,0x1f
  4dca4d:	89 d3                	mov    ebx,edx
  4dca4f:	29 c3                	sub    ebx,eax
  4dca51:	89 d8                	mov    eax,ebx
  4dca53:	69 c0 60 54 00 00    	imul   eax,eax,0x5460
  4dca59:	89 ca                	mov    edx,ecx
  4dca5b:	29 c2                	sub    edx,eax
  4dca5d:	89 d0                	mov    eax,edx
  4dca5f:	85 c0                	test   eax,eax
  4dca61:	0f 85 85 00 00 00    	jne    4dcaec <_ZN12KNpcTemplateD1Ev@@Base+0x4342>
  4dca67:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dca6b:	be 08 00 00 00       	mov    esi,0x8
  4dca70:	48 89 c7             	mov    rdi,rax
  4dca73:	e8 6a 7e ff ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  4dca78:	85 c0                	test   eax,eax
  4dca7a:	0f 95 c0             	setne  al
  4dca7d:	84 c0                	test   al,al
  4dca7f:	74 46                	je     4dcac7 <_ZN12KNpcTemplateD1Ev@@Base+0x431d>
  4dca81:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dca85:	8b 80 20 5f 00 00    	mov    eax,DWORD PTR [rax+0x5f20]
  4dca8b:	83 f8 01             	cmp    eax,0x1
  4dca8e:	75 27                	jne    4dcab7 <_ZN12KNpcTemplateD1Ev@@Base+0x430d>
  4dca90:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dca94:	48 05 28 5f 00 00    	add    rax,0x5f28
  4dca9a:	be 01 00 00 00       	mov    esi,0x1
  4dca9f:	48 89 c7             	mov    rdi,rax
  4dcaa2:	e8 3f e8 05 00       	call   53b2e6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9a18>
  4dcaa7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcaab:	c7 80 20 5f 00 00 00 	mov    DWORD PTR [rax+0x5f20],0x0
  4dcab2:	00 00 00 
  4dcab5:	eb 35                	jmp    4dcaec <_ZN12KNpcTemplateD1Ev@@Base+0x4342>
  4dcab7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcabb:	c7 80 20 5f 00 00 01 	mov    DWORD PTR [rax+0x5f20],0x1
  4dcac2:	00 00 00 
  4dcac5:	eb 25                	jmp    4dcaec <_ZN12KNpcTemplateD1Ev@@Base+0x4342>
  4dcac7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcacb:	48 05 28 5f 00 00    	add    rax,0x5f28
  4dcad1:	be 01 00 00 00       	mov    esi,0x1
  4dcad6:	48 89 c7             	mov    rdi,rax
  4dcad9:	e8 08 e8 05 00       	call   53b2e6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9a18>
  4dcade:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcae2:	c7 80 20 5f 00 00 00 	mov    DWORD PTR [rax+0x5f20],0x0
  4dcae9:	00 00 00 
  4dcaec:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcaf0:	48 05 f8 68 00 00    	add    rax,0x68f8
  4dcaf6:	be cd 09 00 00       	mov    esi,0x9cd
  4dcafb:	48 89 c7             	mov    rdi,rax
  4dcafe:	e8 df 96 30 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  4dcb03:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  4dcb06:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  4dcb0a:	7e 54                	jle    4dcb60 <_ZN12KNpcTemplateD1Ev@@Base+0x43b6>
  4dcb0c:	83 6d b4 01          	sub    DWORD PTR [rbp-0x4c],0x1
  4dcb10:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  4dcb13:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  4dcb18:	89 c8                	mov    eax,ecx
  4dcb1a:	f7 ea                	imul   edx
  4dcb1c:	c1 fa 02             	sar    edx,0x2
  4dcb1f:	89 c8                	mov    eax,ecx
  4dcb21:	c1 f8 1f             	sar    eax,0x1f
  4dcb24:	29 c2                	sub    edx,eax
  4dcb26:	89 d0                	mov    eax,edx
  4dcb28:	c1 e0 03             	shl    eax,0x3
  4dcb2b:	01 d0                	add    eax,edx
  4dcb2d:	01 c0                	add    eax,eax
  4dcb2f:	89 ca                	mov    edx,ecx
  4dcb31:	29 c2                	sub    edx,eax
  4dcb33:	85 d2                	test   edx,edx
  4dcb35:	0f 94 c0             	sete   al
  4dcb38:	0f b6 d0             	movzx  edx,al
  4dcb3b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcb3f:	48 8d 98 f8 68 00 00 	lea    rbx,[rax+0x68f8]
  4dcb46:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4dcb49:	41 b8 00 00 00 00    	mov    r8d,0x0
  4dcb4f:	89 d1                	mov    ecx,edx
  4dcb51:	89 c2                	mov    edx,eax
  4dcb53:	be cd 09 00 00       	mov    esi,0x9cd
  4dcb58:	48 89 df             	mov    rdi,rbx
  4dcb5b:	e8 b2 96 30 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  4dcb60:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcb64:	8b 80 cc 10 09 00    	mov    eax,DWORD PTR [rax+0x910cc]
  4dcb6a:	85 c0                	test   eax,eax
  4dcb6c:	0f 8e fe 00 00 00    	jle    4dcc70 <_ZN12KNpcTemplateD1Ev@@Base+0x44c6>
  4dcb72:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcb76:	8b 80 c8 10 09 00    	mov    eax,DWORD PTR [rax+0x910c8]
  4dcb7c:	85 c0                	test   eax,eax
  4dcb7e:	0f 8e ec 00 00 00    	jle    4dcc70 <_ZN12KNpcTemplateD1Ev@@Base+0x44c6>
  4dcb84:	48 8b 05 3d 19 9b 01 	mov    rax,QWORD PTR [rip+0x19b193d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dcb8b:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  4dcb8e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcb92:	8b 80 cc 10 09 00    	mov    eax,DWORD PTR [rax+0x910cc]
  4dcb98:	39 c2                	cmp    edx,eax
  4dcb9a:	0f 8e d0 00 00 00    	jle    4dcc70 <_ZN12KNpcTemplateD1Ev@@Base+0x44c6>
  4dcba0:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  4dcba7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcbab:	8b 80 c8 10 09 00    	mov    eax,DWORD PTR [rax+0x910c8]
  4dcbb1:	c1 e8 10             	shr    eax,0x10
  4dcbb4:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4dcbb7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcbbb:	8b 80 c8 10 09 00    	mov    eax,DWORD PTR [rax+0x910c8]
  4dcbc1:	25 ff ff 00 00       	and    eax,0xffff
  4dcbc6:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  4dcbc9:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  4dcbcd:	7f 07                	jg     4dcbd6 <_ZN12KNpcTemplateD1Ev@@Base+0x442c>
  4dcbcf:	c7 45 e4 01 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x1
  4dcbd6:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4dcbd9:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4dcbdd:	48 8d 8a 58 60 00 00 	lea    rcx,[rdx+0x6058]
  4dcbe4:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4dcbe7:	89 c6                	mov    esi,eax
  4dcbe9:	48 89 cf             	mov    rdi,rcx
  4dcbec:	e8 b3 9a 1a 00       	call   6866a4 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0xb4f2>
  4dcbf1:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4dcbf4:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcbf8:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4dcbfe:	85 c0                	test   eax,eax
  4dcc00:	78 52                	js     4dcc54 <_ZN12KNpcTemplateD1Ev@@Base+0x44aa>
  4dcc02:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  4dcc06:	7e 27                	jle    4dcc2f <_ZN12KNpcTemplateD1Ev@@Base+0x4485>
  4dcc08:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4dcc0b:	0f b7 d0             	movzx  edx,ax
  4dcc0e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcc12:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4dcc18:	89 c6                	mov    esi,eax
  4dcc1a:	48 8b 05 c7 fd 9a 01 	mov    rax,QWORD PTR [rip+0x19afdc7]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dcc21:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4dcc28:	e8 1b ff 16 00       	call   64cb48 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x2028>
  4dcc2d:	eb 25                	jmp    4dcc54 <_ZN12KNpcTemplateD1Ev@@Base+0x44aa>
  4dcc2f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4dcc32:	0f be d0             	movsx  edx,al
  4dcc35:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcc39:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  4dcc3f:	89 c6                	mov    esi,eax
  4dcc41:	48 8b 05 a0 fd 9a 01 	mov    rax,QWORD PTR [rip+0x19afda0]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dcc48:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4dcc4f:	e8 a2 fe 16 00       	call   64caf6 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x1fd6>
  4dcc54:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcc58:	c7 80 c8 10 09 00 00 	mov    DWORD PTR [rax+0x910c8],0x0
  4dcc5f:	00 00 00 
  4dcc62:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcc66:	c7 80 cc 10 09 00 00 	mov    DWORD PTR [rax+0x910cc],0x0
  4dcc6d:	00 00 00 
  4dcc70:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcc74:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  4dcc7a:	48 89 c7             	mov    rdi,rax
  4dcc7d:	e8 d2 a4 03 00       	call   517154 <_ZN15KPlayerEventManD1Ev@@Base+0x70fe>
  4dcc82:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcc86:	48 05 f8 50 00 00    	add    rax,0x50f8
  4dcc8c:	48 89 c7             	mov    rdi,rax
  4dcc8f:	e8 72 59 4e 00       	call   9c2606 <_ZN11KAffairDataD1Ev@@Base+0x7ec8>
  4dcc94:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcc98:	8b 80 64 71 08 00    	mov    eax,DWORD PTR [rax+0x87164]
  4dcc9e:	85 c0                	test   eax,eax
  4dcca0:	78 17                	js     4dccb9 <_ZN12KNpcTemplateD1Ev@@Base+0x450f>
  4dcca2:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcca6:	8b 80 64 71 08 00    	mov    eax,DWORD PTR [rax+0x87164]
  4dccac:	8d 50 ff             	lea    edx,[rax-0x1]
  4dccaf:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dccb3:	89 90 64 71 08 00    	mov    DWORD PTR [rax+0x87164],edx
  4dccb9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dccbd:	8b 80 e0 0b 09 00    	mov    eax,DWORD PTR [rax+0x90be0]
  4dccc3:	85 c0                	test   eax,eax
  4dccc5:	7e 17                	jle    4dccde <_ZN12KNpcTemplateD1Ev@@Base+0x4534>
  4dccc7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcccb:	8b 80 e0 0b 09 00    	mov    eax,DWORD PTR [rax+0x90be0]
  4dccd1:	8d 50 ff             	lea    edx,[rax-0x1]
  4dccd4:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dccd8:	89 90 e0 0b 09 00    	mov    DWORD PTR [rax+0x90be0],edx
  4dccde:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcce2:	48 05 58 75 08 00    	add    rax,0x87558
  4dcce8:	48 89 c7             	mov    rdi,rax
  4dcceb:	e8 60 05 56 00       	call   a3d250 <_ZN15KBattleRankViewD1Ev@@Base+0x95f4>
  4dccf0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dccf4:	48 05 a8 71 08 00    	add    rax,0x871a8
  4dccfa:	48 89 c7             	mov    rdi,rax
  4dccfd:	e8 76 5e 01 00       	call   4f2b78 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9cf6>
  4dcd02:	85 c0                	test   eax,eax
  4dcd04:	74 35                	je     4dcd3b <_ZN12KNpcTemplateD1Ev@@Base+0x4591>
  4dcd06:	48 8b 05 bb 17 9b 01 	mov    rax,QWORD PTR [rip+0x19b17bb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dcd0d:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dcd10:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  4dcd15:	89 c8                	mov    eax,ecx
  4dcd17:	f7 ea                	imul   edx
  4dcd19:	c1 fa 02             	sar    edx,0x2
  4dcd1c:	89 c8                	mov    eax,ecx
  4dcd1e:	c1 f8 1f             	sar    eax,0x1f
  4dcd21:	29 c2                	sub    edx,eax
  4dcd23:	89 d0                	mov    eax,edx
  4dcd25:	c1 e0 03             	shl    eax,0x3
  4dcd28:	01 d0                	add    eax,edx
  4dcd2a:	01 c0                	add    eax,eax
  4dcd2c:	89 ca                	mov    edx,ecx
  4dcd2e:	29 c2                	sub    edx,eax
  4dcd30:	85 d2                	test   edx,edx
  4dcd32:	75 07                	jne    4dcd3b <_ZN12KNpcTemplateD1Ev@@Base+0x4591>
  4dcd34:	b8 01 00 00 00       	mov    eax,0x1
  4dcd39:	eb 05                	jmp    4dcd40 <_ZN12KNpcTemplateD1Ev@@Base+0x4596>
  4dcd3b:	b8 00 00 00 00       	mov    eax,0x0
  4dcd40:	84 c0                	test   al,al
  4dcd42:	74 12                	je     4dcd56 <_ZN12KNpcTemplateD1Ev@@Base+0x45ac>
  4dcd44:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcd48:	48 05 a8 71 08 00    	add    rax,0x871a8
  4dcd4e:	48 89 c7             	mov    rdi,rax
  4dcd51:	e8 0a 13 5b 00       	call   a8e060 <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0xa016>
  4dcd56:	48 8b 05 6b 17 9b 01 	mov    rax,QWORD PTR [rip+0x19b176b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dcd5d:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dcd60:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  4dcd65:	89 c8                	mov    eax,ecx
  4dcd67:	f7 ea                	imul   edx
  4dcd69:	c1 fa 02             	sar    edx,0x2
  4dcd6c:	89 c8                	mov    eax,ecx
  4dcd6e:	c1 f8 1f             	sar    eax,0x1f
  4dcd71:	29 c2                	sub    edx,eax
  4dcd73:	89 d0                	mov    eax,edx
  4dcd75:	c1 e0 03             	shl    eax,0x3
  4dcd78:	01 d0                	add    eax,edx
  4dcd7a:	01 c0                	add    eax,eax
  4dcd7c:	89 ca                	mov    edx,ecx
  4dcd7e:	29 c2                	sub    edx,eax
  4dcd80:	85 d2                	test   edx,edx
  4dcd82:	75 12                	jne    4dcd96 <_ZN12KNpcTemplateD1Ev@@Base+0x45ec>
  4dcd84:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcd88:	48 05 60 10 09 00    	add    rax,0x91060
  4dcd8e:	48 89 c7             	mov    rdi,rax
  4dcd91:	e8 1a b5 5d 00       	call   ab82b0 <_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev@@Base+0x23442>
  4dcd96:	48 8b 05 2b 17 9b 01 	mov    rax,QWORD PTR [rip+0x19b172b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dcd9d:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  4dcda0:	89 c2                	mov    edx,eax
  4dcda2:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4dcda6:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  4dcdaa:	48 81 c1 58 11 09 00 	add    rcx,0x91158
  4dcdb1:	48 89 c6             	mov    rsi,rax
  4dcdb4:	48 89 cf             	mov    rdi,rcx
  4dcdb7:	e8 52 eb 6a 00       	call   b8b90e <_ZN7KPetCfgD1Ev@@Base+0x97be>
  4dcdbc:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcdc0:	48 05 80 29 09 00    	add    rax,0x92980
  4dcdc6:	48 89 c7             	mov    rdi,rax
  4dcdc9:	e8 ba 49 79 00       	call   c71788 <_ZN10KEquipFeedD1Ev@@Base+0x1fec2>
  4dcdce:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dcdd2:	8b 80 48 2a 09 00    	mov    eax,DWORD PTR [rax+0x92a48]
  4dcdd8:	85 c0                	test   eax,eax
  4dcdda:	74 50                	je     4dce2c <_ZN12KNpcTemplateD1Ev@@Base+0x4682>
  4dcddc:	48 8b 05 e5 16 9b 01 	mov    rax,QWORD PTR [rip+0x19b16e5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dcde3:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dcde6:	ba 49 d6 b9 f2       	mov    edx,0xf2b9d649
  4dcdeb:	89 c8                	mov    eax,ecx
  4dcded:	f7 ea                	imul   edx
  4dcdef:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  4dcdf2:	89 c2                	mov    edx,eax
  4dcdf4:	c1 fa 09             	sar    edx,0x9
  4dcdf7:	89 c8                	mov    eax,ecx
  4dcdf9:	c1 f8 1f             	sar    eax,0x1f
  4dcdfc:	89 d3                	mov    ebx,edx
  4dcdfe:	29 c3                	sub    ebx,eax
  4dce00:	89 d8                	mov    eax,ebx
  4dce02:	69 c0 1c 02 00 00    	imul   eax,eax,0x21c
  4dce08:	89 ca                	mov    edx,ecx
  4dce0a:	29 c2                	sub    edx,eax
  4dce0c:	89 d0                	mov    eax,edx
  4dce0e:	85 c0                	test   eax,eax
  4dce10:	75 1a                	jne    4dce2c <_ZN12KNpcTemplateD1Ev@@Base+0x4682>
  4dce12:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4dce16:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4dce1a:	48 81 c2 10 2a 09 00 	add    rdx,0x92a10
  4dce21:	48 89 c6             	mov    rsi,rax
  4dce24:	48 89 d7             	mov    rdi,rdx
  4dce27:	e8 86 6a 82 00       	call   d038b2 <_ZN13KSystemNoticeD1Ev@@Base+0x840>
  4dce2c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dce30:	8b 90 58 2e 09 00    	mov    edx,DWORD PTR [rax+0x92e58]
  4dce36:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dce3a:	8b 80 7c 71 08 00    	mov    eax,DWORD PTR [rax+0x8717c]
  4dce40:	39 c2                	cmp    edx,eax
  4dce42:	74 3b                	je     4dce7f <_ZN12KNpcTemplateD1Ev@@Base+0x46d5>
  4dce44:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dce48:	8b 80 7c 71 08 00    	mov    eax,DWORD PTR [rax+0x8717c]
  4dce4e:	89 c2                	mov    edx,eax
  4dce50:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dce54:	89 90 58 2e 09 00    	mov    DWORD PTR [rax+0x92e58],edx
  4dce5a:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dce5e:	8b 80 7c 71 08 00    	mov    eax,DWORD PTR [rax+0x8717c]
  4dce64:	83 c0 01             	add    eax,0x1
  4dce67:	89 c3                	mov    ebx,eax
  4dce69:	e8 ec 07 89 00       	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  4dce6e:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  4dce72:	89 da                	mov    edx,ebx
  4dce74:	48 89 ce             	mov    rsi,rcx
  4dce77:	48 89 c7             	mov    rdi,rax
  4dce7a:	e8 c3 21 89 00       	call   d6f042 <_ZN12KEventCenterD1Ev@@Base+0x1ada>
  4dce7f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dce83:	48 05 68 2e 09 00    	add    rax,0x92e68
  4dce89:	48 89 c7             	mov    rdi,rax
  4dce8c:	e8 13 21 8c 00       	call   d9efa4 <_ZN4KMisD1Ev@@Base+0x267d2>
  4dce91:	eb 0d                	jmp    4dcea0 <_ZN12KNpcTemplateD1Ev@@Base+0x46f6>
  4dce93:	90                   	nop
  4dce94:	eb 0a                	jmp    4dcea0 <_ZN12KNpcTemplateD1Ev@@Base+0x46f6>
  4dce96:	90                   	nop
  4dce97:	eb 07                	jmp    4dcea0 <_ZN12KNpcTemplateD1Ev@@Base+0x46f6>
  4dce99:	90                   	nop
  4dce9a:	eb 04                	jmp    4dcea0 <_ZN12KNpcTemplateD1Ev@@Base+0x46f6>
  4dce9c:	90                   	nop
  4dce9d:	eb 01                	jmp    4dcea0 <_ZN12KNpcTemplateD1Ev@@Base+0x46f6>
  4dce9f:	90                   	nop
  4dcea0:	48 83 c4 78          	add    rsp,0x78
  4dcea4:	5b                   	pop    rbx
  4dcea5:	c9                   	leave
  4dcea6:	c3                   	ret
