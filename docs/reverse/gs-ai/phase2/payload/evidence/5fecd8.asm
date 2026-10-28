
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005fecd8:
  5fecd8:	55                   	push   rbp
  5fecd9:	48 89 e5             	mov    rbp,rsp
  5fecdc:	53                   	push   rbx
  5fecdd:	48 83 ec 58          	sub    rsp,0x58
  5fece1:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  5fece5:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  5fece9:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  5feced:	48 89 4d a0          	mov    QWORD PTR [rbp-0x60],rcx
  5fecf1:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5fecf6:	75 4d                	jne    5fed45
  5fecf8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5fecfc:	48 89 c7             	mov    rdi,rax
  5fecff:	e8 7e a6 fd ff       	call   5d9382
  5fed04:	48 3b 45 a8          	cmp    rax,QWORD PTR [rbp-0x58]
  5fed08:	74 3b                	je     5fed45
  5fed0a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5fed0e:	48 89 c7             	mov    rdi,rax
  5fed11:	e8 10 a7 fd ff       	call   5d9426
  5fed16:	48 89 c3             	mov    rbx,rax
  5fed19:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  5fed1d:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  5fed21:	48 89 d6             	mov    rsi,rdx
  5fed24:	48 89 c7             	mov    rdi,rax
  5fed27:	e8 c6 b3 fd ff       	call   5da0f2
  5fed2c:	48 89 c1             	mov    rcx,rax
  5fed2f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5fed33:	48 89 da             	mov    rdx,rbx
  5fed36:	48 89 ce             	mov    rsi,rcx
  5fed39:	48 89 c7             	mov    rdi,rax
  5fed3c:	e8 67 e6 e5 ff       	call   45d3a8
  5fed41:	84 c0                	test   al,al
  5fed43:	74 07                	je     5fed4c
  5fed45:	b8 01 00 00 00       	mov    eax,0x1
  5fed4a:	eb 05                	jmp    5fed51
  5fed4c:	b8 00 00 00 00       	mov    eax,0x0
  5fed51:	88 45 e7             	mov    BYTE PTR [rbp-0x19],al
  5fed54:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  5fed58:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5fed5c:	48 89 d6             	mov    rsi,rdx
  5fed5f:	48 89 c7             	mov    rdi,rax
  5fed62:	e8 91 03 00 00       	call   5ff0f8
  5fed67:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5fed6b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5fed6f:	48 8d 48 08          	lea    rcx,[rax+0x8]
  5fed73:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  5fed77:	0f b6 45 e7          	movzx  eax,BYTE PTR [rbp-0x19]
  5fed7b:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5fed7f:	48 89 de             	mov    rsi,rbx
  5fed82:	89 c7                	mov    edi,eax
  5fed84:	e8 cf d2 e4 ff       	call   44c058
  5fed89:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5fed8d:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5fed91:	48 8d 50 01          	lea    rdx,[rax+0x1]
  5fed95:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5fed99:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  5fed9d:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5feda1:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5feda5:	48 89 d6             	mov    rsi,rdx
  5feda8:	48 89 c7             	mov    rdi,rax
  5fedab:	e8 c4 a6 fd ff       	call   5d9474
  5fedb0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5fedb4:	48 83 c4 58          	add    rsp,0x58
  5fedb8:	5b                   	pop    rbx
  5fedb9:	c9                   	leave
  5fedba:	c3                   	ret
