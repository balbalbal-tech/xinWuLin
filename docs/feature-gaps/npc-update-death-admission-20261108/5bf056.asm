  5bf056:	55                   	push   rbp
  5bf057:	48 89 e5             	mov    rbp,rsp
  5bf05a:	48 83 ec 10          	sub    rsp,0x10
  5bf05e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5bf062:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bf066:	48 89 c7             	mov    rdi,rax
  5bf069:	e8 48 65 ff ff       	call   5b55b6
  5bf06e:	85 c0                	test   eax,eax
  5bf070:	0f 95 c0             	setne  al
  5bf073:	84 c0                	test   al,al
  5bf075:	74 0c                	je     5bf083
  5bf077:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bf07b:	48 89 c7             	mov    rdi,rax
  5bf07e:	e8 f3 71 ff ff       	call   5b6276
  5bf083:	c9                   	leave
  5bf084:	c3                   	ret
