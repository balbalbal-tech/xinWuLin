
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066bf76:
  66bf76:	55                   	push   rbp
  66bf77:	48 89 e5             	mov    rbp,rsp
  66bf7a:	53                   	push   rbx
  66bf7b:	48 83 ec 48          	sub    rsp,0x48
  66bf7f:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  66bf83:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  66bf86:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  66bf8a:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  66bf8d:	48 8b 05 34 25 82 01 	mov    rax,QWORD PTR [rip+0x1822534]        # 1e8e4c8
  66bf94:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66bf9b:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  66bf9e:	89 d6                	mov    esi,edx
  66bfa0:	48 89 c7             	mov    rdi,rax
  66bfa3:	e8 94 8f e6 ff       	call   4d4f3c
  66bfa8:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  66bfac:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  66bfb1:	74 5c                	je     66c00f
  66bfb3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66bfb7:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66bfbb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66bfbf:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  66bfc2:	89 c3                	mov    ebx,eax
  66bfc4:	e8 cc 69 00 00       	call   672995
  66bfc9:	89 de                	mov    esi,ebx
  66bfcb:	48 89 c7             	mov    rdi,rax
  66bfce:	e8 cd 67 00 00       	call   6727a0
  66bfd3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66bfd7:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66bfdc:	74 32                	je     66c010
  66bfde:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66bfe2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66bfe5:	48 83 c0 10          	add    rax,0x10
  66bfe9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66bfec:	8b 7d b4             	mov    edi,DWORD PTR [rbp-0x4c]
  66bfef:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  66bff3:	48 8d 4a 0e          	lea    rcx,[rdx+0xe]
  66bff7:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  66bffb:	8b 52 0a             	mov    edx,DWORD PTR [rdx+0xa]
  66bffe:	8b 75 c4             	mov    esi,DWORD PTR [rbp-0x3c]
  66c001:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  66c005:	41 89 f8             	mov    r8d,edi
  66c008:	48 89 df             	mov    rdi,rbx
  66c00b:	ff d0                	call   rax
  66c00d:	eb 01                	jmp    66c010
  66c00f:	90                   	nop
  66c010:	48 83 c4 48          	add    rsp,0x48
  66c014:	5b                   	pop    rbx
  66c015:	c9                   	leave
  66c016:	c3                   	ret
