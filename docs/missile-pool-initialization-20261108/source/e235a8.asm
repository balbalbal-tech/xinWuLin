Static verified ELF disassembly; nearest-symbol annotations removed.

  e235a8:	55                   	push   rbp
  e235a9:	48 89 e5             	mov    rbp,rsp
  e235ac:	48 83 ec 10          	sub    rsp,0x10
  e235b0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  e235b4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e235b8:	48 83 c0 08          	add    rax,0x8
  e235bc:	48 89 c7             	mov    rdi,rax
  e235bf:	e8 ce 9e 00 00       	call   e2d492
  e235c4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e235c8:	48 8b 15 d1 69 06 01 	mov    rdx,QWORD PTR [rip+0x10669d1]        # 1e89fa0
  e235cf:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  e235d3:	48 89 10             	mov    QWORD PTR [rax],rdx
  e235d6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e235da:	48 05 f8 00 00 00    	add    rax,0xf8
  e235e0:	48 89 c7             	mov    rdi,rax
  e235e3:	e8 bc ee 6c ff       	call   4f24a4
  e235e8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e235ec:	48 89 c7             	mov    rdi,rax
  e235ef:	e8 6e 9e 00 00       	call   e2d462
  e235f4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e235f8:	c7 40 2c ff ff ff ff 	mov    DWORD PTR [rax+0x2c],0xffffffff
  e235ff:	c9                   	leave
  e23600:	c3                   	ret
