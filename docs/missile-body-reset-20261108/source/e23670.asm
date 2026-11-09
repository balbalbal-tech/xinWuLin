Static disassembly from verified derived ELF; nearest-symbol annotations removed.

  e23670:	55                   	push   rbp
  e23671:	48 89 e5             	mov    rbp,rsp
  e23674:	48 83 ec 10          	sub    rsp,0x10
  e23678:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  e2367c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e23680:	48 89 c7             	mov    rdi,rax
  e23683:	e8 da 9d 00 00       	call   e2d462
  e23688:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e2368c:	c7 40 2c ff ff ff ff 	mov    DWORD PTR [rax+0x2c],0xffffffff
  e23693:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e23697:	c7 80 90 00 00 00 ff 	mov    DWORD PTR [rax+0x90],0xffffffff
  e2369e:	ff ff ff 
  e236a1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e236a5:	c7 40 5c ff ff ff ff 	mov    DWORD PTR [rax+0x5c],0xffffffff
  e236ac:	c9                   	leave
  e236ad:	c3                   	ret
