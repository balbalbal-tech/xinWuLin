Static verified ELF disassembly; nearest-symbol annotations removed.

  ccb822:	55                   	push   rbp
  ccb823:	48 89 e5             	mov    rbp,rsp
  ccb826:	41 54                	push   r12
  ccb828:	53                   	push   rbx
  ccb829:	48 83 ec 20          	sub    rsp,0x20
  ccb82d:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  ccb831:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  ccb835:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccb839:	48 89 c7             	mov    rdi,rax
  ccb83c:	e8 91 02 00 00       	call   ccbad2
  ccb841:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  ccb845:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  ccb849:	48 8d 58 20          	lea    rbx,[rax+0x20]
  ccb84d:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  ccb851:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  ccb855:	48 89 d6             	mov    rsi,rdx
  ccb858:	48 89 c7             	mov    rdi,rax
  ccb85b:	e8 26 f1 ff ff       	call   cca986
  ccb860:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  ccb864:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  ccb868:	48 89 de             	mov    rsi,rbx
  ccb86b:	48 89 c7             	mov    rdi,rax
  ccb86e:	e8 83 02 00 00       	call   ccbaf6
  ccb873:	eb 19                	jmp    ccb88e
  ccb875:	89 d3                	mov    ebx,edx
  ccb877:	49 89 c4             	mov    r12,rax
  ccb87a:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  ccb87e:	48 89 c7             	mov    rdi,rax
  ccb881:	e8 3c f1 ff ff       	call   cca9c2
  ccb886:	4c 89 e0             	mov    rax,r12
  ccb889:	48 63 d3             	movsxd rdx,ebx
  ccb88c:	eb 19                	jmp    ccb8a7
  ccb88e:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  ccb892:	48 89 c7             	mov    rdi,rax
  ccb895:	e8 28 f1 ff ff       	call   cca9c2
  ccb89a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  ccb89e:	48 83 c4 20          	add    rsp,0x20
  ccb8a2:	5b                   	pop    rbx
  ccb8a3:	41 5c                	pop    r12
  ccb8a5:	c9                   	leave
  ccb8a6:	c3                   	ret
  ccb8a7:	48 89 c7             	mov    rdi,rax
  ccb8aa:	e8 a9 f5 77 ff       	call   44ae58
  ccb8af:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  ccb8b3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccb8b7:	48 89 d6             	mov    rsi,rdx
  ccb8ba:	48 89 c7             	mov    rdi,rax
  ccb8bd:	e8 42 f1 ff ff       	call   ccaa04
  ccb8c2:	e8 c1 02 78 ff       	call   44bb88
  ccb8c7:	89 d3                	mov    ebx,edx
  ccb8c9:	49 89 c4             	mov    r12,rax
  ccb8cc:	e8 e7 01 78 ff       	call   44bab8
  ccb8d1:	4c 89 e0             	mov    rax,r12
  ccb8d4:	48 63 d3             	movsxd rdx,ebx
  ccb8d7:	48 89 c7             	mov    rdi,rax
  ccb8da:	e8 49 ff 77 ff       	call   44b828
