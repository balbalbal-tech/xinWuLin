  b3d3ac:	55                   	push   rbp
  b3d3ad:	48 89 e5             	mov    rbp,rsp
  b3d3b0:	41 54                	push   r12
  b3d3b2:	53                   	push   rbx
  b3d3b3:	48 83 ec 20          	sub    rsp,0x20
  b3d3b7:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  b3d3bb:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  b3d3bf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b3d3c3:	48 89 c7             	mov    rdi,rax
  b3d3c6:	e8 f5 00 00 00       	call   b3d4c0
  b3d3cb:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  b3d3cf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b3d3d3:	48 8d 58 20          	lea    rbx,[rax+0x20]
  b3d3d7:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  b3d3db:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  b3d3df:	48 89 d6             	mov    rsi,rdx
  b3d3e2:	48 89 c7             	mov    rdi,rax
  b3d3e5:	e8 9c 8f ff ff       	call   b36386
  b3d3ea:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  b3d3ee:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  b3d3f2:	48 89 de             	mov    rsi,rbx
  b3d3f5:	48 89 c7             	mov    rdi,rax
  b3d3f8:	e8 e7 00 00 00       	call   b3d4e4
  b3d3fd:	eb 19                	jmp    b3d418
  b3d3ff:	89 d3                	mov    ebx,edx
  b3d401:	49 89 c4             	mov    r12,rax
  b3d404:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  b3d408:	48 89 c7             	mov    rdi,rax
  b3d40b:	e8 b2 8f ff ff       	call   b363c2
  b3d410:	4c 89 e0             	mov    rax,r12
  b3d413:	48 63 d3             	movsxd rdx,ebx
  b3d416:	eb 19                	jmp    b3d431
  b3d418:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  b3d41c:	48 89 c7             	mov    rdi,rax
  b3d41f:	e8 9e 8f ff ff       	call   b363c2
  b3d424:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b3d428:	48 83 c4 20          	add    rsp,0x20
  b3d42c:	5b                   	pop    rbx
  b3d42d:	41 5c                	pop    r12
  b3d42f:	c9                   	leave
  b3d430:	c3                   	ret
  b3d431:	48 89 c7             	mov    rdi,rax
  b3d434:	e8 1f da 90 ff       	call   44ae58
  b3d439:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  b3d43d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b3d441:	48 89 d6             	mov    rsi,rdx
  b3d444:	48 89 c7             	mov    rdi,rax
  b3d447:	e8 b8 8f ff ff       	call   b36404
  b3d44c:	e8 37 e7 90 ff       	call   44bb88
  b3d451:	89 d3                	mov    ebx,edx
  b3d453:	49 89 c4             	mov    r12,rax
  b3d456:	e8 5d e6 90 ff       	call   44bab8
  b3d45b:	4c 89 e0             	mov    rax,r12
  b3d45e:	48 63 d3             	movsxd rdx,ebx
  b3d461:	48 89 c7             	mov    rdi,rax
  b3d464:	e8 bf e3 90 ff       	call   44b828
