
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ad7cb:
  5ad7cb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad7cf:	0f b7 40 72          	movzx  eax,WORD PTR [rax+0x72]
  5ad7d3:	98                   	cwde
  5ad7d4:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad7d8:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad7df:	b9 00 00 00 00       	mov    ecx,0x0
  5ad7e4:	89 c2                	mov    edx,eax
  5ad7e6:	be 1b 00 00 00       	mov    esi,0x1b
  5ad7eb:	48 89 df             	mov    rdi,rbx
  5ad7ee:	e8 ed d3 05 00       	call   60abe0
  5ad7f3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad7f7:	0f b7 40 74          	movzx  eax,WORD PTR [rax+0x74]
  5ad7fb:	98                   	cwde
  5ad7fc:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad800:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad807:	b9 00 00 00 00       	mov    ecx,0x0
  5ad80c:	89 c2                	mov    edx,eax
  5ad80e:	be 9e 00 00 00       	mov    esi,0x9e
  5ad813:	48 89 df             	mov    rdi,rbx
  5ad816:	e8 c5 d3 05 00       	call   60abe0
  5ad81b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad81f:	0f b7 50 72          	movzx  edx,WORD PTR [rax+0x72]
  5ad823:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad827:	66 89 90 20 18 00 00 	mov    WORD PTR [rax+0x1820],dx
  5ad82e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad832:	0f b7 40 76          	movzx  eax,WORD PTR [rax+0x76]
  5ad836:	98                   	cwde
  5ad837:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad83b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad842:	b9 00 00 00 00       	mov    ecx,0x0
  5ad847:	89 c2                	mov    edx,eax
  5ad849:	be 1a 00 00 00       	mov    esi,0x1a
  5ad84e:	48 89 df             	mov    rdi,rbx
  5ad851:	e8 8a d3 05 00       	call   60abe0
  5ad856:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad85a:	0f b7 40 78          	movzx  eax,WORD PTR [rax+0x78]
  5ad85e:	98                   	cwde
  5ad85f:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad863:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad86a:	b9 00 00 00 00       	mov    ecx,0x0
  5ad86f:	89 c2                	mov    edx,eax
  5ad871:	be 9d 00 00 00       	mov    esi,0x9d
  5ad876:	48 89 df             	mov    rdi,rbx
  5ad879:	e8 62 d3 05 00       	call   60abe0
