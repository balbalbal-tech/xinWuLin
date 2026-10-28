
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09d92:
  e09d92:	55                   	push   rbp
  e09d93:	48 89 e5             	mov    rbp,rsp
  e09d96:	53                   	push   rbx
  e09d97:	48 83 ec 38          	sub    rsp,0x38
  e09d9b:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  e09d9f:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  e09da3:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  e09da7:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  e09dae:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e09db2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e09db5:	48 83 c0 48          	add    rax,0x48
  e09db9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e09dbc:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e09dc0:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  e09dc4:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  e09dc8:	48 89 de             	mov    rsi,rbx
  e09dcb:	48 89 cf             	mov    rdi,rcx
  e09dce:	ff d0                	call   rax
  e09dd0:	85 c0                	test   eax,eax
  e09dd2:	0f 95 c0             	setne  al
  e09dd5:	84 c0                	test   al,al
  e09dd7:	74 38                	je     e09e11
  e09dd9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e09ddd:	48 89 c7             	mov    rdi,rax
  e09de0:	e8 e9 aa 6c ff       	call   4d48ce
  e09de5:	89 c2                	mov    edx,eax
  e09de7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e09deb:	89 d1                	mov    ecx,edx
  e09ded:	48 8b 15 94 43 08 01 	mov    rdx,QWORD PTR [rip+0x1084394]        # 1e8e188
  e09df4:	48 89 c6             	mov    rsi,rax
  e09df7:	48 8b 05 ea 2b 08 01 	mov    rax,QWORD PTR [rip+0x1082bea]        # 1e8c9e8
  e09dfe:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e09e05:	e8 e4 77 83 ff       	call   6415ee
  e09e0a:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  e09e11:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e09e14:	48 83 c4 38          	add    rsp,0x38
  e09e18:	5b                   	pop    rbx
  e09e19:	c9                   	leave
  e09e1a:	c3                   	ret
