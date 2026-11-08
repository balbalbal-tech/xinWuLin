  6d2230:	55                   	push   rbp
  6d2231:	48 89 e5             	mov    rbp,rsp
  6d2234:	48 83 ec 10          	sub    rsp,0x10
  6d2238:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d223c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d2240:	48 05 70 09 00 00    	add    rax,0x970
  6d2246:	ba 00 08 00 00       	mov    edx,0x800
  6d224b:	be 00 00 00 00       	mov    esi,0x0
  6d2250:	48 89 c7             	mov    rdi,rax
  6d2253:	e8 10 90 d7 ff       	call   44b268
  6d2258:	c9                   	leave
  6d2259:	c3                   	ret
