
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000554678:
  554678:	55                   	push   rbp
  554679:	48 89 e5             	mov    rbp,rsp
  55467c:	48 83 ec 10          	sub    rsp,0x10
  554680:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  554684:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  554688:	ba c0 00 00 00       	mov    edx,0xc0
  55468d:	be 00 00 00 00       	mov    esi,0x0
  554692:	48 89 c7             	mov    rdi,rax
  554695:	e8 ce 6b ef ff       	call   44b268
  55469a:	c9                   	leave
  55469b:	c3                   	ret
