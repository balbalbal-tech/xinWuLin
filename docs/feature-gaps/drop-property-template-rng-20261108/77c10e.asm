  77c10e:	55                   	push   rbp
  77c10f:	48 89 e5             	mov    rbp,rsp
  77c112:	41 54                	push   r12
  77c114:	53                   	push   rbx
  77c115:	48 81 ec 40 01 00 00 	sub    rsp,0x140
  77c11c:	48 89 bd c8 fe ff ff 	mov    QWORD PTR [rbp-0x138],rdi
  77c123:	89 b5 c4 fe ff ff    	mov    DWORD PTR [rbp-0x13c],esi
  77c129:	48 89 95 b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rdx
  77c130:	48 83 bd b8 fe ff ff 	cmp    QWORD PTR [rbp-0x148],0x0
  77c137:	00
  77c138:	0f 84 34 01 00 00    	je     77c272
  77c13e:	e8 00 68 7e 00       	call   f62943
  77c143:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77c146:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c14d:	48 89 c7             	mov    rdi,rax
  77c150:	e8 9d 11 fd ff       	call   74d2f2
  77c155:	84 c0                	test   al,al
  77c157:	0f 84 0b 01 00 00    	je     77c268
  77c15d:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c164:	48 89 c7             	mov    rdi,rax
  77c167:	e8 52 0e fd ff       	call   74cfbe
  77c16c:	41 89 c4             	mov    r12d,eax
  77c16f:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c176:	48 89 c7             	mov    rdi,rax
  77c179:	e8 08 0e fd ff       	call   74cf86
  77c17e:	89 c3                	mov    ebx,eax
  77c180:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c187:	48 89 c7             	mov    rdi,rax
  77c18a:	e8 c1 0d fd ff       	call   74cf50
  77c18f:	44 89 e1             	mov    ecx,r12d
  77c192:	89 da                	mov    edx,ebx
  77c194:	89 c6                	mov    esi,eax
  77c196:	48 8b 05 c3 14 71 01 	mov    rax,QWORD PTR [rip+0x17114c3]        # 1e8d660
  77c19d:	48 89 c7             	mov    rdi,rax
  77c1a0:	e8 1d 04 01 00       	call   78c5c2
  77c1a5:	48 8d 95 d0 fe ff ff 	lea    rdx,[rbp-0x130]
  77c1ac:	b9 22 00 00 00       	mov    ecx,0x22
  77c1b1:	48 89 d7             	mov    rdi,rdx
  77c1b4:	48 89 c6             	mov    rsi,rax
  77c1b7:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  77c1ba:	48 89 f0             	mov    rax,rsi
  77c1bd:	48 89 fa             	mov    rdx,rdi
  77c1c0:	8b 08                	mov    ecx,DWORD PTR [rax]
  77c1c2:	89 0a                	mov    DWORD PTR [rdx],ecx
  77c1c4:	48 83 c2 04          	add    rdx,0x4
  77c1c8:	48 83 c0 04          	add    rax,0x4
  77c1cc:	8b 85 c4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x13c]
  77c1d2:	89 c7                	mov    edi,eax
  77c1d4:	e8 db 66 7e 00       	call   f628b4
  77c1d9:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  77c1dc:	25 ff ff 00 00       	and    eax,0xffff
  77c1e1:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77c1e4:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  77c1e7:	c1 e8 10             	shr    eax,0x10
  77c1ea:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  77c1ed:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  77c1f0:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77c1f3:	7f 06                	jg     77c1fb
  77c1f5:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  77c1f8:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  77c1fb:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  77c1fe:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  77c201:	89 d1                	mov    ecx,edx
  77c203:	29 c1                	sub    ecx,eax
  77c205:	89 c8                	mov    eax,ecx
  77c207:	89 c7                	mov    edi,eax
  77c209:	e8 b8 66 7e 00       	call   f628c6
  77c20e:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77c211:	01 d0                	add    eax,edx
  77c213:	89 c2                	mov    edx,eax
  77c215:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c21c:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  77c21f:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  77c222:	25 ff ff 00 00       	and    eax,0xffff
  77c227:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77c22a:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  77c22d:	c1 e8 10             	shr    eax,0x10
  77c230:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  77c233:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  77c236:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77c239:	7f 06                	jg     77c241
  77c23b:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  77c23e:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  77c241:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  77c244:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  77c247:	89 d6                	mov    esi,edx
  77c249:	29 c6                	sub    esi,eax
  77c24b:	89 f0                	mov    eax,esi
  77c24d:	89 c7                	mov    edi,eax
  77c24f:	e8 72 66 7e 00       	call   f628c6
  77c254:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77c257:	01 d0                	add    eax,edx
  77c259:	89 c2                	mov    edx,eax
  77c25b:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c262:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  77c268:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77c26b:	89 c7                	mov    edi,eax
  77c26d:	e8 42 66 7e 00       	call   f628b4
  77c272:	48 81 c4 40 01 00 00 	add    rsp,0x140
  77c279:	5b                   	pop    rbx
  77c27a:	41 5c                	pop    r12
  77c27c:	c9                   	leave
  77c27d:	c3                   	ret
