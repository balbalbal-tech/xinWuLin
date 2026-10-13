Disassembly of section .text:

00000000004a7059:
  4a7059:	55                   	push   rbp
  4a705a:	48 89 e5             	mov    rbp,rsp
  4a705d:	e8 d6 4e fa ff       	call   44bf38
  4a7062:	8b 00                	mov    eax,DWORD PTR [rax]
  4a7064:	83 f8 0b             	cmp    eax,0xb
  4a7067:	74 0c                	je     4a7075
  4a7069:	e8 ca 4e fa ff       	call   44bf38
  4a706e:	8b 00                	mov    eax,DWORD PTR [rax]
  4a7070:	83 f8 0b             	cmp    eax,0xb
  4a7073:	75 07                	jne    4a707c
  4a7075:	b8 01 00 00 00       	mov    eax,0x1
  4a707a:	eb 05                	jmp    4a7081
  4a707c:	b8 00 00 00 00       	mov    eax,0x0
  4a7081:	0f b6 c0             	movzx  eax,al
  4a7084:	c9                   	leave
  4a7085:	c3                   	ret
