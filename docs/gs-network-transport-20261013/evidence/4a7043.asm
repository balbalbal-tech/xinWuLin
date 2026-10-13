Disassembly of section .text:

00000000004a7043:
  4a7043:	55                   	push   rbp
  4a7044:	48 89 e5             	mov    rbp,rsp
  4a7047:	e8 ec 4e fa ff       	call   44bf38
  4a704c:	8b 00                	mov    eax,DWORD PTR [rax]
  4a704e:	83 f8 04             	cmp    eax,0x4
  4a7051:	0f 94 c0             	sete   al
  4a7054:	0f b6 c0             	movzx  eax,al
  4a7057:	c9                   	leave
  4a7058:	c3                   	ret
