  617172:	55                   	push   rbp
  617173:	48 89 e5             	mov    rbp,rsp
  617176:	48 83 ec 10          	sub    rsp,0x10
  61717a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61717e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617182:	48 89 c7             	mov    rdi,rax
  617185:	e8 76 15 00 00       	call   618700
  61718a:	c9                   	leave
  61718b:	c3                   	ret
