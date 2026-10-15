
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000048efd2 <_ZN6KMutexD1Ev@@Base+0x338c6>:
  48efd2:	55                   	push   rbp
  48efd3:	48 89 e5             	mov    rbp,rsp
  48efd6:	48 83 ec 50          	sub    rsp,0x50
  48efda:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  48efde:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  48efe2:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  48efe6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  48efea:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  48efed:	88 45 d7             	mov    BYTE PTR [rbp-0x29],al
  48eff0:	80 7d d7 1e          	cmp    BYTE PTR [rbp-0x29],0x1e
  48eff4:	77 1c                	ja     48f012 <_ZN6KMutexD1Ev@@Base+0x33906>
  48eff6:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  48effa:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  48effe:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f002:	48 89 ce             	mov    rsi,rcx
  48f005:	48 89 c7             	mov    rdi,rax
  48f008:	e8 6d 02 00 00       	call   48f27a <_ZN6KMutexD1Ev@@Base+0x33b6e>
  48f00d:	e9 65 02 00 00       	jmp    48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f012:	80 7d d7 25          	cmp    BYTE PTR [rbp-0x29],0x25
  48f016:	75 6b                	jne    48f083 <_ZN6KMutexD1Ev@@Base+0x33977>
  48f018:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  48f01c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  48f020:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  48f024:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  48f027:	3d 28 2a 00 00       	cmp    eax,0x2a28
  48f02c:	0f 85 3e 02 00 00    	jne    48f270 <_ZN6KMutexD1Ev@@Base+0x33b64>
  48f032:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f036:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  48f03a:	48 85 c0             	test   rax,rax
  48f03d:	0f 84 30 02 00 00    	je     48f273 <_ZN6KMutexD1Ev@@Base+0x33b67>
  48f043:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  48f047:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  48f04a:	89 c0                	mov    eax,eax
  48f04c:	48 83 c0 0a          	add    rax,0xa
  48f050:	48 3b 45 b8          	cmp    rax,QWORD PTR [rbp-0x48]
  48f054:	0f 85 1c 02 00 00    	jne    48f276 <_ZN6KMutexD1Ev@@Base+0x33b6a>
  48f05a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  48f05e:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  48f061:	89 c2                	mov    edx,eax
  48f063:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  48f067:	48 8d 48 0a          	lea    rcx,[rax+0xa]
  48f06b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f06f:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  48f073:	48 89 ce             	mov    rsi,rcx
  48f076:	48 89 c7             	mov    rdi,rax
  48f079:	e8 66 d8 1e 00       	call   67c8e4 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x1732>
  48f07e:	e9 f4 01 00 00       	jmp    48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f083:	80 7d d7 22          	cmp    BYTE PTR [rbp-0x29],0x22
  48f087:	0f 85 51 01 00 00    	jne    48f1de <_ZN6KMutexD1Ev@@Base+0x33ad2>
  48f08d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  48f091:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  48f095:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  48f099:	8b 40 05             	mov    eax,DWORD PTR [rax+0x5]
  48f09c:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  48f09f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  48f0a3:	0f b6 40 0a          	movzx  eax,BYTE PTR [rax+0xa]
  48f0a7:	0f be c0             	movsx  eax,al
  48f0aa:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  48f0ad:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  48f0b1:	0f 8e e4 00 00 00    	jle    48f19b <_ZN6KMutexD1Ev@@Base+0x33a8f>
  48f0b7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f0bb:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  48f0bf:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  48f0c2:	89 d1                	mov    ecx,edx
  48f0c4:	ba 38 ba 35 01       	mov    edx,0x135ba38
  48f0c9:	be 00 00 00 00       	mov    esi,0x0
  48f0ce:	48 89 c7             	mov    rdi,rax
  48f0d1:	b8 00 00 00 00       	mov    eax,0x0
  48f0d6:	e8 01 e8 1e 00       	call   67d8dc <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x272a>
  48f0db:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f0df:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  48f0e3:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  48f0e6:	ba 00 00 00 00       	mov    edx,0x0
  48f0eb:	89 ce                	mov    esi,ecx
  48f0ed:	48 89 c7             	mov    rdi,rax
  48f0f0:	e8 c9 d5 1e 00       	call   67c6be <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x150c>
  48f0f5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f0f9:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  48f0fd:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  48f100:	89 d6                	mov    esi,edx
  48f102:	48 89 c7             	mov    rdi,rax
  48f105:	e8 64 e5 1e 00       	call   67d66e <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x24bc>
  48f10a:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  48f10d:	8b 05 f5 c7 ac 01    	mov    eax,DWORD PTR [rip+0x1acc7f5]        # 1f5b908 <_ZTVN10__cxxabiv120__si_class_type_infoE@CXXABI_1.3+0x8e8>
  48f113:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  48f116:	76 1b                	jbe    48f133 <_ZN6KMutexD1Ev@@Base+0x33a27>
  48f118:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  48f11b:	89 c6                	mov    esi,eax
  48f11d:	bf 00 58 f6 01       	mov    edi,0x1f65800
  48f122:	e8 a3 ca 00 00       	call   49bbca <_ZN6KMutexD1Ev@@Base+0x404be>
  48f127:	83 f8 01             	cmp    eax,0x1
  48f12a:	75 07                	jne    48f133 <_ZN6KMutexD1Ev@@Base+0x33a27>
  48f12c:	b8 01 00 00 00       	mov    eax,0x1
  48f131:	eb 05                	jmp    48f138 <_ZN6KMutexD1Ev@@Base+0x33a2c>
  48f133:	b8 00 00 00 00       	mov    eax,0x0
  48f138:	84 c0                	test   al,al
  48f13a:	74 16                	je     48f152 <_ZN6KMutexD1Ev@@Base+0x33a46>
  48f13c:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  48f13f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f143:	89 d6                	mov    esi,edx
  48f145:	48 89 c7             	mov    rdi,rax
  48f148:	e8 ad 01 00 00       	call   48f2fa <_ZN6KMutexD1Ev@@Base+0x33bee>
  48f14d:	e9 25 01 00 00       	jmp    48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f152:	8b 05 b0 c7 ac 01    	mov    eax,DWORD PTR [rip+0x1acc7b0]        # 1f5b908 <_ZTVN10__cxxabiv120__si_class_type_infoE@CXXABI_1.3+0x8e8>
  48f158:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  48f15b:	76 1b                	jbe    48f178 <_ZN6KMutexD1Ev@@Base+0x33a6c>
  48f15d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  48f160:	89 c6                	mov    esi,eax
  48f162:	bf 00 58 f6 01       	mov    edi,0x1f65800
  48f167:	e8 5e ca 00 00       	call   49bbca <_ZN6KMutexD1Ev@@Base+0x404be>
  48f16c:	83 f8 02             	cmp    eax,0x2
  48f16f:	75 07                	jne    48f178 <_ZN6KMutexD1Ev@@Base+0x33a6c>
  48f171:	b8 01 00 00 00       	mov    eax,0x1
  48f176:	eb 05                	jmp    48f17d <_ZN6KMutexD1Ev@@Base+0x33a71>
  48f178:	b8 00 00 00 00       	mov    eax,0x0
  48f17d:	84 c0                	test   al,al
  48f17f:	0f 84 f2 00 00 00    	je     48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f185:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  48f188:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f18c:	89 d6                	mov    esi,edx
  48f18e:	48 89 c7             	mov    rdi,rax
  48f191:	e8 00 03 00 00       	call   48f496 <_ZN6KMutexD1Ev@@Base+0x33d8a>
  48f196:	e9 dc 00 00 00       	jmp    48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f19b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f19f:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  48f1a3:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  48f1a6:	89 d1                	mov    ecx,edx
  48f1a8:	ba 60 ba 35 01       	mov    edx,0x135ba60
  48f1ad:	be 01 00 00 00       	mov    esi,0x1
  48f1b2:	48 89 c7             	mov    rdi,rax
  48f1b5:	b8 00 00 00 00       	mov    eax,0x0
  48f1ba:	e8 1d e7 1e 00       	call   67d8dc <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x272a>
  48f1bf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f1c3:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  48f1c7:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  48f1ca:	ba 00 00 00 00       	mov    edx,0x0
  48f1cf:	89 ce                	mov    esi,ecx
  48f1d1:	48 89 c7             	mov    rdi,rax
  48f1d4:	e8 e5 d4 1e 00       	call   67c6be <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x150c>
  48f1d9:	e9 99 00 00 00       	jmp    48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f1de:	80 7d d7 c8          	cmp    BYTE PTR [rbp-0x29],0xc8
  48f1e2:	75 38                	jne    48f21c <_ZN6KMutexD1Ev@@Base+0x33b10>
  48f1e4:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  48f1e8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f1ec:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  48f1f0:	b9 00 00 00 00       	mov    ecx,0x0
  48f1f5:	be 3f 00 00 00       	mov    esi,0x3f
  48f1fa:	48 89 c7             	mov    rdi,rax
  48f1fd:	e8 14 78 1e 00       	call   676a16 <_ZN16iCoreServerShellD1Ev@@Base+0x2cf6>
  48f202:	85 c0                	test   eax,eax
  48f204:	0f 94 c0             	sete   al
  48f207:	84 c0                	test   al,al
  48f209:	74 6c                	je     48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f20b:	be 00 00 00 00       	mov    esi,0x0
  48f210:	bf 00 b9 f5 01       	mov    edi,0x1f5b900
  48f215:	e8 1c 67 fc ff       	call   455936 <_ZNSaIcED1Ev@plt+0x965e>
  48f21a:	eb 5b                	jmp    48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f21c:	80 7d d7 20          	cmp    BYTE PTR [rbp-0x29],0x20
  48f220:	74 27                	je     48f249 <_ZN6KMutexD1Ev@@Base+0x33b3d>
  48f222:	0f b6 55 d7          	movzx  edx,BYTE PTR [rbp-0x29]
  48f226:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48f22a:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  48f22e:	89 d1                	mov    ecx,edx
  48f230:	ba 88 ba 35 01       	mov    edx,0x135ba88
  48f235:	be 01 00 00 00       	mov    esi,0x1
  48f23a:	48 89 c7             	mov    rdi,rax
  48f23d:	b8 00 00 00 00       	mov    eax,0x0
  48f242:	e8 95 e6 1e 00       	call   67d8dc <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x272a>
  48f247:	eb 2e                	jmp    48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f249:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  48f24d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  48f251:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  48f255:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  48f258:	89 c2                	mov    edx,eax
  48f25a:	be b0 ba 35 01       	mov    esi,0x135bab0
  48f25f:	bf 06 00 00 00       	mov    edi,0x6
  48f264:	b8 00 00 00 00       	mov    eax,0x0
  48f269:	e8 2e 10 ad 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  48f26e:	eb 07                	jmp    48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f270:	90                   	nop
  48f271:	eb 04                	jmp    48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f273:	90                   	nop
  48f274:	eb 01                	jmp    48f277 <_ZN6KMutexD1Ev@@Base+0x33b6b>
  48f276:	90                   	nop
  48f277:	c9                   	leave
  48f278:	c3                   	ret
