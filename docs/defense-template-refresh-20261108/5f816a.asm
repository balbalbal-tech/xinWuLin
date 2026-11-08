
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000005f816a <.data+0x1f816a>:
  5f816a:	55                   	push   rbp
  5f816b:	48 89 e5             	mov    rbp,rsp
  5f816e:	48 83 ec 30          	sub    rsp,0x30
  5f8172:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5f8176:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5f8179:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5f817d:	48 89 c7             	mov    rdi,rax
  5f8180:	e8 b1 63 00 00       	call   0x5fe536
  5f8185:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f8189:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  5f818d:	48 89 d6             	mov    rsi,rdx
  5f8190:	48 89 c7             	mov    rdi,rax
  5f8193:	e8 a4 fc fd ff       	call   0x5d7e3c
  5f8198:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5f819c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f81a0:	48 89 c7             	mov    rdi,rax
  5f81a3:	e8 ba fc fd ff       	call   0x5d7e62
  5f81a8:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5f81ac:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  5f81b0:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5f81b4:	48 89 d6             	mov    rsi,rdx
  5f81b7:	48 89 c7             	mov    rdi,rax
  5f81ba:	e8 bd fc fd ff       	call   0x5d7e7c
  5f81bf:	84 c0                	test   al,al
  5f81c1:	74 12                	je     0x5f81d5
  5f81c3:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5f81c7:	48 89 c7             	mov    rdi,rax
  5f81ca:	e8 7d 63 00 00       	call   0x5fe54c
  5f81cf:	48 83 c0 04          	add    rax,0x4
  5f81d3:	eb 08                	jmp    0x5f81dd
  5f81d5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f81d9:	48 83 c0 60          	add    rax,0x60
  5f81dd:	c9                   	leave
  5f81de:	c3                   	ret
