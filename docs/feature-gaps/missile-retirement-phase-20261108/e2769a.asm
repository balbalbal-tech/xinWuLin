Static verified ELF disassembly; nearest-symbol annotations removed.

  e2769a:	55                   	push   rbp
  e2769b:	48 89 e5             	mov    rbp,rsp
  e2769e:	53                   	push   rbx
  e2769f:	48 83 ec 18          	sub    rsp,0x18
  e276a3:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  e276a7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e276ab:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  e276ae:	48 8b 15 b3 68 06 01 	mov    rdx,QWORD PTR [rip+0x10668b3]        # 1e8df68
  e276b5:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  e276b8:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  e276bc:	8b 52 3c             	mov    edx,DWORD PTR [rdx+0x3c]
  e276bf:	48 63 d2             	movsxd rdx,edx
  e276c2:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  e276c9:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  e276cd:	48 8d 5a 38          	lea    rbx,[rdx+0x38]
  e276d1:	41 b8 00 00 00 00    	mov    r8d,0x0
  e276d7:	b9 00 00 00 00       	mov    ecx,0x0
  e276dc:	89 c2                	mov    edx,eax
  e276de:	be a1 0f 00 00       	mov    esi,0xfa1
  e276e3:	48 89 df             	mov    rdi,rbx
  e276e6:	e8 09 0f 8b ff       	call   6d85f4
  e276eb:	48 83 c4 18          	add    rsp,0x18
  e276ef:	5b                   	pop    rbx
  e276f0:	c9                   	leave
  e276f1:	c3                   	ret
