
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e250ba:
  e250ba:	55                   	push   rbp
  e250bb:	48 89 e5             	mov    rbp,rsp
  e250be:	53                   	push   rbx
  e250bf:	48 83 ec 38          	sub    rsp,0x38
  e250c3:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  e250c7:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  e250ca:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  e250cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e250d1:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e250d4:	89 c6                	mov    esi,eax
  e250d6:	48 8b 05 23 45 06 01 	mov    rax,QWORD PTR [rip+0x1064523]        # 1e89600
  e250dd:	48 89 c7             	mov    rdi,rax
  e250e0:	e8 3b 69 87 ff       	call   69ba20
  e250e5:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e250e8:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e250eb:	83 7d e0 02          	cmp    DWORD PTR [rbp-0x20],0x2
  e250ef:	0f 84 8c 00 00 00    	je     e25181
  e250f5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e250f9:	8b b8 a0 00 00 00    	mov    edi,DWORD PTR [rax+0xa0]
  e250ff:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e25103:	8b b0 9c 00 00 00    	mov    esi,DWORD PTR [rax+0x9c]
  e25109:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e2510d:	8b 88 98 00 00 00    	mov    ecx,DWORD PTR [rax+0x98]
  e25113:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e25117:	8b 90 94 00 00 00    	mov    edx,DWORD PTR [rax+0x94]
  e2511d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e25121:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e25127:	48 8b 1d 3a 8e 06 01 	mov    rbx,QWORD PTR [rip+0x1068e3a]        # 1e8df68
  e2512e:	4c 8b 03             	mov    r8,QWORD PTR [rbx]
  e25131:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  e25135:	8b 5b 3c             	mov    ebx,DWORD PTR [rbx+0x3c]
  e25138:	48 63 db             	movsxd rbx,ebx
  e2513b:	48 69 db 70 0c 00 00 	imul   rbx,rbx,0xc70
  e25142:	49 8d 1c 18          	lea    rbx,[r8+rbx*1]
  e25146:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e2514d:	00 
  e2514e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e25155:	41 89 f9             	mov    r9d,edi
  e25158:	41 89 f0             	mov    r8d,esi
  e2515b:	89 c6                	mov    esi,eax
  e2515d:	48 89 df             	mov    rdi,rbx
  e25160:	e8 c3 4c 8b ff       	call   6d9e28
  e25165:	0f b6 c0             	movzx  eax,al
  e25168:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e2516b:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  e2516f:	74 06                	je     e25177
  e25171:	83 7d ec 03          	cmp    DWORD PTR [rbp-0x14],0x3
  e25175:	75 0a                	jne    e25181
  e25177:	b8 02 00 00 00       	mov    eax,0x2
  e2517c:	e9 d3 00 00 00       	jmp    e25254
  e25181:	83 7d e0 02          	cmp    DWORD PTR [rbp-0x20],0x2
  e25185:	74 1d                	je     e251a4
  e25187:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  e2518b:	74 17                	je     e251a4
  e2518d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e25191:	48 89 c7             	mov    rdi,rax
  e25194:	e8 c3 00 00 00       	call   e2525c
  e25199:	84 c0                	test   al,al
  e2519b:	74 07                	je     e251a4
  e2519d:	b8 01 00 00 00       	mov    eax,0x1
  e251a2:	eb 05                	jmp    e251a9
  e251a4:	b8 00 00 00 00       	mov    eax,0x0
  e251a9:	84 c0                	test   al,al
  e251ab:	74 0a                	je     e251b7
  e251ad:	b8 01 00 00 00       	mov    eax,0x1
  e251b2:	e9 9d 00 00 00       	jmp    e25254
  e251b7:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  e251bb:	75 16                	jne    e251d3
  e251bd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e251c1:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e251c5:	84 c0                	test   al,al
  e251c7:	74 0a                	je     e251d3
  e251c9:	b8 00 00 00 00       	mov    eax,0x0
  e251ce:	e9 81 00 00 00       	jmp    e25254
  e251d3:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  e251da:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  e251e1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e251e5:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e251e9:	0f be c0             	movsx  eax,al
  e251ec:	85 c0                	test   eax,eax
  e251ee:	74 0b                	je     e251fb
  e251f0:	85 c0                	test   eax,eax
  e251f2:	78 39                	js     e2522d
  e251f4:	83 f8 03             	cmp    eax,0x3
  e251f7:	7f 34                	jg     e2522d
  e251f9:	eb 10                	jmp    e2520b
  e251fb:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  e25202:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  e25209:	eb 22                	jmp    e2522d
  e2520b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e2520f:	8b 80 a8 00 00 00    	mov    eax,DWORD PTR [rax+0xa8]
  e25215:	0f af 45 d4          	imul   eax,DWORD PTR [rbp-0x2c]
  e25219:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e2521c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e25220:	8b 80 a4 00 00 00    	mov    eax,DWORD PTR [rax+0xa4]
  e25226:	0f af 45 d4          	imul   eax,DWORD PTR [rbp-0x2c]
  e2522a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e2522d:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e25230:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  e25233:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e25237:	89 ce                	mov    esi,ecx
  e25239:	48 89 c7             	mov    rdi,rax
  e2523c:	e8 7d 1a 00 00       	call   e26cbe
  e25241:	83 f0 01             	xor    eax,0x1
  e25244:	84 c0                	test   al,al
  e25246:	74 07                	je     e2524f
  e25248:	b8 02 00 00 00       	mov    eax,0x2
  e2524d:	eb 05                	jmp    e25254
  e2524f:	b8 00 00 00 00       	mov    eax,0x0
  e25254:	48 83 c4 38          	add    rsp,0x38
  e25258:	5b                   	pop    rbx
  e25259:	c9                   	leave
  e2525a:	c3                   	ret
