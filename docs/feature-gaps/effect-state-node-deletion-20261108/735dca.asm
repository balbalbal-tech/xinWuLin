  735dca:	55                   	push   rbp
  735dcb:	48 89 e5             	mov    rbp,rsp
  735dce:	48 83 ec 10          	sub    rsp,0x10
  735dd2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  735dd6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735dda:	48 8b 15 87 53 75 01 	mov    rdx,QWORD PTR [rip+0x1755387]        # 1e8b168
  735de1:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  735de5:	48 89 10             	mov    QWORD PTR [rax],rdx
  735de8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735dec:	48 89 c7             	mov    rdi,rax
  735def:	e8 76 3e d8 ff       	call   4b9c6a
  735df4:	b8 00 00 00 00       	mov    eax,0x0
  735df9:	84 c0                	test   al,al
  735dfb:	74 0c                	je     735e09
  735dfd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735e01:	48 89 c7             	mov    rdi,rax
  735e04:	e8 b7 e5 c1 00       	call   13543c0
  735e09:	c9                   	leave
  735e0a:	c3                   	ret
