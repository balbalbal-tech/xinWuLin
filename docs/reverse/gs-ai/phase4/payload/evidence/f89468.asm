
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f89468:
  f89468:	55                   	push   rbp
  f89469:	48 89 e5             	mov    rbp,rsp
  f8946c:	48 83 ec 30          	sub    rsp,0x30
  f89470:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f89474:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  f89477:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  f8947a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8947e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f89481:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f89484:	48 63 d2             	movsxd rdx,edx
  f89487:	48 f7 d2             	not    rdx
  f8948a:	48 c1 e2 04          	shl    rdx,0x4
  f8948e:	48 01 d0             	add    rax,rdx
  f89491:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f89495:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f89499:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f8949d:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  f894a0:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  f894a3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  f894a7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f894ab:	48 8d 35 7f ff ff ff 	lea    rsi,[rip+0xffffffffffffff7f]        # f89431
  f894b2:	48 89 c7             	mov    rdi,rax
  f894b5:	e8 e3 06 00 00       	call   f89b9d
  f894ba:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f894bd:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  f894c1:	74 0b                	je     f894ce
  f894c3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f894c7:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f894cb:	48 89 10             	mov    QWORD PTR [rax],rdx
  f894ce:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f894d1:	c9                   	leave
  f894d2:	c3                   	ret
