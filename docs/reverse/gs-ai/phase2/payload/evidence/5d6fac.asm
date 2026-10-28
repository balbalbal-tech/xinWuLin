
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d6fac:
  5d6fac:	55                   	push   rbp
  5d6fad:	48 89 e5             	mov    rbp,rsp
  5d6fb0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d6fb4:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  5d6fb7:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  5d6fba:	89 4d ec             	mov    DWORD PTR [rbp-0x14],ecx
  5d6fbd:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  5d6fc1:	75 34                	jne    5d6ff7
  5d6fc3:	8b 4d f0             	mov    ecx,DWORD PTR [rbp-0x10]
  5d6fc6:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5d6fc9:	48 63 d0             	movsxd rdx,eax
  5d6fcc:	48 89 d0             	mov    rax,rdx
  5d6fcf:	48 c1 e0 03          	shl    rax,0x3
  5d6fd3:	48 01 d0             	add    rax,rdx
  5d6fd6:	48 c1 e0 03          	shl    rax,0x3
  5d6fda:	48 63 d1             	movsxd rdx,ecx
  5d6fdd:	48 69 d2 a0 05 00 00 	imul   rdx,rdx,0x5a0
  5d6fe4:	48 01 d0             	add    rax,rdx
  5d6fe7:	48 05 d0 1d 00 00    	add    rax,0x1dd0
  5d6fed:	48 03 45 f8          	add    rax,QWORD PTR [rbp-0x8]
  5d6ff1:	48 83 c0 08          	add    rax,0x8
  5d6ff5:	eb 68                	jmp    5d705f
  5d6ff7:	83 7d f4 01          	cmp    DWORD PTR [rbp-0xc],0x1
  5d6ffb:	75 34                	jne    5d7031
  5d6ffd:	8b 4d f0             	mov    ecx,DWORD PTR [rbp-0x10]
  5d7000:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5d7003:	48 63 d0             	movsxd rdx,eax
  5d7006:	48 89 d0             	mov    rax,rdx
  5d7009:	48 c1 e0 03          	shl    rax,0x3
  5d700d:	48 01 d0             	add    rax,rdx
  5d7010:	48 c1 e0 03          	shl    rax,0x3
  5d7014:	48 63 d1             	movsxd rdx,ecx
  5d7017:	48 69 d2 a0 05 00 00 	imul   rdx,rdx,0x5a0
  5d701e:	48 01 d0             	add    rax,rdx
  5d7021:	48 05 40 94 00 00    	add    rax,0x9440
  5d7027:	48 03 45 f8          	add    rax,QWORD PTR [rbp-0x8]
  5d702b:	48 83 c0 0c          	add    rax,0xc
  5d702f:	eb 2e                	jmp    5d705f
  5d7031:	8b 4d f0             	mov    ecx,DWORD PTR [rbp-0x10]
  5d7034:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5d7037:	48 63 d0             	movsxd rdx,eax
  5d703a:	48 89 d0             	mov    rax,rdx
  5d703d:	48 c1 e0 03          	shl    rax,0x3
  5d7041:	48 01 d0             	add    rax,rdx
  5d7044:	48 c1 e0 03          	shl    rax,0x3
  5d7048:	48 63 d1             	movsxd rdx,ecx
  5d704b:	48 69 d2 a0 05 00 00 	imul   rdx,rdx,0x5a0
  5d7052:	48 01 d0             	add    rax,rdx
  5d7055:	48 05 c0 0a 01 00    	add    rax,0x10ac0
  5d705b:	48 03 45 f8          	add    rax,QWORD PTR [rbp-0x8]
  5d705f:	c9                   	leave
  5d7060:	c3                   	ret
