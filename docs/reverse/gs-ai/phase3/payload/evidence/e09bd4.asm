
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09bd4:
  e09bd4:	55                   	push   rbp
  e09bd5:	48 89 e5             	mov    rbp,rsp
  e09bd8:	48 83 ec 30          	sub    rsp,0x30
  e09bdc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  e09be0:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  e09be4:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  e09be8:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  e09bef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e09bf3:	8b 80 fc 0e 00 00    	mov    eax,DWORD PTR [rax+0xefc]
  e09bf9:	85 c0                	test   eax,eax
  e09bfb:	75 55                	jne    e09c52
  e09bfd:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e09c01:	48 89 c7             	mov    rdi,rax
  e09c04:	e8 c1 02 6b ff       	call   4b9eca
  e09c09:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  e09c0d:	89 82 fc 0e 00 00    	mov    DWORD PTR [rdx+0xefc],eax
  e09c13:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e09c17:	48 89 c7             	mov    rdi,rax
  e09c1a:	e8 9d ac 6c ff       	call   4d48bc
  e09c1f:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  e09c23:	89 82 00 0f 00 00    	mov    DWORD PTR [rdx+0xf00],eax
  e09c29:	48 8b 05 98 48 08 01 	mov    rax,QWORD PTR [rip+0x1084898]        # 1e8e4c8
  e09c30:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e09c33:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e09c37:	89 90 20 0f 00 00    	mov    DWORD PTR [rax+0xf20],edx
  e09c3d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e09c41:	c7 80 24 0f 00 00 00 	mov    DWORD PTR [rax+0xf24],0x0
  e09c48:	00 00 00 
  e09c4b:	c7 45 fc 01 00 00 00 	mov    DWORD PTR [rbp-0x4],0x1
  e09c52:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  e09c55:	c9                   	leave
  e09c56:	c3                   	ret
