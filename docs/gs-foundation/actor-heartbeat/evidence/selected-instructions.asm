# Nearest-symbol offset annotations are not original method names. Input path anonymized.

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000005aa094 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x787c6>:
  5aa094:	55                   	push   rbp
  5aa095:	48 89 e5             	mov    rbp,rsp
  5aa098:	53                   	push   rbx
  5aa099:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  5aa0a0:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5aa0a4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0a8:	8b 90 e8 18 00 00    	mov    edx,DWORD PTR [rax+0x18e8]
  5aa0ae:	48 8b 05 13 44 8e 01 	mov    rax,QWORD PTR [rip+0x18e4413]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aa0b5:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5aa0b8:	39 c2                	cmp    edx,eax
  5aa0ba:	0f 84 df 0d 00 00    	je     5aae9f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795d1>
  5aa0c0:	48 8b 05 01 44 8e 01 	mov    rax,QWORD PTR [rip+0x18e4401]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aa0c7:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5aa0ca:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0ce:	89 90 e8 18 00 00    	mov    DWORD PTR [rax+0x18e8],edx
  5aa0d4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0d8:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa0de:	83 f8 0b             	cmp    eax,0xb
  5aa0e1:	0f 84 bb 0d 00 00    	je     5aaea2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795d4>
  5aa0e7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0eb:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa0f1:	83 f8 04             	cmp    eax,0x4
  5aa0f4:	0f 85 94 06 00 00    	jne    5aa78e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78ec0>


<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000005aa8af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78fe1>:
  5aa8af:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8b3:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5aa8b6:	85 c0                	test   eax,eax
  5aa8b8:	0f 8e f3 05 00 00    	jle    5aaeb1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795e3>
  5aa8be:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8c2:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aa8c8:	25 00 02 00 00       	and    eax,0x200
  5aa8cd:	85 c0                	test   eax,eax
  5aa8cf:	0f 85 df 05 00 00    	jne    5aaeb4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795e6>
  5aa8d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8d9:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aa8df:	25 00 00 00 10       	and    eax,0x10000000
  5aa8e4:	85 c0                	test   eax,eax
  5aa8e6:	74 6f                	je     5aa957 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79089>
  5aa8e8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8ec:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5aa8f2:	83 f8 05             	cmp    eax,0x5
  5aa8f5:	0f 84 bc 05 00 00    	je     5aaeb7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795e9>
  5aa8fb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8ff:	be 05 00 00 00       	mov    esi,0x5
  5aa904:	48 89 c7             	mov    rdi,rax
  5aa907:	e8 ba 05 00 00       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5aa90c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa910:	c7 80 f4 12 00 00 00 	mov    DWORD PTR [rax+0x12f4],0x0
  5aa917:	00 00 00 
  5aa91a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa91e:	c7 80 f8 12 00 00 00 	mov    DWORD PTR [rax+0x12f8],0x0
  5aa925:	00 00 00 
  5aa928:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa92c:	c7 80 fc 12 00 00 00 	mov    DWORD PTR [rax+0x12fc],0x0
  5aa933:	00 00 00 
  5aa936:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa93a:	c7 80 00 13 00 00 00 	mov    DWORD PTR [rax+0x1300],0x0
  5aa941:	00 00 00 
  5aa944:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa948:	c7 80 04 13 00 00 00 	mov    DWORD PTR [rax+0x1304],0x0
  5aa94f:	00 00 00 
  5aa952:	e9 64 05 00 00       	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aa957:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa95b:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5aa961:	8d 50 01             	lea    edx,[rax+0x1]
  5aa964:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa968:	89 90 b0 18 00 00    	mov    DWORD PTR [rax+0x18b0],edx


<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000005aaa63 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79195>:
  5aaa63:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa67:	48 89 c7             	mov    rdi,rax
  5aaa6a:	e8 5d 49 00 00       	call   5af3cc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dafe>
  5aaa6f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa73:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaa7a:	48 85 c0             	test   rax,rax
  5aaa7d:	74 5b                	je     5aaada <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7920c>
  5aaa7f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa83:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaa8a:	83 e0 01             	and    eax,0x1
  5aaa8d:	84 c0                	test   al,al
  5aaa8f:	74 2a                	je     5aaabb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x791ed>
  5aaa91:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa95:	48 8b 80 50 01 00 00 	mov    rax,QWORD PTR [rax+0x150]
  5aaa9c:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  5aaaa0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5aaaa3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaaa7:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaaae:	48 83 e8 01          	sub    rax,0x1
  5aaab2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5aaab6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aaab9:	eb 0b                	jmp    5aaac6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x791f8>
  5aaabb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaabf:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaac6:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aaaca:	48 8b 92 50 01 00 00 	mov    rdx,QWORD PTR [rdx+0x150]
  5aaad1:	48 03 55 a8          	add    rdx,QWORD PTR [rbp-0x58]
  5aaad5:	48 89 d7             	mov    rdi,rdx
  5aaad8:	ff d0                	call   rax
  5aaada:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaade:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aaae4:	25 80 00 00 00       	and    eax,0x80
  5aaae9:	85 c0                	test   eax,eax
  5aaaeb:	75 0c                	jne    5aaaf9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7922b>
  5aaaed:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaaf1:	48 89 c7             	mov    rdi,rax
  5aaaf4:	e8 21 50 00 00       	call   5afb1a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e24c>


<input>:     file format elf64-x86-64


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


<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc353 <_ZN12KNpcTemplateD1Ev@@Base+0x3ba9>:
  4dc353:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc357:	8b 80 0c 72 08 00    	mov    eax,DWORD PTR [rax+0x8720c]
  4dc35d:	83 e0 10             	and    eax,0x10
  4dc360:	85 c0                	test   eax,eax
  4dc362:	0f 85 2e 0b 00 00    	jne    4dce96 <_ZN12KNpcTemplateD1Ev@@Base+0x46ec>


<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc640 <_ZN12KNpcTemplateD1Ev@@Base+0x3e96>:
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


<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006ced99 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4a8f>:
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
