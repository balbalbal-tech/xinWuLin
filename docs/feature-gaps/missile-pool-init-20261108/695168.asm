Static verified ELF disassembly; nearest-symbol annotations removed.

  695168:	55                   	push   rbp
  695169:	48 89 e5             	mov    rbp,rsp
  69516c:	41 57                	push   r15
  69516e:	41 56                	push   r14
  695170:	41 55                	push   r13
  695172:	41 54                	push   r12
  695174:	53                   	push   rbx
  695175:	48 83 ec 18          	sub    rsp,0x18
  695179:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  69517d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695181:	48 89 c7             	mov    rdi,rax
  695184:	e8 23 d6 e0 ff       	call   4a27ac
  695189:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  69518d:	48 83 c0 10          	add    rax,0x10
  695191:	48 89 c7             	mov    rdi,rax
  695194:	e8 f1 fc e3 ff       	call   4d4e8a
  695199:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  69519d:	48 83 c0 40          	add    rax,0x40
  6951a1:	48 89 c7             	mov    rdi,rax
  6951a4:	e8 d3 68 00 00       	call   69ba7c
  6951a9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6951ad:	48 c7 40 78 00 00 00 	mov    QWORD PTR [rax+0x78],0x0
  6951b4:	00 
  6951b5:	48 8b 05 94 60 7f 01 	mov    rax,QWORD PTR [rip+0x17f6094]        # 1e8b250
  6951bc:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  6951bf:	48 63 d8             	movsxd rbx,eax
  6951c2:	48 89 d8             	mov    rax,rbx
  6951c5:	48 c1 e0 03          	shl    rax,0x3
  6951c9:	48 01 d8             	add    rax,rbx
  6951cc:	48 c1 e0 02          	shl    rax,0x2
  6951d0:	48 83 c0 01          	add    rax,0x1
  6951d4:	48 c1 e0 03          	shl    rax,0x3
  6951d8:	48 89 c7             	mov    rdi,rax
  6951db:	e8 20 fe cb 00       	call   1355000
  6951e0:	49 89 c4             	mov    r12,rax
  6951e3:	4c 89 e0             	mov    rax,r12
  6951e6:	48 89 18             	mov    QWORD PTR [rax],rbx
  6951e9:	4c 89 e0             	mov    rax,r12
  6951ec:	4c 8d 68 08          	lea    r13,[rax+0x8]
  6951f0:	4d 89 ef             	mov    r15,r13
  6951f3:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  6951f7:	49 89 c6             	mov    r14,rax
  6951fa:	eb 13                	jmp    69520f
  6951fc:	4c 89 ff             	mov    rdi,r15
  6951ff:	e8 a4 e3 78 00       	call   e235a8
  695204:	49 81 c7 20 01 00 00 	add    r15,0x120
  69520b:	49 83 ee 01          	sub    r14,0x1
  69520f:	49 83 fe ff          	cmp    r14,0xffffffffffffffff
  695213:	0f 95 c0             	setne  al
  695216:	84 c0                	test   al,al
  695218:	75 e2                	jne    6951fc
  69521a:	eb 5e                	jmp    69527a
  69521c:	41 89 d7             	mov    r15d,edx
  69521f:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  695223:	4d 85 ed             	test   r13,r13
  695226:	74 36                	je     69525e
  695228:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  69522c:	4c 29 f0             	sub    rax,r14
  69522f:	48 89 c2             	mov    rdx,rax
  695232:	48 89 d0             	mov    rax,rdx
  695235:	48 c1 e0 03          	shl    rax,0x3
  695239:	48 01 d0             	add    rax,rdx
  69523c:	48 c1 e0 05          	shl    rax,0x5
  695240:	49 8d 5c 05 00       	lea    rbx,[r13+rax*1+0x0]
  695245:	4c 39 eb             	cmp    rbx,r13
  695248:	74 14                	je     69525e
  69524a:	48 81 eb 20 01 00 00 	sub    rbx,0x120
  695251:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  695254:	48 8b 00             	mov    rax,QWORD PTR [rax]
  695257:	48 89 df             	mov    rdi,rbx
  69525a:	ff d0                	call   rax
  69525c:	eb e7                	jmp    695245
  69525e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  695262:	49 63 d7             	movsxd rdx,r15d
  695265:	89 d3                	mov    ebx,edx
  695267:	49 89 c5             	mov    r13,rax
  69526a:	4c 89 e7             	mov    rdi,r12
  69526d:	e8 4e f1 cb 00       	call   13543c0
  695272:	4c 89 e8             	mov    rax,r13
  695275:	48 63 d3             	movsxd rdx,ebx
  695278:	eb 1e                	jmp    695298
  69527a:	4c 89 e0             	mov    rax,r12
  69527d:	48 8d 50 08          	lea    rdx,[rax+0x8]
  695281:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695285:	48 89 50 78          	mov    QWORD PTR [rax+0x78],rdx
  695289:	48 83 c4 18          	add    rsp,0x18
  69528d:	5b                   	pop    rbx
  69528e:	41 5c                	pop    r12
  695290:	41 5d                	pop    r13
  695292:	41 5e                	pop    r14
  695294:	41 5f                	pop    r15
  695296:	c9                   	leave
  695297:	c3                   	ret
  695298:	89 d3                	mov    ebx,edx
  69529a:	49 89 c4             	mov    r12,rax
  69529d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6952a1:	48 83 c0 40          	add    rax,0x40
  6952a5:	48 89 c7             	mov    rdi,rax
  6952a8:	e8 b5 67 00 00       	call   69ba62
  6952ad:	4c 89 e0             	mov    rax,r12
  6952b0:	48 63 d3             	movsxd rdx,ebx
  6952b3:	eb 00                	jmp    6952b5
  6952b5:	89 d3                	mov    ebx,edx
  6952b7:	49 89 c4             	mov    r12,rax
  6952ba:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6952be:	48 83 c0 10          	add    rax,0x10
  6952c2:	48 89 c7             	mov    rdi,rax
  6952c5:	e8 74 f9 e3 ff       	call   4d4c3e
  6952ca:	4c 89 e0             	mov    rax,r12
  6952cd:	48 63 d3             	movsxd rdx,ebx
  6952d0:	eb 00                	jmp    6952d2
  6952d2:	89 d3                	mov    ebx,edx
  6952d4:	49 89 c4             	mov    r12,rax
  6952d7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6952db:	48 89 c7             	mov    rdi,rax
  6952de:	e8 f5 d4 e0 ff       	call   4a27d8
  6952e3:	4c 89 e0             	mov    rax,r12
  6952e6:	48 63 d3             	movsxd rdx,ebx
  6952e9:	48 89 c7             	mov    rdi,rax
  6952ec:	e8 37 65 db ff       	call   44b828
