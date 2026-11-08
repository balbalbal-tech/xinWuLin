
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

0000000000f5a8ac <.data+0xb5a8ac>:
  f5a8ac:	55                   	push   rbp
  f5a8ad:	48 89 e5             	mov    rbp,rsp
  f5a8b0:	48 83 ec 20          	sub    rsp,0x20
  f5a8b4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f5a8b8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5a8bc:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5a8c0:	48 85 c0             	test   rax,rax
  f5a8c3:	74 0b                	je     0xf5a8d0
  f5a8c5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5a8c9:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  f5a8cc:	85 c0                	test   eax,eax
  f5a8ce:	75 07                	jne    0xf5a8d7
  f5a8d0:	b8 01 00 00 00       	mov    eax,0x1
  f5a8d5:	eb 32                	jmp    0xf5a909
  f5a8d7:	c7 45 fc 01 00 00 00 	mov    DWORD PTR [rbp-0x4],0x1
  f5a8de:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5a8e2:	be 00 00 00 00       	mov    esi,0x0
  f5a8e7:	48 89 c7             	mov    rdi,rax
  f5a8ea:	e8 1d 00 00 00       	call   0xf5a90c
  f5a8ef:	21 45 fc             	and    DWORD PTR [rbp-0x4],eax
  f5a8f2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5a8f6:	be 01 00 00 00       	mov    esi,0x1
  f5a8fb:	48 89 c7             	mov    rdi,rax
  f5a8fe:	e8 09 00 00 00       	call   0xf5a90c
  f5a903:	21 45 fc             	and    DWORD PTR [rbp-0x4],eax
  f5a906:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f5a909:	c9                   	leave
  f5a90a:	c3                   	ret
