Static verified ELF disassembly; nearest-symbol annotations removed.

  cc21ce:	55                   	push   rbp
  cc21cf:	48 89 e5             	mov    rbp,rsp
  cc21d2:	53                   	push   rbx
  cc21d3:	48 83 ec 38          	sub    rsp,0x38
  cc21d7:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  cc21db:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  cc21df:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  cc21e6:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  cc21ed:	00 
  cc21ee:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  cc21f3:	0f 84 08 01 00 00    	je     cc2301
  cc21f9:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  cc2200:	e9 9c 00 00 00       	jmp    cc22a1
  cc2205:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  cc2208:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  cc220c:	89 d2                	mov    edx,edx
  cc220e:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  cc2212:	85 c0                	test   eax,eax
  cc2214:	0f 8e 98 00 00 00    	jle    cc22b2
  cc221a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  cc221e:	8b 48 14             	mov    ecx,DWORD PTR [rax+0x14]
  cc2221:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  cc2225:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  cc2228:	8b 5d ec             	mov    ebx,DWORD PTR [rbp-0x14]
  cc222b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  cc222f:	89 db                	mov    ebx,ebx
  cc2231:	8b 5c 98 04          	mov    ebx,DWORD PTR [rax+rbx*4+0x4]
  cc2235:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  cc2239:	89 de                	mov    esi,ebx
  cc223b:	48 89 c7             	mov    rdi,rax
  cc223e:	e8 eb 08 00 00       	call   cc2b2e
  cc2243:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  cc2247:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  cc224c:	74 4e                	je     cc229c
  cc224e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  cc2252:	8b 50 14             	mov    edx,DWORD PTR [rax+0x14]
  cc2255:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc2259:	89 10                	mov    DWORD PTR [rax],edx
  cc225b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc225f:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  cc2262:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  cc2266:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  cc2269:	01 c2                	add    edx,eax
  cc226b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc226f:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  cc2272:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc2276:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  cc2279:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  cc227d:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  cc2280:	01 c2                	add    edx,eax
  cc2282:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc2286:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  cc2289:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc228d:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  cc2290:	8d 50 01             	lea    edx,[rax+0x1]
  cc2293:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc2297:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  cc229a:	eb 01                	jmp    cc229d
  cc229c:	90                   	nop
  cc229d:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  cc22a1:	83 7d ec 02          	cmp    DWORD PTR [rbp-0x14],0x2
  cc22a5:	0f 96 c0             	setbe  al
  cc22a8:	84 c0                	test   al,al
  cc22aa:	0f 85 55 ff ff ff    	jne    cc2205
  cc22b0:	eb 01                	jmp    cc22b3
  cc22b2:	90                   	nop
  cc22b3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  cc22b7:	0f b6 40 20          	movzx  eax,BYTE PTR [rax+0x20]
  cc22bb:	84 c0                	test   al,al
  cc22bd:	74 3b                	je     cc22fa
  cc22bf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  cc22c3:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  cc22c7:	48 85 c0             	test   rax,rax
  cc22ca:	74 2e                	je     cc22fa
  cc22cc:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  cc22d0:	8b 10                	mov    edx,DWORD PTR [rax]
  cc22d2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  cc22d6:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  cc22da:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  cc22e0:	b9 00 00 00 00       	mov    ecx,0x0
  cc22e5:	89 c6                	mov    esi,eax
  cc22e7:	48 8b 05 fa a6 1c 01 	mov    rax,QWORD PTR [rip+0x11ca6fa]        # 1e8c9e8
  cc22ee:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  cc22f5:	e8 ec 04 99 ff       	call   6527e6
  cc22fa:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  cc2301:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  cc2304:	48 83 c4 38          	add    rsp,0x38
  cc2308:	5b                   	pop    rbx
  cc2309:	c9                   	leave
  cc230a:	c3                   	ret
