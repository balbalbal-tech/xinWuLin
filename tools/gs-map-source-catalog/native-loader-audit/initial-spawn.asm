
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006dc0ac:
  6dc0ac:	55                   	push   rbp
  6dc0ad:	48 89 e5             	mov    rbp,rsp
  6dc0b0:	53                   	push   rbx
  6dc0b1:	48 81 ec 08 01 00 00 	sub    rsp,0x108
  6dc0b8:	48 89 bd f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdi
  6dc0bf:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6dc0c6:	e9 29 03 00 00       	jmp    6dc3f4
  6dc0cb:	c7 45 dc ff ff ff ff 	mov    DWORD PTR [rbp-0x24],0xffffffff
  6dc0d2:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  6dc0d9:	eb 7a                	jmp    6dc155
  6dc0db:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc0e2:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc0e9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6dc0ec:	48 63 d0             	movsxd rdx,eax
  6dc0ef:	48 89 d0             	mov    rax,rdx
  6dc0f2:	48 c1 e0 02          	shl    rax,0x2
  6dc0f6:	48 01 d0             	add    rax,rdx
  6dc0f9:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc100:	00 
  6dc101:	48 01 d0             	add    rax,rdx
  6dc104:	48 c1 e0 03          	shl    rax,0x3
  6dc108:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc10c:	48 8d 48 20          	lea    rcx,[rax+0x20]
  6dc110:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc117:	48 8b 98 e0 0a 00 00 	mov    rbx,QWORD PTR [rax+0xae0]
  6dc11e:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6dc121:	48 63 d0             	movsxd rdx,eax
  6dc124:	48 89 d0             	mov    rax,rdx
  6dc127:	48 c1 e0 02          	shl    rax,0x2
  6dc12b:	48 01 d0             	add    rax,rdx
  6dc12e:	48 01 c0             	add    rax,rax
  6dc131:	48 01 d0             	add    rax,rdx
  6dc134:	48 c1 e0 02          	shl    rax,0x2
  6dc138:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6dc13c:	48 89 ce             	mov    rsi,rcx
  6dc13f:	48 89 c7             	mov    rdi,rax
  6dc142:	e8 d1 fa d6 ff       	call   44bc18
  6dc147:	85 c0                	test   eax,eax
  6dc149:	75 06                	jne    6dc151
  6dc14b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6dc14e:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6dc151:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  6dc155:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc15c:	8b 80 d8 0a 00 00    	mov    eax,DWORD PTR [rax+0xad8]
  6dc162:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6dc165:	0f 9f c0             	setg   al
  6dc168:	84 c0                	test   al,al
  6dc16a:	0f 85 6b ff ff ff    	jne    6dc0db
  6dc170:	83 7d dc ff          	cmp    DWORD PTR [rbp-0x24],0xffffffff
  6dc174:	0f 84 75 02 00 00    	je     6dc3ef
  6dc17a:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc181:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc188:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dc18b:	48 63 d0             	movsxd rdx,eax
  6dc18e:	48 89 d0             	mov    rax,rdx
  6dc191:	48 c1 e0 02          	shl    rax,0x2
  6dc195:	48 01 d0             	add    rax,rdx
  6dc198:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc19f:	00 
  6dc1a0:	48 01 d0             	add    rax,rdx
  6dc1a3:	48 c1 e0 03          	shl    rax,0x3
  6dc1a7:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc1ab:	48 8d 50 20          	lea    rdx,[rax+0x20]
  6dc1af:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6dc1b6:	48 83 c0 20          	add    rax,0x20
  6dc1ba:	48 89 d6             	mov    rsi,rdx
  6dc1bd:	48 89 c7             	mov    rdi,rax
  6dc1c0:	e8 23 f2 d6 ff       	call   44b3e8
  6dc1c5:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc1cc:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc1d3:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dc1d6:	48 63 d0             	movsxd rdx,eax
  6dc1d9:	48 89 d0             	mov    rax,rdx
  6dc1dc:	48 c1 e0 02          	shl    rax,0x2
  6dc1e0:	48 01 d0             	add    rax,rdx
  6dc1e3:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc1ea:	00 
  6dc1eb:	48 01 d0             	add    rax,rdx
  6dc1ee:	48 c1 e0 03          	shl    rax,0x3
  6dc1f2:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc1f6:	48 89 c2             	mov    rdx,rax
  6dc1f9:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6dc200:	48 89 d6             	mov    rsi,rdx
  6dc203:	48 89 c7             	mov    rdi,rax
  6dc206:	e8 dd f1 d6 ff       	call   44b3e8
  6dc20b:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc212:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc219:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dc21c:	48 63 d0             	movsxd rdx,eax
  6dc21f:	48 89 d0             	mov    rax,rdx
  6dc222:	48 c1 e0 02          	shl    rax,0x2
  6dc226:	48 01 d0             	add    rax,rdx
  6dc229:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc230:	00 
  6dc231:	48 01 d0             	add    rax,rdx
  6dc234:	48 c1 e0 03          	shl    rax,0x3
  6dc238:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc23c:	0f b6 40 40          	movzx  eax,BYTE PTR [rax+0x40]
  6dc240:	88 85 48 ff ff ff    	mov    BYTE PTR [rbp-0xb8],al
  6dc246:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc24d:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc254:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dc257:	48 63 d0             	movsxd rdx,eax
  6dc25a:	48 89 d0             	mov    rax,rdx
  6dc25d:	48 c1 e0 02          	shl    rax,0x2
  6dc261:	48 01 d0             	add    rax,rdx
  6dc264:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc26b:	00 
  6dc26c:	48 01 d0             	add    rax,rdx
  6dc26f:	48 c1 e0 03          	shl    rax,0x3
  6dc273:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc277:	0f b7 40 42          	movzx  eax,WORD PTR [rax+0x42]
  6dc27b:	66 89 85 4a ff ff ff 	mov    WORD PTR [rbp-0xb6],ax
  6dc282:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc289:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc290:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dc293:	48 63 d0             	movsxd rdx,eax
  6dc296:	48 89 d0             	mov    rax,rdx
  6dc299:	48 c1 e0 02          	shl    rax,0x2
  6dc29d:	48 01 d0             	add    rax,rdx
  6dc2a0:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc2a7:	00 
  6dc2a8:	48 01 d0             	add    rax,rdx
  6dc2ab:	48 c1 e0 03          	shl    rax,0x3
  6dc2af:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc2b3:	0f b7 40 46          	movzx  eax,WORD PTR [rax+0x46]
  6dc2b7:	66 89 85 4e ff ff ff 	mov    WORD PTR [rbp-0xb2],ax
  6dc2be:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc2c5:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc2cc:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dc2cf:	48 63 d0             	movsxd rdx,eax
  6dc2d2:	48 89 d0             	mov    rax,rdx
  6dc2d5:	48 c1 e0 02          	shl    rax,0x2
  6dc2d9:	48 01 d0             	add    rax,rdx
  6dc2dc:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc2e3:	00 
  6dc2e4:	48 01 d0             	add    rax,rdx
  6dc2e7:	48 c1 e0 03          	shl    rax,0x3
  6dc2eb:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc2ef:	48 8d 50 48          	lea    rdx,[rax+0x48]
  6dc2f3:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6dc2fa:	48 83 c0 50          	add    rax,0x50
  6dc2fe:	48 89 d6             	mov    rsi,rdx
  6dc301:	48 89 c7             	mov    rdi,rax
  6dc304:	e8 df f0 d6 ff       	call   44b3e8
  6dc309:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc310:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc317:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dc31a:	48 63 d0             	movsxd rdx,eax
  6dc31d:	48 89 d0             	mov    rax,rdx
  6dc320:	48 c1 e0 02          	shl    rax,0x2
  6dc324:	48 01 d0             	add    rax,rdx
  6dc327:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc32e:	00 
  6dc32f:	48 01 d0             	add    rax,rdx
  6dc332:	48 c1 e0 03          	shl    rax,0x3
  6dc336:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc33a:	0f b6 40 41          	movzx  eax,BYTE PTR [rax+0x41]
  6dc33e:	88 85 49 ff ff ff    	mov    BYTE PTR [rbp-0xb7],al
  6dc344:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  6dc34b:	eb 63                	jmp    6dc3b0
  6dc34d:	48 8d 4d d4          	lea    rcx,[rbp-0x2c]
  6dc351:	48 8d 55 d8          	lea    rdx,[rbp-0x28]
  6dc355:	8b 5d dc             	mov    ebx,DWORD PTR [rbp-0x24]
  6dc358:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc35f:	89 de                	mov    esi,ebx
  6dc361:	48 89 c7             	mov    rdi,rax
  6dc364:	e8 07 07 00 00       	call   6dca70
  6dc369:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6dc36c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6dc36f:	89 85 40 ff ff ff    	mov    DWORD PTR [rbp-0xc0],eax
  6dc375:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6dc378:	89 85 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],eax
  6dc37e:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc385:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6dc388:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  6dc38b:	48 8d 95 00 ff ff ff 	lea    rdx,[rbp-0x100]
  6dc392:	41 89 c8             	mov    r8d,ecx
  6dc395:	b9 01 00 00 00       	mov    ecx,0x1
  6dc39a:	89 c6                	mov    esi,eax
  6dc39c:	48 8b 05 25 21 7b 01 	mov    rax,QWORD PTR [rip+0x17b2125]        # 1e8e4c8
  6dc3a3:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6dc3a7:	e8 b2 e4 de ff       	call   4ca85e
  6dc3ac:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  6dc3b0:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc3b7:	48 8b 88 e0 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae0]
  6dc3be:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6dc3c1:	48 63 d0             	movsxd rdx,eax
  6dc3c4:	48 89 d0             	mov    rax,rdx
  6dc3c7:	48 c1 e0 02          	shl    rax,0x2
  6dc3cb:	48 01 d0             	add    rax,rdx
  6dc3ce:	48 01 c0             	add    rax,rax
  6dc3d1:	48 01 d0             	add    rax,rdx
  6dc3d4:	48 c1 e0 02          	shl    rax,0x2
  6dc3d8:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc3dc:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6dc3df:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6dc3e2:	0f 9f c0             	setg   al
  6dc3e5:	84 c0                	test   al,al
  6dc3e7:	0f 85 60 ff ff ff    	jne    6dc34d
  6dc3ed:	eb 01                	jmp    6dc3f0
  6dc3ef:	90                   	nop
  6dc3f0:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6dc3f4:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6dc3fb:	8b 80 d4 0a 00 00    	mov    eax,DWORD PTR [rax+0xad4]
  6dc401:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  6dc404:	0f 9f c0             	setg   al
  6dc407:	84 c0                	test   al,al
  6dc409:	0f 85 bc fc ff ff    	jne    6dc0cb
  6dc40f:	b8 01 00 00 00       	mov    eax,0x1
  6dc414:	48 81 c4 08 01 00 00 	add    rsp,0x108
  6dc41b:	5b                   	pop    rbx
  6dc41c:	c9                   	leave
  6dc41d:	c3                   	ret
