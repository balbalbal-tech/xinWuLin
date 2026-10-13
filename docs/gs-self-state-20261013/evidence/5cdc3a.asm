
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005cdc3a:
  5cdc3a:	55                   	push   rbp
  5cdc3b:	48 89 e5             	mov    rbp,rsp
  5cdc3e:	48 83 ec 20          	sub    rsp,0x20
  5cdc42:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5cdc46:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5cdc4a:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  5cdc4d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5cdc50:	48 63 d0             	movsxd rdx,eax
  5cdc53:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5cdc57:	48 8d 88 74 01 00 00 	lea    rcx,[rax+0x174]
  5cdc5e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5cdc62:	48 89 ce             	mov    rsi,rcx
  5cdc65:	48 89 c7             	mov    rdi,rax
  5cdc68:	e8 9b d3 e7 ff       	call   44b008
  5cdc6d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5cdc70:	48 98                	cdqe
  5cdc72:	48 83 e8 01          	sub    rax,0x1
  5cdc76:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  5cdc7a:	c6 00 00             	mov    BYTE PTR [rax],0x0
  5cdc7d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5cdc81:	48 89 c7             	mov    rdi,rax
  5cdc84:	e8 4f d7 e7 ff       	call   44b3d8
  5cdc89:	c9                   	leave
  5cdc8a:	c3                   	ret
