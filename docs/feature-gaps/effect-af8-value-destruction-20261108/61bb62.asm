  61bb62:	55                   	push   rbp
  61bb63:	48 89 e5             	mov    rbp,rsp
  61bb66:	41 54                	push   r12
  61bb68:	53                   	push   rbx
  61bb69:	48 83 ec 10          	sub    rsp,0x10
  61bb6d:	48 89 fb             	mov    rbx,rdi
  61bb70:	48 89 75 e8          	mov    QWORD PTR [rbp-0x18],rsi
  61bb74:	49 89 dc             	mov    r12,rbx
  61bb77:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61bb7b:	48 89 c7             	mov    rdi,rax
  61bb7e:	e8 dd 12 00 00       	call   61ce60
  61bb83:	48 89 c6             	mov    rsi,rax
  61bb86:	4c 89 e7             	mov    rdi,r12
  61bb89:	e8 e0 12 00 00       	call   61ce6e
  61bb8e:	48 89 d8             	mov    rax,rbx
  61bb91:	48 89 d8             	mov    rax,rbx
  61bb94:	48 83 c4 10          	add    rsp,0x10
  61bb98:	5b                   	pop    rbx
  61bb99:	41 5c                	pop    r12
  61bb9b:	c9                   	leave
  61bb9c:	c3                   	ret
