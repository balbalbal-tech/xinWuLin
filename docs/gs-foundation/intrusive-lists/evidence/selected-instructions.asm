; Static decoded ELF only. Source: <input>/SO2GameSvrD.decoder-verified.elf
; SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
; Nearest-symbol offset labels omitted because they do not name these functions.

; KNode normal ctor [0x4b9cc6,0x4b9cfa)
  4b9cc6:	55                   	push   rbp
  4b9cc7:	48 89 e5             	mov    rbp,rsp
  4b9cca:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4b9cce:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9cd2:	48 8b 15 0f 0c 9d 01 	mov    rdx,QWORD PTR [rip+0x19d0c0f]        # 1e8a8e8
  4b9cd9:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  4b9cdd:	48 89 10             	mov    QWORD PTR [rax],rdx
  4b9ce0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9ce4:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  4b9ceb:	00 
  4b9cec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9cf0:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  4b9cf7:	00 
  4b9cf8:	c9                   	leave
  4b9cf9:	c3                   	ret

; dual sentinel normal ctor [0x4b9cfa,0x4b9d40)
  4b9cfa:	55                   	push   rbp
  4b9cfb:	48 89 e5             	mov    rbp,rsp
  4b9cfe:	48 83 ec 10          	sub    rsp,0x10
  4b9d02:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4b9d06:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9d0a:	48 89 c7             	mov    rdi,rax
  4b9d0d:	e8 b4 ff ff ff       	call   4b9cc6
  4b9d12:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9d16:	48 83 c0 18          	add    rax,0x18
  4b9d1a:	48 89 c7             	mov    rdi,rax
  4b9d1d:	e8 a4 ff ff ff       	call   4b9cc6
  4b9d22:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9d26:	48 8d 50 18          	lea    rdx,[rax+0x18]
  4b9d2a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9d2e:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4b9d32:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4b9d36:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9d3a:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  4b9d3e:	c9                   	leave
  4b9d3f:	c3                   	ret

; next suppresses terminal sentinel [0x4f230c,0x4f2343)
  4f230c:	55                   	push   rbp
  4f230d:	48 89 e5             	mov    rbp,rsp
  4f2310:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f2314:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2318:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f231c:	48 85 c0             	test   rax,rax
  4f231f:	74 1b                	je     4f233c
  4f2321:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2325:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f2329:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f232d:	48 85 c0             	test   rax,rax
  4f2330:	74 0a                	je     4f233c
  4f2332:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2336:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f233a:	eb 05                	jmp    4f2341
  4f233c:	b8 00 00 00 00       	mov    eax,0x0
  4f2341:	c9                   	leave
  4f2342:	c3                   	ret

; unlink [0x4f2344,0x4f23a8)
  4f2344:	55                   	push   rbp
  4f2345:	48 89 e5             	mov    rbp,rsp
  4f2348:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f234c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2350:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4f2354:	48 85 c0             	test   rax,rax
  4f2357:	74 14                	je     4f236d
  4f2359:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f235d:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4f2361:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4f2365:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  4f2369:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4f236d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2371:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f2375:	48 85 c0             	test   rax,rax
  4f2378:	74 14                	je     4f238e
  4f237a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f237e:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f2382:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4f2386:	48 8b 52 10          	mov    rdx,QWORD PTR [rdx+0x10]
  4f238a:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  4f238e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2392:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  4f2399:	00 
  4f239a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f239e:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  4f23a5:	00 
  4f23a6:	c9                   	leave
  4f23a7:	c3                   	ret

; first [0x4f23a8,0x4f23c2)
  4f23a8:	55                   	push   rbp
  4f23a9:	48 89 e5             	mov    rbp,rsp
  4f23ac:	48 83 ec 10          	sub    rsp,0x10
  4f23b0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f23b4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f23b8:	48 89 c7             	mov    rdi,rax
  4f23bb:	e8 4c ff ff ff       	call   4f230c
  4f23c0:	c9                   	leave
  4f23c1:	c3                   	ret

; insert before [0x4d4770,0x4d47db)
  4d4770:	55                   	push   rbp
  4d4771:	48 89 e5             	mov    rbp,rsp
  4d4774:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d4778:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4d477c:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  4d4781:	74 52                	je     4d47d5
  4d4783:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d4787:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4d478b:	48 85 c0             	test   rax,rax
  4d478e:	74 48                	je     4d47d8
  4d4790:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4d4794:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4d4798:	48 85 c0             	test   rax,rax
  4d479b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d479f:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  4d47a3:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4d47a7:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  4d47ab:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4d47af:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4d47b3:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4d47b7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d47bb:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4d47bf:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4d47c3:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4d47c7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d47cb:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4d47cf:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  4d47d3:	eb 04                	jmp    4d47d9
  4d47d5:	90                   	nop
  4d47d6:	eb 01                	jmp    4d47d9
  4d47d8:	90                   	nop
  4d47d9:	c9                   	leave
  4d47da:	c3                   	ret

; both links predicate [0x4d47dc,0x4d480f)
  4d47dc:	55                   	push   rbp
  4d47dd:	48 89 e5             	mov    rbp,rsp
  4d47e0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d47e4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d47e8:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4d47ec:	48 85 c0             	test   rax,rax
  4d47ef:	74 14                	je     4d4805
  4d47f1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d47f5:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4d47f9:	48 85 c0             	test   rax,rax
  4d47fc:	74 07                	je     4d4805
  4d47fe:	b8 01 00 00 00       	mov    eax,0x1
  4d4803:	eb 05                	jmp    4d480a
  4d4805:	b8 00 00 00 00       	mov    eax,0x0
  4d480a:	0f b6 c0             	movzx  eax,al
  4d480d:	c9                   	leave
  4d480e:	c3                   	ret

; append wrapper [0x4d4810,0x4d4839)
  4d4810:	55                   	push   rbp
  4d4811:	48 89 e5             	mov    rbp,rsp
  4d4814:	48 83 ec 10          	sub    rsp,0x10
  4d4818:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d481c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4d4820:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d4824:	48 8d 50 18          	lea    rdx,[rax+0x18]
  4d4828:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4d482c:	48 89 c6             	mov    rsi,rax
  4d482f:	48 89 d7             	mov    rdi,rdx
  4d4832:	e8 39 ff ff ff       	call   4d4770
  4d4837:	c9                   	leave
  4d4838:	c3                   	ret

; previous suppresses initial sentinel [0xf5e1b6,0xf5e1ed)
  f5e1b6:	55                   	push   rbp
  f5e1b7:	48 89 e5             	mov    rbp,rsp
  f5e1ba:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f5e1be:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5e1c2:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5e1c6:	48 85 c0             	test   rax,rax
  f5e1c9:	74 1b                	je     f5e1e6
  f5e1cb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5e1cf:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5e1d3:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5e1d7:	48 85 c0             	test   rax,rax
  f5e1da:	74 0a                	je     f5e1e6
  f5e1dc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5e1e0:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5e1e4:	eb 05                	jmp    f5e1eb
  f5e1e6:	b8 00 00 00 00       	mov    eax,0x0
  f5e1eb:	c9                   	leave
  f5e1ec:	c3                   	ret

; insert after [0xf5e1ee,0xf5e24e)
  f5e1ee:	55                   	push   rbp
  f5e1ef:	48 89 e5             	mov    rbp,rsp
  f5e1f2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f5e1f6:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f5e1fa:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f5e1ff:	74 47                	je     f5e248
  f5e201:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5e205:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f5e209:	48 85 c0             	test   rax,rax
  f5e20c:	74 3d                	je     f5e24b
  f5e20e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f5e212:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f5e216:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f5e21a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5e21e:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f5e222:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f5e226:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f5e22a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5e22e:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f5e232:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f5e236:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f5e23a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5e23e:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f5e242:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f5e246:	eb 04                	jmp    f5e24c
  f5e248:	90                   	nop
  f5e249:	eb 01                	jmp    f5e24c
  f5e24b:	90                   	nop
  f5e24c:	c9                   	leave
  f5e24d:	c3                   	ret

; last wrapper [0xf5e24e,0xf5e26c)
  f5e24e:	55                   	push   rbp
  f5e24f:	48 89 e5             	mov    rbp,rsp
  f5e252:	48 83 ec 10          	sub    rsp,0x10
  f5e256:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f5e25a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5e25e:	48 83 c0 18          	add    rax,0x18
  f5e262:	48 89 c7             	mov    rdi,rax
  f5e265:	e8 4c ff ff ff       	call   f5e1b6
  f5e26a:	c9                   	leave
  f5e26b:	c3                   	ret

; attribute list child0 and1 [0x60647d,0x6064a1)
  60647d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606481:	48 05 98 0a 00 00    	add    rax,0xa98
  606487:	48 89 c7             	mov    rdi,rax
  60648a:	e8 6b 38 eb ff       	call   4b9cfa
  60648f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606493:	48 05 c8 0a 00 00    	add    rax,0xac8
  606499:	48 89 c7             	mov    rdi,rax
  60649c:	e8 59 38 eb ff       	call   4b9cfa

; attribute list child2 [0x6064b3,0x6064c5)
  6064b3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6064b7:	48 05 58 0b 00 00    	add    rax,0xb58
  6064bd:	48 89 c7             	mov    rdi,rax
  6064c0:	e8 35 38 eb ff       	call   4b9cfa

; region six list children [0x6cdc08,0x6cdc6e)
  6cdc08:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc0c:	48 83 c0 08          	add    rax,0x8
  6cdc10:	48 89 c7             	mov    rdi,rax
  6cdc13:	e8 e2 c0 de ff       	call   4b9cfa
  6cdc18:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc1c:	48 83 c0 38          	add    rax,0x38
  6cdc20:	48 89 c7             	mov    rdi,rax
  6cdc23:	e8 d2 c0 de ff       	call   4b9cfa
  6cdc28:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc2c:	48 83 c0 68          	add    rax,0x68
  6cdc30:	48 89 c7             	mov    rdi,rax
  6cdc33:	e8 c2 c0 de ff       	call   4b9cfa
  6cdc38:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc3c:	48 05 98 00 00 00    	add    rax,0x98
  6cdc42:	48 89 c7             	mov    rdi,rax
  6cdc45:	e8 b0 c0 de ff       	call   4b9cfa
  6cdc4a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc4e:	48 05 c8 00 00 00    	add    rax,0xc8
  6cdc54:	48 89 c7             	mov    rdi,rax
  6cdc57:	e8 9e c0 de ff       	call   4b9cfa
  6cdc5c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc60:	48 05 f8 00 00 00    	add    rax,0xf8
  6cdc66:	48 89 c7             	mov    rdi,rax
  6cdc69:	e8 8c c0 de ff       	call   4b9cfa

; region tail insert paths [0x6cf064,0x6cf0a2)
  6cf064:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf068:	48 8d 90 f0 00 00 00 	lea    rdx,[rax+0xf0]
  6cf06f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf073:	48 83 c0 38          	add    rax,0x38
  6cf077:	48 89 d6             	mov    rsi,rdx
  6cf07a:	48 89 c7             	mov    rdi,rax
  6cf07d:	e8 8e 57 e0 ff       	call   4d4810
  6cf082:	eb 1e                	jmp    6cf0a2
  6cf084:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf088:	48 8d 90 f0 00 00 00 	lea    rdx,[rax+0xf0]
  6cf08f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf093:	48 83 c0 08          	add    rax,0x8
  6cf097:	48 89 d6             	mov    rsi,rdx
  6cf09a:	48 89 c7             	mov    rdi,rax
  6cf09d:	e8 6e 57 e0 ff       	call   4d4810

; region unlink and separate membership side effect [0x6cf123,0x6cf147)
  6cf123:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf127:	48 05 f0 00 00 00    	add    rax,0xf0
  6cf12d:	48 89 c7             	mov    rdi,rax
  6cf130:	e8 0f 32 e2 ff       	call   4f2344
  6cf135:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf139:	48 05 f0 00 00 00    	add    rax,0xf0
  6cf13f:	48 89 c7             	mov    rdi,rax
  6cf142:	e8 65 94 00 00       	call   6d85ac

; attribute unlink and separate virtual destructor [0x606f85,0x606faf)
  606f85:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606f89:	48 89 c7             	mov    rdi,rax
  606f8c:	e8 b3 b3 ee ff       	call   4f2344
  606f91:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  606f96:	74 17                	je     606faf
  606f98:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  606f9c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  606f9f:	48 83 c0 08          	add    rax,0x8
  606fa3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  606fa6:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  606faa:	48 89 d7             	mov    rdi,rdx
  606fad:	ff d0                	call   rax
