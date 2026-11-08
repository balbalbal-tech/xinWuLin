  61999a:	55                   	push   rbp
  61999b:	48 89 e5             	mov    rbp,rsp
  61999e:	41 54                	push   r12
  6199a0:	53                   	push   rbx
  6199a1:	48 83 ec 20          	sub    rsp,0x20
  6199a5:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6199a9:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  6199ad:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6199b1:	48 8d 58 20          	lea    rbx,[rax+0x20]
  6199b5:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  6199b9:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6199bd:	48 89 d6             	mov    rsi,rdx
  6199c0:	48 89 c7             	mov    rdi,rax
  6199c3:	e8 9a 21 00 00       	call   61bb62
  6199c8:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  6199cc:	48 89 de             	mov    rsi,rbx
  6199cf:	48 89 c7             	mov    rdi,rax
  6199d2:	e8 e1 21 00 00       	call   61bbb8
  6199d7:	eb 1f                	jmp    6199f8
  6199d9:	89 d3                	mov    ebx,edx
  6199db:	49 89 c4             	mov    r12,rax
  6199de:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  6199e2:	48 89 c7             	mov    rdi,rax
  6199e5:	e8 b4 21 00 00       	call   61bb9e
  6199ea:	4c 89 e0             	mov    rax,r12
  6199ed:	48 63 d3             	movsxd rdx,ebx
  6199f0:	48 89 c7             	mov    rdi,rax
  6199f3:	e8 30 1e e3 ff       	call   44b828
  6199f8:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  6199fc:	48 89 c7             	mov    rdi,rax
  6199ff:	e8 9a 21 00 00       	call   61bb9e
  619a04:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  619a08:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  619a0c:	48 89 d6             	mov    rsi,rdx
  619a0f:	48 89 c7             	mov    rdi,rax
  619a12:	e8 bf 21 00 00       	call   61bbd6
  619a17:	48 83 c4 20          	add    rsp,0x20
  619a1b:	5b                   	pop    rbx
  619a1c:	41 5c                	pop    r12
  619a1e:	c9                   	leave
  619a1f:	c3                   	ret
