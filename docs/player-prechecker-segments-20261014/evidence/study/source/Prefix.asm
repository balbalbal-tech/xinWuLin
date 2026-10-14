  4dc0c2:	55	push   rbp
  4dc0c3:	48 89 e5	mov    rbp,rsp
  4dc0c6:	53	push   rbx
  4dc0c7:	48 83 ec 78	sub    rsp,0x78
  4dc0cb:	48 89 7d 88	mov    QWORD PTR [rbp-0x78],rdi
  4dc0cf:	48 89 75 80	mov    QWORD PTR [rbp-0x80],rsi
  4dc0d3:	48 8b 45 80	mov    rax,QWORD PTR [rbp-0x80]
  4dc0d7:	48 8d 88 30 49 ff ff	lea    rcx,[rax-0xb6d0]
  4dc0de:	48 ba 57 29 51 ce a0 c8 45 18	movabs rdx,0x1845c8a0ce512957
  4dc0e8:	48 89 c8	mov    rax,rcx
  4dc0eb:	48 f7 ea	imul   rdx
  4dc0ee:	48 c1 fa 0d	sar    rdx,0xd
  4dc0f2:	48 89 c8	mov    rax,rcx
  4dc0f5:	48 c1 f8 3f	sar    rax,0x3f
  4dc0f9:	48 89 d3	mov    rbx,rdx
  4dc0fc:	48 29 c3	sub    rbx,rax
  4dc0ff:	48 89 d8	mov    rax,rbx
  4dc102:	48 69 c0 80 51 01 00	imul   rax,rax,0x15180
  4dc109:	48 89 ca	mov    rdx,rcx
  4dc10c:	48 29 c2	sub    rdx,rax
  4dc10f:	48 89 d0	mov    rax,rdx
  4dc112:	48 85 c0	test   rax,rax
  4dc115:	75 70	jne    4dc187
  4dc117:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc11b:	0f b6 80 bc 00 00 00	movzx  eax,BYTE PTR [rax+0xbc]
  4dc122:	84 c0	test   al,al
  4dc124:	74 6c	je     4dc192
  4dc126:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc12a:	8b 80 fc 02 00 00	mov    eax,DWORD PTR [rax+0x2fc]
  4dc130:	85 c0	test   eax,eax
  4dc132:	78 5e	js     4dc192
  4dc134:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc138:	8b 80 fc 02 00 00	mov    eax,DWORD PTR [rax+0x2fc]
  4dc13e:	b9 00 00 00 00	mov    ecx,0x0
  4dc143:	ba 22 00 00 00	mov    edx,0x22
  4dc148:	89 c6	mov    esi,eax
  4dc14a:	48 8b 05 97 08 9b 01	mov    rax,QWORD PTR [rip+0x19b0897]        # 1e8c9e8
  4dc151:	48 8d b8 50 29 00 00	lea    rdi,[rax+0x2950]
  4dc158:	e8 1d 36 17 00	call   64f77a
  4dc15d:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc161:	c6 80 bc 00 00 00 00	mov    BYTE PTR [rax+0xbc],0x0
  4dc168:	48 8b 05 59 23 9b 01	mov    rax,QWORD PTR [rip+0x19b2359]        # 1e8e4c8
  4dc16f:	8b 80 e0 2c 17 00	mov    eax,DWORD PTR [rax+0x172ce0]
  4dc175:	8d 50 01	lea    edx,[rax+0x1]
  4dc178:	48 8b 05 49 23 9b 01	mov    rax,QWORD PTR [rip+0x19b2349]        # 1e8e4c8
  4dc17f:	89 90 e0 2c 17 00	mov    DWORD PTR [rax+0x172ce0],edx
  4dc185:	eb 0b	jmp    4dc192
  4dc187:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc18b:	c6 80 bc 00 00 00 01	mov    BYTE PTR [rax+0xbc],0x1
  4dc192:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc196:	be 00 80 00 00	mov    esi,0x8000
  4dc19b:	48 89 c7	mov    rdi,rax
  4dc19e:	e8 15 88 ff ff	call   4d49b8
  4dc1a3:	85 c0	test   eax,eax
  4dc1a5:	0f 94 c0	sete   al
  4dc1a8:	84 c0	test   al,al
  4dc1aa:	0f 84 a7 00 00 00	je     4dc257
  4dc1b0:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc1b4:	48 05 f8 68 00 00	add    rax,0x68f8
  4dc1ba:	be 39 03 00 00	mov    esi,0x339
  4dc1bf:	48 89 c7	mov    rdi,rax
  4dc1c2:	e8 1b a0 30 00	call   7e61e2
  4dc1c7:	89 45 b8	mov    DWORD PTR [rbp-0x48],eax
  4dc1ca:	83 7d b8 00	cmp    DWORD PTR [rbp-0x48],0x0
  4dc1ce:	74 5a	je     4dc22a
  4dc1d0:	48 8b 05 f1 22 9b 01	mov    rax,QWORD PTR [rip+0x19b22f1]        # 1e8e4c8
  4dc1d7:	8b 48 1c	mov    ecx,DWORD PTR [rax+0x1c]
  4dc1da:	ba 39 8e e3 38	mov    edx,0x38e38e39
  4dc1df:	89 c8	mov    eax,ecx
  4dc1e1:	f7 ea	imul   edx
  4dc1e3:	c1 fa 02	sar    edx,0x2
  4dc1e6:	89 c8	mov    eax,ecx
  4dc1e8:	c1 f8 1f	sar    eax,0x1f
  4dc1eb:	29 c2	sub    edx,eax
  4dc1ed:	89 d0	mov    eax,edx
  4dc1ef:	c1 e0 03	shl    eax,0x3
  4dc1f2:	01 d0	add    eax,edx
  4dc1f4:	01 c0	add    eax,eax
  4dc1f6:	89 ca	mov    edx,ecx
  4dc1f8:	29 c2	sub    edx,eax
  4dc1fa:	85 d2	test   edx,edx
  4dc1fc:	75 2c	jne    4dc22a
  4dc1fe:	83 6d b8 01	sub    DWORD PTR [rbp-0x48],0x1
  4dc202:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc206:	48 8d 98 f8 68 00 00	lea    rbx,[rax+0x68f8]
  4dc20d:	8b 45 b8	mov    eax,DWORD PTR [rbp-0x48]
  4dc210:	41 b8 00 00 00 00	mov    r8d,0x0
  4dc216:	b9 01 00 00 00	mov    ecx,0x1
  4dc21b:	89 c2	mov    edx,eax
  4dc21d:	be 39 03 00 00	mov    esi,0x339
  4dc222:	48 89 df	mov    rdi,rbx
  4dc225:	e8 e8 9f 30 00	call   7e6212
  4dc22a:	83 7d b8 00	cmp    DWORD PTR [rbp-0x48],0x0
  4dc22e:	75 27	jne    4dc257
  4dc230:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc234:	48 05 f8 68 00 00	add    rax,0x68f8
  4dc23a:	41 b8 00 00 00 00	mov    r8d,0x0
  4dc240:	b9 01 00 00 00	mov    ecx,0x1
  4dc245:	ba 00 00 00 00	mov    edx,0x0
  4dc24a:	be 3a 03 00 00	mov    esi,0x33a
  4dc24f:	48 89 c7	mov    rdi,rax
  4dc252:	e8 bb 9f 30 00	call   7e6212
