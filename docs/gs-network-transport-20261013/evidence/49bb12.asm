Disassembly of section .text:

000000000049bb12:
  49bb12:	55                   	push   rbp
  49bb13:	48 89 e5             	mov    rbp,rsp
  49bb16:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  49bb1a:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  49bb1d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  49bb21:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49bb24:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  49bb27:	48 98                	cdqe
  49bb29:	48 c1 e0 03          	shl    rax,0x3
  49bb2d:	48 89 c1             	mov    rcx,rax
  49bb30:	48 c1 e1 04          	shl    rcx,0x4
  49bb34:	48 01 c8             	add    rax,rcx
  49bb37:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49bb3b:	8b 40 38             	mov    eax,DWORD PTR [rax+0x38]
  49bb3e:	c9                   	leave
  49bb3f:	c3                   	ret
