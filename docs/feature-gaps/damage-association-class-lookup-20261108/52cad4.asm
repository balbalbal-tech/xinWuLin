  52cad4:	55                   	push   rbp
  52cad5:	48 89 e5             	mov    rbp,rsp
  52cad8:	48 83 ec 10          	sub    rsp,0x10
  52cadc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  52cae0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52cae4:	48 05 78 01 00 00    	add    rax,0x178
  52caea:	48 89 c7             	mov    rdi,rax
  52caed:	e8 28 85 fc ff       	call   4f501a
  52caf2:	c9                   	leave
  52caf3:	c3                   	ret
