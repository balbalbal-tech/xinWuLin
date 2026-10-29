
verified-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000074d2a2 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d6ce>:
  74d2a2:	55                   	push   rbp
  74d2a3:	48 89 e5             	mov    rbp,rsp
  74d2a6:	48 83 ec 20          	sub    rsp,0x20
  74d2aa:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  74d2ae:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  74d2b2:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  74d2b6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  74d2ba:	48 89 c7             	mov    rdi,rax
  74d2bd:	e8 8e fc ff ff       	call   74cf50 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d37c>
  74d2c2:	83 f8 02             	cmp    eax,0x2
  74d2c5:	0f 95 c0             	setne  al
  74d2c8:	84 c0                	test   al,al
  74d2ca:	74 07                	je     74d2d3 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d6ff>
  74d2cc:	b8 00 00 00 00       	mov    eax,0x0
  74d2d1:	eb 1d                	jmp    74d2f0 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d71c>
  74d2d3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  74d2d7:	48 89 c7             	mov    rdi,rax
  74d2da:	e8 a7 fc ff ff       	call   74cf86 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3b2>
  74d2df:	83 f8 14             	cmp    eax,0x14
  74d2e2:	75 07                	jne    74d2eb <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d717>
  74d2e4:	b8 01 00 00 00       	mov    eax,0x1
  74d2e9:	eb 05                	jmp    74d2f0 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d71c>
  74d2eb:	b8 00 00 00 00       	mov    eax,0x0
  74d2f0:	c9                   	leave
  74d2f1:	c3                   	ret
