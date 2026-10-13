
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064f168 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4648>:
  64f168:	55                   	push   rbp
  64f169:	48 89 e5             	mov    rbp,rsp
  64f16c:	48 81 ec d0 00 00 00 	sub    rsp,0xd0
  64f173:	48 89 bd 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdi
  64f17a:	89 b5 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],esi
  64f180:	48 89 95 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rdx
  64f187:	48 89 8d 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rcx
  64f18e:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  64f195:	ba 80 00 00 00       	mov    edx,0x80
  64f19a:	be 00 00 00 00       	mov    esi,0x0
  64f19f:	48 89 c7             	mov    rdi,rax
  64f1a2:	e8 c1 c0 df ff       	call   44b268 <memset@plt>
  64f1a7:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  64f1ae:	48 89 c7             	mov    rdi,rax
  64f1b1:	e8 22 c2 df ff       	call   44b3d8 <strlen@plt>
  64f1b6:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  64f1b9:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  64f1c0:	48 89 c7             	mov    rdi,rax
  64f1c3:	e8 10 c2 df ff       	call   44b3d8 <strlen@plt>
  64f1c8:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  64f1cb:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  64f1ce:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  64f1d1:	8d 04 02             	lea    eax,[rdx+rax*1]
  64f1d4:	83 c0 0e             	add    eax,0xe
  64f1d7:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  64f1da:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  64f1e1:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  64f1e5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64f1e9:	48 83 c0 0a          	add    rax,0xa
  64f1ed:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  64f1f1:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  64f1f8:	48 89 c7             	mov    rdi,rax
  64f1fb:	e8 d8 c1 df ff       	call   44b3d8 <strlen@plt>
  64f200:	48 83 c0 02          	add    rax,0x2
  64f204:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  64f208:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  64f20c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64f210:	c6 00 23             	mov    BYTE PTR [rax],0x23
  64f213:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64f217:	c6 40 05 05          	mov    BYTE PTR [rax+0x5],0x5
  64f21b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64f21f:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  64f225:	89 50 06             	mov    DWORD PTR [rax+0x6],edx
  64f228:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  64f22b:	83 e8 01             	sub    eax,0x1
  64f22e:	89 c2                	mov    edx,eax
  64f230:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64f234:	89 50 01             	mov    DWORD PTR [rax+0x1],edx
  64f237:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  64f23e:	48 89 c7             	mov    rdi,rax
  64f241:	e8 92 c1 df ff       	call   44b3d8 <strlen@plt>
  64f246:	89 c2                	mov    edx,eax
  64f248:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64f24c:	88 10                	mov    BYTE PTR [rax],dl
  64f24e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64f252:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  64f255:	0f b6 c0             	movzx  eax,al
  64f258:	83 c0 01             	add    eax,0x1
  64f25b:	48 63 d0             	movsxd rdx,eax
  64f25e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64f262:	48 8d 48 01          	lea    rcx,[rax+0x1]
  64f266:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  64f26d:	48 89 c6             	mov    rsi,rax
  64f270:	48 89 cf             	mov    rdi,rcx
  64f273:	e8 50 cd df ff       	call   44bfc8 <memcpy@plt>
  64f278:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  64f27f:	48 89 c7             	mov    rdi,rax
  64f282:	e8 51 c1 df ff       	call   44b3d8 <strlen@plt>
  64f287:	89 c2                	mov    edx,eax
  64f289:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64f28d:	88 10                	mov    BYTE PTR [rax],dl
  64f28f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64f293:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  64f296:	0f b6 c0             	movzx  eax,al
  64f299:	83 c0 01             	add    eax,0x1
  64f29c:	48 63 d0             	movsxd rdx,eax
  64f29f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64f2a3:	48 8d 48 01          	lea    rcx,[rax+0x1]
  64f2a7:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  64f2ae:	48 89 c6             	mov    rsi,rax
  64f2b1:	48 89 cf             	mov    rdi,rcx
  64f2b4:	e8 0f cd df ff       	call   44bfc8 <memcpy@plt>
  64f2b9:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  64f2bc:	48 63 d0             	movsxd rdx,eax
  64f2bf:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  64f2c6:	48 89 c6             	mov    rsi,rax
  64f2c9:	48 8b 05 a8 c6 83 01 	mov    rax,QWORD PTR [rip+0x183c6a8]        # 1e8b978 <g_NewProtocolProcess@@Base-0x7bd128>
  64f2d0:	48 89 c7             	mov    rdi,rax
  64f2d3:	e8 9c bb 00 00       	call   65ae74 <_ZN19KNewProtocolProcess18P_ProcessGMExecuteEPFbPKviEjjiPhi@@Base+0x7f0>
  64f2d8:	c9                   	leave
  64f2d9:	c3                   	ret
