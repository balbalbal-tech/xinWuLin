
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000c47e87:
  c47e87:	e8 b7 aa 31 00       	call   f62943
  c47e8c:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  c47e8f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  c47e93:	8b 80 f0 00 00 00    	mov    eax,DWORD PTR [rax+0xf0]
  c47e99:	85 c0                	test   eax,eax
  c47e9b:	75 14                	jne    c47eb1
  c47e9d:	bf ff ff ff ff       	mov    edi,0xffffffff
  c47ea2:	e8 1f aa 31 00       	call   f628c6
  c47ea7:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  c47eab:	89 82 f0 00 00 00    	mov    DWORD PTR [rdx+0xf0],eax
  c47eb1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  c47eb5:	8b 80 f0 00 00 00    	mov    eax,DWORD PTR [rax+0xf0]
  c47ebb:	89 c7                	mov    edi,eax
  c47ebd:	e8 f2 a9 31 00       	call   f628b4
  c47ec2:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  c47ec5:	89 c7                	mov    edi,eax
  c47ec7:	e8 fa a9 31 00       	call   f628c6
  c47ecc:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  c47ecf:	e8 6f aa 31 00       	call   f62943
  c47ed4:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  c47ed8:	89 82 f0 00 00 00    	mov    DWORD PTR [rdx+0xf0],eax
  c47ede:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  c47ee1:	89 c7                	mov    edi,eax
  c47ee3:	e8 cc a9 31 00       	call   f628b4
  c47ee8:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  c47eeb:	c9                   	leave
  c47eec:	c3                   	ret
