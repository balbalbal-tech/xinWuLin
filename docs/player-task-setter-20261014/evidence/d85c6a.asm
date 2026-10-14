
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000d85c6a <_ZN4KMisD1Ev@@Base+0xd498>:
  d85c6a:	55                   	push   rbp
  d85c6b:	48 89 e5             	mov    rbp,rsp
  d85c6e:	53                   	push   rbx
  d85c6f:	48 81 ec 08 01 00 00 	sub    rsp,0x108
  d85c76:	48 89 bd f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdi
  d85c7d:	48 89 95 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rdx
  d85c84:	48 89 8d 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rcx
  d85c8b:	4c 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],r8
  d85c92:	4c 89 8d 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],r9
  d85c99:	0f b6 c0             	movzx  eax,al
  d85c9c:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  d85ca3:	00 
  d85ca4:	48 8d 05 29 00 00 00 	lea    rax,[rip+0x29]        # d85cd4 <_ZN4KMisD1Ev@@Base+0xd502>
  d85cab:	48 29 d0             	sub    rax,rdx
  d85cae:	48 8d 55 ef          	lea    rdx,[rbp-0x11]
  d85cb2:	ff e0                	jmp    rax
  d85cb4:	0f 29 7a f1          	movaps XMMWORD PTR [rdx-0xf],xmm7
  d85cb8:	0f 29 72 e1          	movaps XMMWORD PTR [rdx-0x1f],xmm6
  d85cbc:	0f 29 6a d1          	movaps XMMWORD PTR [rdx-0x2f],xmm5
  d85cc0:	0f 29 62 c1          	movaps XMMWORD PTR [rdx-0x3f],xmm4
  d85cc4:	0f 29 5a b1          	movaps XMMWORD PTR [rdx-0x4f],xmm3
  d85cc8:	0f 29 52 a1          	movaps XMMWORD PTR [rdx-0x5f],xmm2
  d85ccc:	0f 29 4a 91          	movaps XMMWORD PTR [rdx-0x6f],xmm1
  d85cd0:	0f 29 42 81          	movaps XMMWORD PTR [rdx-0x7f],xmm0
  d85cd4:	89 b5 f4 fe ff ff    	mov    DWORD PTR [rbp-0x10c],esi
  d85cda:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  d85ce1:	c7 00 10 00 00 00    	mov    DWORD PTR [rax],0x10
  d85ce7:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  d85cee:	c7 40 04 30 00 00 00 	mov    DWORD PTR [rax+0x4],0x30
  d85cf5:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  d85cfc:	48 8d 55 10          	lea    rdx,[rbp+0x10]
  d85d00:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  d85d04:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  d85d0b:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  d85d12:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  d85d16:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d85d1d:	48 89 c7             	mov    rdi,rax
  d85d20:	e8 89 72 00 00       	call   d8cfae <_ZN4KMisD1Ev@@Base+0x147dc>
  d85d25:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  d85d2c:	48 89 c7             	mov    rdi,rax
  d85d2f:	e8 d8 70 00 00       	call   d8ce0c <_ZN4KMisD1Ev@@Base+0x1463a>
  d85d34:	48 89 85 00 ff ff ff 	mov    QWORD PTR [rbp-0x100],rax
  d85d3b:	eb 40                	jmp    d85d7d <_ZN4KMisD1Ev@@Base+0xd5ab>
  d85d3d:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d85d44:	48 89 c7             	mov    rdi,rax
  d85d47:	e8 4c 71 00 00       	call   d8ce98 <_ZN4KMisD1Ev@@Base+0x146c6>
  d85d4c:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  d85d50:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  d85d53:	48 83 c2 18          	add    rdx,0x18
  d85d57:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  d85d5a:	48 8d 95 10 ff ff ff 	lea    rdx,[rbp-0xf0]
  d85d61:	8b 9d f4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x10c]
  d85d67:	89 de                	mov    esi,ebx
  d85d69:	48 89 c7             	mov    rdi,rax
  d85d6c:	ff d1                	call   rcx
  d85d6e:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d85d75:	48 89 c7             	mov    rdi,rax
  d85d78:	e8 47 72 00 00       	call   d8cfc4 <_ZN4KMisD1Ev@@Base+0x147f2>
  d85d7d:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  d85d84:	48 89 c7             	mov    rdi,rax
  d85d87:	e8 9a 70 00 00       	call   d8ce26 <_ZN4KMisD1Ev@@Base+0x14654>
  d85d8c:	48 89 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rax
  d85d93:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  d85d9a:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d85da1:	48 89 d6             	mov    rsi,rdx
  d85da4:	48 89 c7             	mov    rdi,rax
  d85da7:	e8 94 70 00 00       	call   d8ce40 <_ZN4KMisD1Ev@@Base+0x1466e>
  d85dac:	84 c0                	test   al,al
  d85dae:	75 8d                	jne    d85d3d <_ZN4KMisD1Ev@@Base+0xd56b>
  d85db0:	b8 01 00 00 00       	mov    eax,0x1
  d85db5:	48 81 c4 08 01 00 00 	add    rsp,0x108
  d85dbc:	5b                   	pop    rbx
  d85dbd:	c9                   	leave
  d85dbe:	c3                   	ret
