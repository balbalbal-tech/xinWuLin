
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000005fe38a <.data+0x1fe38a>:
  5fe38a:	55                   	push   rbp
  5fe38b:	48 89 e5             	mov    rbp,rsp
  5fe38e:	48 83 ec 30          	sub    rsp,0x30
  5fe392:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5fe396:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  5fe39a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5fe39e:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5fe3a2:	48 89 d6             	mov    rsi,rdx
  5fe3a5:	48 89 c7             	mov    rdi,rax
  5fe3a8:	e8 ab 02 00 00       	call   0x5fe658
  5fe3ad:	48 89 c1             	mov    rcx,rax
  5fe3b0:	89 d0                	mov    eax,edx
  5fe3b2:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  5fe3b6:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5fe3b9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5fe3bd:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5fe3c1:	0f b6 45 d8          	movzx  eax,BYTE PTR [rbp-0x28]
  5fe3c5:	88 45 f8             	mov    BYTE PTR [rbp-0x8],al
  5fe3c8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5fe3cc:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5fe3cf:	c9                   	leave
  5fe3d0:	c3                   	ret
