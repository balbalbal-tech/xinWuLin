
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006d99d0:
  6d99d0:	55                   	push   rbp
  6d99d1:	48 89 e5             	mov    rbp,rsp
  6d99d4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6d99d8:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6d99db:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  6d99de:	89 4d dc             	mov    DWORD PTR [rbp-0x24],ecx
  6d99e1:	44 89 45 d8          	mov    DWORD PTR [rbp-0x28],r8d
  6d99e5:	44 89 4d d4          	mov    DWORD PTR [rbp-0x2c],r9d
  6d99e9:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  6d99ed:	78 0c                	js     6d99fb
  6d99ef:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d99f3:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6d99f6:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6d99f9:	7f 16                	jg     6d9a11
  6d99fb:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  6d99ff:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  6d9a05:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  6d9a09:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  6d9a0f:	eb 78                	jmp    6d9a89
  6d9a11:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9a15:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9a19:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6d9a1c:	48 98                	cdqe
  6d9a1e:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9a25:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9a29:	8b 80 68 01 00 00    	mov    eax,DWORD PTR [rax+0x168]
  6d9a2f:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  6d9a32:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9a36:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9a3a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6d9a3d:	48 98                	cdqe
  6d9a3f:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9a46:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9a4a:	8b 80 6c 01 00 00    	mov    eax,DWORD PTR [rax+0x16c]
  6d9a50:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  6d9a53:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6d9a56:	c1 e0 05             	shl    eax,0x5
  6d9a59:	01 45 f8             	add    DWORD PTR [rbp-0x8],eax
  6d9a5c:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6d9a5f:	c1 e0 05             	shl    eax,0x5
  6d9a62:	01 45 fc             	add    DWORD PTR [rbp-0x4],eax
  6d9a65:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6d9a68:	c1 f8 0a             	sar    eax,0xa
  6d9a6b:	01 45 f8             	add    DWORD PTR [rbp-0x8],eax
  6d9a6e:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6d9a71:	c1 f8 0a             	sar    eax,0xa
  6d9a74:	01 45 fc             	add    DWORD PTR [rbp-0x4],eax
  6d9a77:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  6d9a7b:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  6d9a7e:	89 10                	mov    DWORD PTR [rax],edx
  6d9a80:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  6d9a84:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  6d9a87:	89 10                	mov    DWORD PTR [rax],edx
  6d9a89:	c9                   	leave
  6d9a8a:	c3                   	ret
