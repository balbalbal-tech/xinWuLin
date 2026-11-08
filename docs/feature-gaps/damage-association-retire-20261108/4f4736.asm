  4f4736:	55                   	push   rbp
  4f4737:	48 89 e5             	mov    rbp,rsp
  4f473a:	48 83 ec 10          	sub    rsp,0x10
  4f473e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f4742:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f4746:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4f4749:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f474d:	48 89 d6             	mov    rsi,rdx
  4f4750:	48 89 c7             	mov    rdi,rax
  4f4753:	e8 f8 27 00 00       	call   4f6f50
  4f4758:	c9                   	leave
  4f4759:	c3                   	ret
