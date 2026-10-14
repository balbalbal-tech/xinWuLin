
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004baace <Decrypt@@Base+0xd2ff>:
  4baace:	55                   	push   rbp
  4baacf:	48 89 e5             	mov    rbp,rsp
  4baad2:	48 83 ec 10          	sub    rsp,0x10
  4baad6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4baada:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4baade:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baae2:	48 89 c7             	mov    rdi,rax
  4baae5:	e8 6a 0f 00 00       	call   4bba54 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x5e8>
  4baaea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baaee:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4baaf2:	48 89 10             	mov    QWORD PTR [rax],rdx
  4baaf5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baaf9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4baafc:	c9                   	leave
  4baafd:	c3                   	ret
  4baafe:	55                   	push   rbp
  4baaff:	48 89 e5             	mov    rbp,rsp
  4bab02:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4bab06:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bab0a:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4bab11:	c9                   	leave
  4bab12:	c3                   	ret
  4bab13:	90                   	nop

00000000004bab14 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base>:
  4bab14:	55                   	push   rbp
  4bab15:	48 89 e5             	mov    rbp,rsp
  4bab18:	48 83 ec 10          	sub    rsp,0x10
  4bab1c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4bab20:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bab24:	48 89 c7             	mov    rdi,rax
  4bab27:	e8 28 0f 00 00       	call   4bba54 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x5e8>
  4bab2c:	c9                   	leave
  4bab2d:	c3                   	ret
  4bab2e:	55                   	push   rbp
  4bab2f:	48 89 e5             	mov    rbp,rsp
  4bab32:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4bab36:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bab3a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bab3d:	48 85 c0             	test   rax,rax
  4bab40:	0f 95 c0             	setne  al
  4bab43:	c9                   	leave
  4bab44:	c3                   	ret
  4bab45:	90                   	nop
  4bab46:	55                   	push   rbp
  4bab47:	48 89 e5             	mov    rbp,rsp
  4bab4a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4bab4e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bab52:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bab55:	c9                   	leave
  4bab56:	c3                   	ret
  4bab57:	90                   	nop
