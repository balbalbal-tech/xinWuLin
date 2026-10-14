
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006e7f4e <_ZN12KSubWorldSetD1Ev@@Base+0x1238>:
  6e7f4e:	55                                              	push   rbp
  6e7f4f:	48 89 e5                                        	mov    rbp,rsp
  6e7f52:	41 54                                           	push   r12
  6e7f54:	53                                              	push   rbx
  6e7f55:	48 81 ec c0 02 00 00                            	sub    rsp,0x2c0
  6e7f5c:	48 89 bd 78 fd ff ff                            	mov    QWORD PTR [rbp-0x288],rdi
  6e7f63:	48 c7 45 80 00 00 00 00                         	mov    QWORD PTR [rbp-0x80],0x0
  6e7f6b:	48 c7 45 88 00 00 00 00                         	mov    QWORD PTR [rbp-0x78],0x0
  6e7f73:	48 c7 45 90 00 00 00 00                         	mov    QWORD PTR [rbp-0x70],0x0
  6e7f7b:	48 c7 45 98 00 00 00 00                         	mov    QWORD PTR [rbp-0x68],0x0
  6e7f83:	c7 45 a0 00 00 00 00                            	mov    DWORD PTR [rbp-0x60],0x0
  6e7f8a:	e8 49 2e d6 ff                                  	call   44add8 <clock@plt>
  6e7f8f:	89 45 b4                                        	mov    DWORD PTR [rbp-0x4c],eax
  6e7f92:	c7 45 b8 00 00 00 00                            	mov    DWORD PTR [rbp-0x48],0x0
  6e7f99:	eb 5f                                           	jmp    6e7ffa <_ZN12KSubWorldSetD1Ev@@Base+0x12e4>
  6e7f9b:	48 8b 05 26 65 7a 01                            	mov    rax,QWORD PTR [rip+0x17a6526]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e7fa2:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6e7fa9:	8b 55 b8                                        	mov    edx,DWORD PTR [rbp-0x48]
  6e7fac:	89 d6                                           	mov    esi,edx
  6e7fae:	48 89 c7                                        	mov    rdi,rax
  6e7fb1:	e8 86 cf de ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6e7fb6:	48 89 45 c0                                     	mov    QWORD PTR [rbp-0x40],rax
  6e7fba:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  6e7fbf:	74 39                                           	je     6e7ffa <_ZN12KSubWorldSetD1Ev@@Base+0x12e4>
  6e7fc1:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  6e7fc5:	8b 80 78 01 00 00                               	mov    eax,DWORD PTR [rax+0x178]
  6e7fcb:	85 c0                                           	test   eax,eax
  6e7fcd:	7e 2b                                           	jle    6e7ffa <_ZN12KSubWorldSetD1Ev@@Base+0x12e4>
  6e7fcf:	48 8b 05 f2 64 7a 01                            	mov    rax,QWORD PTR [rip+0x17a64f2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e7fd6:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  6e7fd9:	89 c2                                           	mov    edx,eax
  6e7fdb:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  6e7fdf:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  6e7fe5:	89 c6                                           	mov    esi,eax
  6e7fe7:	48 8b 05 fa 49 7a 01                            	mov    rax,QWORD PTR [rip+0x17a49fa]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6e7fee:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  6e7ff5:	e8 62 65 f6 ff                                  	call   64e55c <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3a3c>
  6e7ffa:	48 8b 05 c7 64 7a 01                            	mov    rax,QWORD PTR [rip+0x17a64c7]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8001:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6e8008:	8b 55 b8                                        	mov    edx,DWORD PTR [rbp-0x48]
  6e800b:	89 d6                                           	mov    esi,edx
  6e800d:	48 89 c7                                        	mov    rdi,rax
  6e8010:	e8 a3 d6 de ff                                  	call   4d56b8 <_ZN9KBlueBossD1Ev@@Base+0xbd2>
  6e8015:	89 45 b8                                        	mov    DWORD PTR [rbp-0x48],eax
  6e8018:	83 7d b8 00                                     	cmp    DWORD PTR [rbp-0x48],0x0
  6e801c:	0f 95 c0                                        	setne  al
  6e801f:	84 c0                                           	test   al,al
  6e8021:	0f 85 74 ff ff ff                               	jne    6e7f9b <_ZN12KSubWorldSetD1Ev@@Base+0x1285>
  6e8027:	e8 ac 2d d6 ff                                  	call   44add8 <clock@plt>
  6e802c:	2b 45 b4                                        	sub    eax,DWORD PTR [rbp-0x4c]
  6e802f:	89 45 80                                        	mov    DWORD PTR [rbp-0x80],eax
  6e8032:	e8 a5 af e0 ff                                  	call   4f2fdc <_ZN19KPlayerRestrictions27_ProcessUseItemRestrictionsEi@@Base+0x1d0>
  6e8037:	89 c7                                           	mov    edi,eax
  6e8039:	e8 46 2a 55 00                                  	call   c3aa84 <_ZN15KPostOfficeInst24HandleLogAttachmentTraceESsP21tagMailAttachmentInfoP12MailBaseInfo24eMailAttachmentTraceType@@Base+0x66da>
  6e803e:	e8 95 2d d6 ff                                  	call   44add8 <clock@plt>
  6e8043:	2b 45 b4                                        	sub    eax,DWORD PTR [rbp-0x4c]
  6e8046:	89 45 84                                        	mov    DWORD PTR [rbp-0x7c],eax
  6e8049:	48 8b 05 78 64 7a 01                            	mov    rax,QWORD PTR [rip+0x17a6478]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8050:	8b 80 4c 2c 17 00                               	mov    eax,DWORD PTR [rax+0x172c4c]
  6e8056:	85 c0                                           	test   eax,eax
  6e8058:	7e 3f                                           	jle    6e8099 <_ZN12KSubWorldSetD1Ev@@Base+0x1383>
  6e805a:	48 8b 05 67 64 7a 01                            	mov    rax,QWORD PTR [rip+0x17a6467]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8061:	8b 80 4c 2c 17 00                               	mov    eax,DWORD PTR [rax+0x172c4c]
  6e8067:	8d 50 ff                                        	lea    edx,[rax-0x1]
  6e806a:	48 8b 05 57 64 7a 01                            	mov    rax,QWORD PTR [rip+0x17a6457]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8071:	89 90 4c 2c 17 00                               	mov    DWORD PTR [rax+0x172c4c],edx
  6e8077:	48 8b 05 4a 64 7a 01                            	mov    rax,QWORD PTR [rip+0x17a644a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e807e:	8b 80 4c 2c 17 00                               	mov    eax,DWORD PTR [rax+0x172c4c]
  6e8084:	85 c0                                           	test   eax,eax
  6e8086:	75 11                                           	jne    6e8099 <_ZN12KSubWorldSetD1Ev@@Base+0x1383>
  6e8088:	48 8b 05 39 64 7a 01                            	mov    rax,QWORD PTR [rip+0x17a6439]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e808f:	c7 80 48 2c 17 00 00 00 00 00                   	mov    DWORD PTR [rax+0x172c48],0x0
  6e8099:	48 8b 05 28 32 7a 01                            	mov    rax,QWORD PTR [rip+0x17a3228]        # 1e8b2c8 <g_AntiPlugConfig@@Base-0x1175198>
  6e80a0:	48 89 c7                                        	mov    rdi,rax
  6e80a3:	e8 34 68 21 00                                  	call   8fe8dc <_ZN18KAntiBotSignConfigD1Ev@@Base+0xf036>
  6e80a8:	85 c0                                           	test   eax,eax
  6e80aa:	74 22                                           	je     6e80ce <_ZN12KSubWorldSetD1Ev@@Base+0x13b8>
  6e80ac:	48 8b 05 15 64 7a 01                            	mov    rax,QWORD PTR [rip+0x17a6415]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e80b3:	8b 50 1c                                        	mov    edx,DWORD PTR [rax+0x1c]
  6e80b6:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e80bd:	8b 80 0c 2d 00 00                               	mov    eax,DWORD PTR [rax+0x2d0c]
  6e80c3:	39 c2                                           	cmp    edx,eax
  6e80c5:	7c 07                                           	jl     6e80ce <_ZN12KSubWorldSetD1Ev@@Base+0x13b8>
  6e80c7:	b8 01 00 00 00                                  	mov    eax,0x1
  6e80cc:	eb 05                                           	jmp    6e80d3 <_ZN12KSubWorldSetD1Ev@@Base+0x13bd>
  6e80ce:	b8 00 00 00 00                                  	mov    eax,0x0
  6e80d3:	84 c0                                           	test   al,al
  6e80d5:	0f 84 5c 01 00 00                               	je     6e8237 <_ZN12KSubWorldSetD1Ev@@Base+0x1521>
  6e80db:	48 8b 05 e6 31 7a 01                            	mov    rax,QWORD PTR [rip+0x17a31e6]        # 1e8b2c8 <g_AntiPlugConfig@@Base-0x1175198>
  6e80e2:	48 89 c7                                        	mov    rdi,rax
  6e80e5:	e8 84 6a 21 00                                  	call   8feb6e <_ZN18KAntiBotSignConfigD1Ev@@Base+0xf2c8>
  6e80ea:	89 45 cc                                        	mov    DWORD PTR [rbp-0x34],eax
  6e80ed:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e80f4:	8b 80 0c 2d 00 00                               	mov    eax,DWORD PTR [rax+0x2d0c]
  6e80fa:	85 c0                                           	test   eax,eax
  6e80fc:	0f 8e 13 01 00 00                               	jle    6e8215 <_ZN12KSubWorldSetD1Ev@@Base+0x14ff>
  6e8102:	48 8b 05 bf 63 7a 01                            	mov    rax,QWORD PTR [rip+0x17a63bf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8109:	8b 80 b8 2b 17 00                               	mov    eax,DWORD PTR [rax+0x172bb8]
  6e810f:	8d 50 01                                        	lea    edx,[rax+0x1]
  6e8112:	48 8b 05 af 63 7a 01                            	mov    rax,QWORD PTR [rip+0x17a63af]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8119:	89 90 b8 2b 17 00                               	mov    DWORD PTR [rax+0x172bb8],edx
  6e811f:	48 8b 05 a2 63 7a 01                            	mov    rax,QWORD PTR [rip+0x17a63a2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8126:	8b 98 b8 2b 17 00                               	mov    ebx,DWORD PTR [rax+0x172bb8]
  6e812c:	48 8b 05 95 31 7a 01                            	mov    rax,QWORD PTR [rip+0x17a3195]        # 1e8b2c8 <g_AntiPlugConfig@@Base-0x1175198>
  6e8133:	48 89 c7                                        	mov    rdi,rax
  6e8136:	e8 83 67 21 00                                  	call   8fe8be <_ZN18KAntiBotSignConfigD1Ev@@Base+0xf018>
  6e813b:	39 c3                                           	cmp    ebx,eax
  6e813d:	0f 94 c0                                        	sete   al
  6e8140:	84 c0                                           	test   al,al
  6e8142:	74 1c                                           	je     6e8160 <_ZN12KSubWorldSetD1Ev@@Base+0x144a>
  6e8144:	48 8b 05 7d 31 7a 01                            	mov    rax,QWORD PTR [rip+0x17a317d]        # 1e8b2c8 <g_AntiPlugConfig@@Base-0x1175198>
  6e814b:	48 89 c7                                        	mov    rdi,rax
  6e814e:	e8 8d 6c 21 00                                  	call   8fede0 <_ZN18KAntiBotSignConfigD1Ev@@Base+0xf53a>
  6e8153:	48 8b 15 6e 63 7a 01                            	mov    rdx,QWORD PTR [rip+0x17a636e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e815a:	89 82 b8 2b 17 00                               	mov    DWORD PTR [rdx+0x172bb8],eax
  6e8160:	48 8d 85 80 fd ff ff                            	lea    rax,[rbp-0x280]
  6e8167:	48 89 c7                                        	mov    rdi,rax
  6e816a:	e8 89 2f d6 ff                                  	call   44b0f8 <_ZNSt14basic_ofstreamIcSt11char_traitsIcEEC1Ev@plt>
  6e816f:	be 20 00 00 00                                  	mov    esi,0x20
  6e8174:	bf 10 00 00 00                                  	mov    edi,0x10
  6e8179:	e8 53 67 00 00                                  	call   6ee8d1 <_ZN12KSubWorldSetD1Ev@@Base+0x7bbb>
  6e817e:	89 c2                                           	mov    edx,eax
  6e8180:	48 8d 85 80 fd ff ff                            	lea    rax,[rbp-0x280]
  6e8187:	48 8d 35 e4 96 ce 00                            	lea    rsi,[rip+0xce96e4]        # 13d1872 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfc12>
  6e818e:	48 89 c7                                        	mov    rdi,rax
  6e8191:	e8 52 3e d6 ff                                  	call   44bfe8 <_ZNSt14basic_ofstreamIcSt11char_traitsIcEE4openEPKcSt13_Ios_Openmode@plt>
  6e8196:	48 8d 85 80 fd ff ff                            	lea    rax,[rbp-0x280]
  6e819d:	48 05 f8 00 00 00                               	add    rax,0xf8
  6e81a3:	48 89 c7                                        	mov    rdi,rax
  6e81a6:	e8 2d 2d d6 ff                                  	call   44aed8 <_ZNKSt9basic_iosIcSt11char_traitsIcEEcvPvEv@plt>
  6e81ab:	48 85 c0                                        	test   rax,rax
  6e81ae:	0f 95 c0                                        	setne  al
  6e81b1:	84 c0                                           	test   al,al
  6e81b3:	74 51                                           	je     6e8206 <_ZN12KSubWorldSetD1Ev@@Base+0x14f0>
  6e81b5:	48 8b 05 0c 63 7a 01                            	mov    rax,QWORD PTR [rip+0x17a630c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e81bc:	8b 90 b8 2b 17 00                               	mov    edx,DWORD PTR [rax+0x172bb8]
  6e81c2:	48 8d 85 80 fd ff ff                            	lea    rax,[rbp-0x280]
  6e81c9:	89 d6                                           	mov    esi,edx
  6e81cb:	48 89 c7                                        	mov    rdi,rax
  6e81ce:	e8 a5 30 d6 ff                                  	call   44b278 <_ZNSolsEi@plt>
  6e81d3:	48 8d 85 80 fd ff ff                            	lea    rax,[rbp-0x280]
  6e81da:	48 89 c7                                        	mov    rdi,rax
  6e81dd:	e8 b6 3b d6 ff                                  	call   44bd98 <_ZNSt14basic_ofstreamIcSt11char_traitsIcEE5closeEv@plt>
  6e81e2:	eb 22                                           	jmp    6e8206 <_ZN12KSubWorldSetD1Ev@@Base+0x14f0>
  6e81e4:	89 d3                                           	mov    ebx,edx
  6e81e6:	49 89 c4                                        	mov    r12,rax
  6e81e9:	48 8d 85 80 fd ff ff                            	lea    rax,[rbp-0x280]
  6e81f0:	48 89 c7                                        	mov    rdi,rax
  6e81f3:	e8 d0 38 d6 ff                                  	call   44bac8 <_ZNSt14basic_ofstreamIcSt11char_traitsIcEED1Ev@plt>
  6e81f8:	4c 89 e0                                        	mov    rax,r12
  6e81fb:	48 63 d3                                        	movsxd rdx,ebx
  6e81fe:	48 89 c7                                        	mov    rdi,rax
  6e8201:	e8 22 36 d6 ff                                  	call   44b828 <_Unwind_Resume@plt>
  6e8206:	48 8d 85 80 fd ff ff                            	lea    rax,[rbp-0x280]
  6e820d:	48 89 c7                                        	mov    rdi,rax
  6e8210:	e8 b3 38 d6 ff                                  	call   44bac8 <_ZNSt14basic_ofstreamIcSt11char_traitsIcEED1Ev@plt>
  6e8215:	48 8b 05 ac 62 7a 01                            	mov    rax,QWORD PTR [rip+0x17a62ac]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e821c:	8b 50 1c                                        	mov    edx,DWORD PTR [rax+0x1c]
  6e821f:	8b 45 cc                                        	mov    eax,DWORD PTR [rbp-0x34]
  6e8222:	69 c0 38 04 00 00                               	imul   eax,eax,0x438
  6e8228:	01 c2                                           	add    edx,eax
  6e822a:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e8231:	89 90 0c 2d 00 00                               	mov    DWORD PTR [rax+0x2d0c],edx
  6e8237:	48 8b 05 aa 36 7a 01                            	mov    rax,QWORD PTR [rip+0x17a36aa]        # 1e8b8e8 <g_GlobalMissionArray@@Base-0x904678>
  6e823e:	48 89 c7                                        	mov    rdi,rax
  6e8241:	e8 d8 68 00 00                                  	call   6eeb1e <_ZN12KSubWorldSetD1Ev@@Base+0x7e08>
  6e8246:	e8 8d 2b d6 ff                                  	call   44add8 <clock@plt>
  6e824b:	2b 45 b4                                        	sub    eax,DWORD PTR [rbp-0x4c]
  6e824e:	89 45 88                                        	mov    DWORD PTR [rbp-0x78],eax
  6e8251:	48 8b 05 70 62 7a 01                            	mov    rax,QWORD PTR [rip+0x17a6270]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8258:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  6e825b:	83 e0 0f                                        	and    eax,0xf
  6e825e:	85 c0                                           	test   eax,eax
  6e8260:	75 63                                           	jne    6e82c5 <_ZN12KSubWorldSetD1Ev@@Base+0x15af>
  6e8262:	bf 00 00 00 00                                  	mov    edi,0x0
  6e8267:	e8 6c 37 d6 ff                                  	call   44b9d8 <time@plt>
  6e826c:	48 89 45 a8                                     	mov    QWORD PTR [rbp-0x58],rax
  6e8270:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6e8274:	89 c2                                           	mov    edx,eax
  6e8276:	48 8b 05 4b 62 7a 01                            	mov    rax,QWORD PTR [rip+0x17a624b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e827d:	89 50 24                                        	mov    DWORD PTR [rax+0x24],edx
  6e8280:	48 8d 45 a8                                     	lea    rax,[rbp-0x58]
  6e8284:	48 89 c7                                        	mov    rdi,rax
  6e8287:	e8 dc 35 d6 ff                                  	call   44b868 <localtime@plt>
  6e828c:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  6e8290:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6e8294:	44 8b 60 04                                     	mov    r12d,DWORD PTR [rax+0x4]
  6e8298:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6e829c:	8b 58 08                                        	mov    ebx,DWORD PTR [rax+0x8]
  6e829f:	e8 e2 71 67 00                                  	call   d5f486 <_ZN15KSystemTimeTaskD1Ev@@Base+0x52>
  6e82a4:	44 89 e2                                        	mov    edx,r12d
  6e82a7:	89 de                                           	mov    esi,ebx
  6e82a9:	48 89 c7                                        	mov    rdi,rax
  6e82ac:	e8 89 76 67 00                                  	call   d5f93a <_ZN15KSystemTimeTaskD1Ev@@Base+0x506>
  6e82b1:	e8 a4 53 68 00                                  	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  6e82b6:	48 8b 55 d0                                     	mov    rdx,QWORD PTR [rbp-0x30]
  6e82ba:	48 89 d6                                        	mov    rsi,rdx
  6e82bd:	48 89 c7                                        	mov    rdi,rax
  6e82c0:	e8 c5 69 68 00                                  	call   d6ec8a <_ZN12KEventCenterD1Ev@@Base+0x1722>
  6e82c5:	e8 0e 2b d6 ff                                  	call   44add8 <clock@plt>
  6e82ca:	2b 45 b4                                        	sub    eax,DWORD PTR [rbp-0x4c]
  6e82cd:	89 45 8c                                        	mov    DWORD PTR [rbp-0x74],eax
  6e82d0:	48 8b 05 69 4f 7a 01                            	mov    rax,QWORD PTR [rip+0x17a4f69]        # 1e8d240 <nActiveRegionCount@@Base-0x924060>
  6e82d7:	c7 00 00 00 00 00                               	mov    DWORD PTR [rax],0x0
  6e82dd:	c7 45 dc 00 00 00 00                            	mov    DWORD PTR [rbp-0x24],0x0
  6e82e4:	e9 ad 00 00 00                                  	jmp    6e8396 <_ZN12KSubWorldSetD1Ev@@Base+0x1680>
  6e82e9:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e82f0:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6e82f3:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6e82f6:	48 98                                           	cdqe
  6e82f8:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6e82ff:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6e8303:	48 89 c7                                        	mov    rdi,rax
  6e8306:	e8 57 14 ff ff                                  	call   6d9762 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf458>
  6e830b:	85 c0                                           	test   eax,eax
  6e830d:	0f 94 c0                                        	sete   al
  6e8310:	84 c0                                           	test   al,al
  6e8312:	74 7e                                           	je     6e8392 <_ZN12KSubWorldSetD1Ev@@Base+0x167c>
  6e8314:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e831b:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6e831e:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6e8321:	48 98                                           	cdqe
  6e8323:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6e832a:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6e832e:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  6e8331:	8d 90 00 00 ff ff                               	lea    edx,[rax-0x10000]
  6e8337:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e833e:	48 05 10 2d 00 00                               	add    rax,0x2d10
  6e8344:	89 d6                                           	mov    esi,edx
  6e8346:	48 89 c7                                        	mov    rdi,rax
  6e8349:	e8 40 8d 87 00                                  	call   f6108e <_ZN8KMemListD1Ev@@Base+0x44c>
  6e834e:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e8355:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6e8358:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6e835b:	48 98                                           	cdqe
  6e835d:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6e8364:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6e8368:	48 89 c7                                        	mov    rdi,rax
  6e836b:	e8 3c 54 ff ff                                  	call   6dd7ac <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x134a2>
  6e8370:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e8377:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6e837a:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6e837d:	48 98                                           	cdqe
  6e837f:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6e8386:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6e838a:	48 89 c7                                        	mov    rdi,rax
  6e838d:	e8 1a 08 ff ff                                  	call   6d8bac <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe8a2>
  6e8392:	83 45 dc 01                                     	add    DWORD PTR [rbp-0x24],0x1
  6e8396:	48 8b 05 b3 2e 7a 01                            	mov    rax,QWORD PTR [rip+0x17a2eb3]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6e839d:	8b 00                                           	mov    eax,DWORD PTR [rax]
  6e839f:	3b 45 dc                                        	cmp    eax,DWORD PTR [rbp-0x24]
  6e83a2:	0f 9f c0                                        	setg   al
  6e83a5:	84 c0                                           	test   al,al
  6e83a7:	0f 85 3c ff ff ff                               	jne    6e82e9 <_ZN12KSubWorldSetD1Ev@@Base+0x15d3>
  6e83ad:	48 8b 05 14 61 7a 01                            	mov    rax,QWORD PTR [rip+0x17a6114]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e83b4:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  6e83b7:	89 c6                                           	mov    esi,eax
  6e83b9:	48 8b 05 d8 12 7a 01                            	mov    rax,QWORD PTR [rip+0x17a12d8]        # 1e89698 <g_KSG_ExtPoint@@Base-0x10f4908>
  6e83c0:	48 89 c7                                        	mov    rdi,rax
  6e83c3:	e8 66 3f 1f 00                                  	call   8dc32e <_ZN12KSG_ExtPointD1Ev@@Base+0x582>
  6e83c8:	48 8b 05 f9 60 7a 01                            	mov    rax,QWORD PTR [rip+0x17a60f9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e83cf:	8b 40 24                                        	mov    eax,DWORD PTR [rax+0x24]
  6e83d2:	89 c6                                           	mov    esi,eax
  6e83d4:	48 8b 05 0d 46 7a 01                            	mov    rax,QWORD PTR [rip+0x17a460d]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6e83db:	48 89 c7                                        	mov    rdi,rax
  6e83de:	e8 21 21 36 00                                  	call   a4a504 <_ZN13KPlayerSqData9CreateInsEv@@Base+0x65d8>
  6e83e3:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e83ea:	48 89 c7                                        	mov    rdi,rax
  6e83ed:	e8 50 06 00 00                                  	call   6e8a42 <_ZN12KSubWorldSetD1Ev@@Base+0x1d2c>
  6e83f2:	e8 e1 29 d6 ff                                  	call   44add8 <clock@plt>
  6e83f7:	2b 45 b4                                        	sub    eax,DWORD PTR [rbp-0x4c]
  6e83fa:	89 45 90                                        	mov    DWORD PTR [rbp-0x70],eax
  6e83fd:	48 8b 05 c4 60 7a 01                            	mov    rax,QWORD PTR [rip+0x17a60c4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8404:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  6e8407:	83 e0 0f                                        	and    eax,0xf
  6e840a:	85 c0                                           	test   eax,eax
  6e840c:	75 13                                           	jne    6e8421 <_ZN12KSubWorldSetD1Ev@@Base+0x170b>
  6e840e:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e8415:	48 83 c0 18                                     	add    rax,0x18
  6e8419:	48 89 c7                                        	mov    rdi,rax
  6e841c:	e8 b9 3f 13 00                                  	call   81c3da <_ZN8KPiPCoreD1Ev@@Base+0xe5c4>
  6e8421:	48 8b 05 a0 60 7a 01                            	mov    rax,QWORD PTR [rip+0x17a60a0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8428:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  6e842b:	25 ff 3f 00 00                                  	and    eax,0x3fff
  6e8430:	85 c0                                           	test   eax,eax
  6e8432:	0f 85 a6 01 00 00                               	jne    6e85de <_ZN12KSubWorldSetD1Ev@@Base+0x18c8>
  6e8438:	48 8d 35 49 94 ce 00                            	lea    rsi,[rip+0xce9449]        # 13d1888 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfc28>
  6e843f:	bf 06 00 00 00                                  	mov    edi,0x6
  6e8444:	b8 00 00 00 00                                  	mov    eax,0x0
  6e8449:	e8 4e 7e 87 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e844e:	c7 45 e0 00 00 00 00                            	mov    DWORD PTR [rbp-0x20],0x0
  6e8455:	c7 45 e4 00 00 00 00                            	mov    DWORD PTR [rbp-0x1c],0x0
  6e845c:	e9 c1 00 00 00                                  	jmp    6e8522 <_ZN12KSubWorldSetD1Ev@@Base+0x180c>
  6e8461:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e8468:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6e846b:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6e846e:	48 98                                           	cdqe
  6e8470:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6e8477:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6e847b:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  6e847e:	83 f8 ff                                        	cmp    eax,0xffffffff
  6e8481:	0f 84 96 00 00 00                               	je     6e851d <_ZN12KSubWorldSetD1Ev@@Base+0x1807>
  6e8487:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e848e:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6e8491:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6e8494:	48 98                                           	cdqe
  6e8496:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6e849d:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6e84a1:	48 89 c7                                        	mov    rdi,rax
  6e84a4:	e8 5d 0c ff ff                                  	call   6d9106 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xedfc>
  6e84a9:	89 45 e8                                        	mov    DWORD PTR [rbp-0x18],eax
  6e84ac:	83 7d e8 00                                     	cmp    DWORD PTR [rbp-0x18],0x0
  6e84b0:	74 6c                                           	je     6e851e <_ZN12KSubWorldSetD1Ev@@Base+0x1808>
  6e84b2:	8b 45 e8                                        	mov    eax,DWORD PTR [rbp-0x18]
  6e84b5:	01 45 e0                                        	add    DWORD PTR [rbp-0x20],eax
  6e84b8:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e84bf:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6e84c2:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6e84c5:	48 98                                           	cdqe
  6e84c7:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6e84ce:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6e84d2:	48 89 c7                                        	mov    rdi,rax
  6e84d5:	e8 1e 3c d6 ff                                  	call   44c0f8 <_ZNKSs5c_strEv@plt>
  6e84da:	48 89 c2                                        	mov    rdx,rax
  6e84dd:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e84e4:	48 8b 08                                        	mov    rcx,QWORD PTR [rax]
  6e84e7:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6e84ea:	48 98                                           	cdqe
  6e84ec:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6e84f3:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  6e84f7:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  6e84fa:	8b 4d e8                                        	mov    ecx,DWORD PTR [rbp-0x18]
  6e84fd:	41 89 c8                                        	mov    r8d,ecx
  6e8500:	48 89 d1                                        	mov    rcx,rdx
  6e8503:	89 c2                                           	mov    edx,eax
  6e8505:	48 8d 35 9e 93 ce 00                            	lea    rsi,[rip+0xce939e]        # 13d18aa <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfc4a>
  6e850c:	bf 06 00 00 00                                  	mov    edi,0x6
  6e8511:	b8 00 00 00 00                                  	mov    eax,0x0
  6e8516:	e8 81 7d 87 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e851b:	eb 01                                           	jmp    6e851e <_ZN12KSubWorldSetD1Ev@@Base+0x1808>
  6e851d:	90                                              	nop
  6e851e:	83 45 e4 01                                     	add    DWORD PTR [rbp-0x1c],0x1
  6e8522:	48 8b 05 27 2d 7a 01                            	mov    rax,QWORD PTR [rip+0x17a2d27]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6e8529:	8b 00                                           	mov    eax,DWORD PTR [rax]
  6e852b:	3b 45 e4                                        	cmp    eax,DWORD PTR [rbp-0x1c]
  6e852e:	0f 9f c0                                        	setg   al
  6e8531:	84 c0                                           	test   al,al
  6e8533:	0f 85 28 ff ff ff                               	jne    6e8461 <_ZN12KSubWorldSetD1Ev@@Base+0x174b>
  6e8539:	8b 45 e0                                        	mov    eax,DWORD PTR [rbp-0x20]
  6e853c:	89 c2                                           	mov    edx,eax
  6e853e:	48 8d 35 73 93 ce 00                            	lea    rsi,[rip+0xce9373]        # 13d18b8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfc58>
  6e8545:	bf 06 00 00 00                                  	mov    edi,0x6
  6e854a:	b8 00 00 00 00                                  	mov    eax,0x0
  6e854f:	e8 48 7d 87 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e8554:	48 8b 05 6d 5f 7a 01                            	mov    rax,QWORD PTR [rip+0x17a5f6d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e855b:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6e8562:	48 89 c7                                        	mov    rdi,rax
  6e8565:	e8 c4 cd de ff                                  	call   4d532e <_ZN9KBlueBossD1Ev@@Base+0x848>
  6e856a:	89 c2                                           	mov    edx,eax
  6e856c:	48 8d 35 75 93 ce 00                            	lea    rsi,[rip+0xce9375]        # 13d18e8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfc88>
  6e8573:	bf 06 00 00 00                                  	mov    edi,0x6
  6e8578:	b8 00 00 00 00                                  	mov    eax,0x0
  6e857d:	e8 1a 7d 87 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e8582:	48 8b 05 3f 5f 7a 01                            	mov    rax,QWORD PTR [rip+0x17a5f3f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8589:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6e8590:	48 89 c7                                        	mov    rdi,rax
  6e8593:	e8 e4 cc de ff                                  	call   4d527c <_ZN9KBlueBossD1Ev@@Base+0x796>
  6e8598:	89 c2                                           	mov    edx,eax
  6e859a:	48 8d 35 77 93 ce 00                            	lea    rsi,[rip+0xce9377]        # 13d1918 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfcb8>
  6e85a1:	bf 06 00 00 00                                  	mov    edi,0x6
  6e85a6:	b8 00 00 00 00                                  	mov    eax,0x0
  6e85ab:	e8 ec 7c 87 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e85b0:	48 8b 05 11 5f 7a 01                            	mov    rax,QWORD PTR [rip+0x17a5f11]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e85b7:	48 8b 80 f8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9f8]
  6e85be:	48 89 c7                                        	mov    rdi,rax
  6e85c1:	e8 e8 65 00 00                                  	call   6eebae <_ZN12KSubWorldSetD1Ev@@Base+0x7e98>
  6e85c6:	89 c2                                           	mov    edx,eax
  6e85c8:	48 8d 35 71 93 ce 00                            	lea    rsi,[rip+0xce9371]        # 13d1940 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfce0>
  6e85cf:	bf 06 00 00 00                                  	mov    edi,0x6
  6e85d4:	b8 00 00 00 00                                  	mov    eax,0x0
  6e85d9:	e8 be 7c 87 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e85de:	e8 f5 27 d6 ff                                  	call   44add8 <clock@plt>
  6e85e3:	2b 45 b4                                        	sub    eax,DWORD PTR [rbp-0x4c]
  6e85e6:	89 45 94                                        	mov    DWORD PTR [rbp-0x6c],eax
  6e85e9:	48 8b 05 d8 5e 7a 01                            	mov    rax,QWORD PTR [rip+0x17a5ed8]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e85f0:	48 8d b8 00 aa 12 00                            	lea    rdi,[rax+0x12aa00]
  6e85f7:	e8 0a 56 09 00                                  	call   77dc06 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x4e032>
  6e85fc:	e8 d7 27 d6 ff                                  	call   44add8 <clock@plt>
  6e8601:	2b 45 b4                                        	sub    eax,DWORD PTR [rbp-0x4c]
  6e8604:	89 45 98                                        	mov    DWORD PTR [rbp-0x68],eax
  6e8607:	48 8b 05 ba 5e 7a 01                            	mov    rax,QWORD PTR [rip+0x17a5eba]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e860e:	48 8d b8 48 2d 17 00                            	lea    rdi,[rax+0x172d48]
  6e8615:	e8 a6 20 33 00                                  	call   a1a6c0 <_ZN9KChatCtrlD1Ev@@Base+0x33ee4>
  6e861a:	48 8b 05 a7 5e 7a 01                            	mov    rax,QWORD PTR [rip+0x17a5ea7]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8621:	48 8d b8 b0 2d 17 00                            	lea    rdi,[rax+0x172db0]
  6e8628:	e8 c3 4d 34 00                                  	call   a2d3f0 <_ZN9KChatCtrlD1Ev@@Base+0x46c14>
  6e862d:	48 8b 05 94 5e 7a 01                            	mov    rax,QWORD PTR [rip+0x17a5e94]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8634:	48 8d b8 e8 2d 17 00                            	lea    rdi,[rax+0x172de8]
  6e863b:	e8 ea 06 39 00                                  	call   a78d2a <_ZN16KPlayerTitleData9CreateInsEv@@Base+0x21674>
  6e8640:	e8 93 27 d6 ff                                  	call   44add8 <clock@plt>
  6e8645:	2b 45 b4                                        	sub    eax,DWORD PTR [rbp-0x4c]
  6e8648:	89 45 9c                                        	mov    DWORD PTR [rbp-0x64],eax
  6e864b:	48 8b 05 7e 37 7a 01                            	mov    rax,QWORD PTR [rip+0x17a377e]        # 1e8bdd0 <g_GestConventionRank@@Base-0x199b430>
  6e8652:	48 89 c7                                        	mov    rdi,rax
  6e8655:	e8 14 91 40 00                                  	call   af176e <_ZN15KGestConventionD1Ev@@Base+0x8648>
  6e865a:	e8 79 27 d6 ff                                  	call   44add8 <clock@plt>
  6e865f:	2b 45 b4                                        	sub    eax,DWORD PTR [rbp-0x4c]
  6e8662:	89 45 a0                                        	mov    DWORD PTR [rbp-0x60],eax
  6e8665:	e8 6e 27 d6 ff                                  	call   44add8 <clock@plt>
  6e866a:	89 45 bc                                        	mov    DWORD PTR [rbp-0x44],eax
  6e866d:	8b 45 b4                                        	mov    eax,DWORD PTR [rbp-0x4c]
  6e8670:	8b 55 bc                                        	mov    edx,DWORD PTR [rbp-0x44]
  6e8673:	89 d1                                           	mov    ecx,edx
  6e8675:	29 c1                                           	sub    ecx,eax
  6e8677:	89 c8                                           	mov    eax,ecx
  6e8679:	3d 40 42 0f 00                                  	cmp    eax,0xf4240
  6e867e:	0f 86 b3 00 00 00                               	jbe    6e8737 <_ZN12KSubWorldSetD1Ev@@Base+0x1a21>
  6e8684:	c7 45 ec 08 00 00 00                            	mov    DWORD PTR [rbp-0x14],0x8
  6e868b:	eb 25                                           	jmp    6e86b2 <_ZN12KSubWorldSetD1Ev@@Base+0x199c>
  6e868d:	8b 4d ec                                        	mov    ecx,DWORD PTR [rbp-0x14]
  6e8690:	8b 45 ec                                        	mov    eax,DWORD PTR [rbp-0x14]
  6e8693:	48 98                                           	cdqe
  6e8695:	8b 54 85 80                                     	mov    edx,DWORD PTR [rbp+rax*4-0x80]
  6e8699:	8b 45 ec                                        	mov    eax,DWORD PTR [rbp-0x14]
  6e869c:	83 e8 01                                        	sub    eax,0x1
  6e869f:	48 98                                           	cdqe
  6e86a1:	8b 44 85 80                                     	mov    eax,DWORD PTR [rbp+rax*4-0x80]
  6e86a5:	29 c2                                           	sub    edx,eax
  6e86a7:	48 63 c1                                        	movsxd rax,ecx
  6e86aa:	89 54 85 80                                     	mov    DWORD PTR [rbp+rax*4-0x80],edx
  6e86ae:	83 6d ec 01                                     	sub    DWORD PTR [rbp-0x14],0x1
  6e86b2:	83 7d ec 00                                     	cmp    DWORD PTR [rbp-0x14],0x0
  6e86b6:	0f 9f c0                                        	setg   al
  6e86b9:	84 c0                                           	test   al,al
  6e86bb:	75 d0                                           	jne    6e868d <_ZN12KSubWorldSetD1Ev@@Base+0x1977>
  6e86bd:	44 8b 55 a0                                     	mov    r10d,DWORD PTR [rbp-0x60]
  6e86c1:	44 8b 4d 9c                                     	mov    r9d,DWORD PTR [rbp-0x64]
  6e86c5:	44 8b 45 98                                     	mov    r8d,DWORD PTR [rbp-0x68]
  6e86c9:	8b 7d 94                                        	mov    edi,DWORD PTR [rbp-0x6c]
  6e86cc:	8b 75 90                                        	mov    esi,DWORD PTR [rbp-0x70]
  6e86cf:	8b 5d 8c                                        	mov    ebx,DWORD PTR [rbp-0x74]
  6e86d2:	8b 4d 88                                        	mov    ecx,DWORD PTR [rbp-0x78]
  6e86d5:	8b 55 84                                        	mov    edx,DWORD PTR [rbp-0x7c]
  6e86d8:	44 8b 5d 80                                     	mov    r11d,DWORD PTR [rbp-0x80]
  6e86dc:	8b 45 b4                                        	mov    eax,DWORD PTR [rbp-0x4c]
  6e86df:	44 8b 65 bc                                     	mov    r12d,DWORD PTR [rbp-0x44]
  6e86e3:	41 29 c4                                        	sub    r12d,eax
  6e86e6:	48 8b 05 db 5d 7a 01                            	mov    rax,QWORD PTR [rip+0x17a5ddb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e86ed:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  6e86f0:	44 89 54 24 38                                  	mov    DWORD PTR [rsp+0x38],r10d
  6e86f5:	44 89 4c 24 30                                  	mov    DWORD PTR [rsp+0x30],r9d
  6e86fa:	44 89 44 24 28                                  	mov    DWORD PTR [rsp+0x28],r8d
  6e86ff:	89 7c 24 20                                     	mov    DWORD PTR [rsp+0x20],edi
  6e8703:	89 74 24 18                                     	mov    DWORD PTR [rsp+0x18],esi
  6e8707:	89 5c 24 10                                     	mov    DWORD PTR [rsp+0x10],ebx
  6e870b:	89 4c 24 08                                     	mov    DWORD PTR [rsp+0x8],ecx
  6e870f:	89 14 24                                        	mov    DWORD PTR [rsp],edx
  6e8712:	45 89 d9                                        	mov    r9d,r11d
  6e8715:	45 89 e0                                        	mov    r8d,r12d
  6e8718:	48 8d 0d 46 92 ce 00                            	lea    rcx,[rip+0xce9246]        # 13d1965 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfd05>
  6e871f:	89 c2                                           	mov    edx,eax
  6e8721:	48 8d 35 58 92 ce 00                            	lea    rsi,[rip+0xce9258]        # 13d1980 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfd20>
  6e8728:	bf 04 00 00 00                                  	mov    edi,0x4
  6e872d:	b8 00 00 00 00                                  	mov    eax,0x0
  6e8732:	e8 65 7b 87 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e8737:	48 81 c4 c0 02 00 00                            	add    rsp,0x2c0
  6e873e:	5b                                              	pop    rbx
  6e873f:	41 5c                                           	pop    r12
  6e8741:	c9                                              	leave
  6e8742:	c3                                              	ret
