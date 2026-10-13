Disassembly of section .text:

000000000049bd7a:
  49bd7a:	55                   	push   rbp
  49bd7b:	48 89 e5             	mov    rbp,rsp
  49bd7e:	53                   	push   rbx
  49bd7f:	48 83 ec 18          	sub    rsp,0x18
  49bd83:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  49bd87:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  49bd8a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  49bd8e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49bd91:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  49bd94:	48 98                	cdqe
  49bd96:	48 c1 e0 03          	shl    rax,0x3
  49bd9a:	48 89 c1             	mov    rcx,rax
  49bd9d:	48 c1 e1 04          	shl    rcx,0x4
  49bda1:	48 01 c8             	add    rax,rcx
  49bda4:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  49bda8:	bf 00 00 00 00       	mov    edi,0x0
  49bdad:	e8 26 fc fa ff       	call   44b9d8
  49bdb2:	48 89 43 40          	mov    QWORD PTR [rbx+0x40],rax
  49bdb6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  49bdba:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49bdbd:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  49bdc0:	48 98                	cdqe
  49bdc2:	48 c1 e0 03          	shl    rax,0x3
  49bdc6:	48 89 c1             	mov    rcx,rax
  49bdc9:	48 c1 e1 04          	shl    rcx,0x4
  49bdcd:	48 01 c8             	add    rax,rcx
  49bdd0:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  49bdd4:	bf 00 b9 f5 01       	mov    edi,0x1f5b900
  49bdd9:	e8 18 b5 fd ff       	call   4772f6
  49bdde:	89 43 38             	mov    DWORD PTR [rbx+0x38],eax
  49bde1:	48 83 c4 18          	add    rsp,0x18
  49bde5:	5b                   	pop    rbx
  49bde6:	c9                   	leave
  49bde7:	c3                   	ret
