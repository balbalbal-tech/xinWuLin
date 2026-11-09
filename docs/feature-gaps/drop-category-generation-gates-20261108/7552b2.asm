  7552b2:	55                   	push   rbp
  7552b3:	48 89 e5             	mov    rbp,rsp
  7552b6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7552ba:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7552be:	0f b6 80 2c 06 00 00 	movzx  eax,BYTE PTR [rax+0x62c]
  7552c5:	84 c0                	test   al,al
  7552c7:	75 16                	jne    7552df
  7552c9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7552cd:	0f b6 80 2d 06 00 00 	movzx  eax,BYTE PTR [rax+0x62d]
  7552d4:	3c 7a                	cmp    al,0x7a
  7552d6:	75 07                	jne    7552df
  7552d8:	b8 01 00 00 00       	mov    eax,0x1
  7552dd:	eb 05                	jmp    7552e4
  7552df:	b8 00 00 00 00       	mov    eax,0x0
  7552e4:	c9                   	leave
  7552e5:	c3                   	ret
