
verified-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000074d2f2 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d71e>:
  74d2f2:	55                   	push   rbp
  74d2f3:	48 89 e5             	mov    rbp,rsp
  74d2f6:	48 83 ec 20          	sub    rsp,0x20
  74d2fa:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  74d2fe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  74d302:	48 89 c7             	mov    rdi,rax
  74d305:	e8 98 ff ff ff       	call   74d2a2 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d6ce>
  74d30a:	83 f0 01             	xor    eax,0x1
  74d30d:	84 c0                	test   al,al
  74d30f:	74 07                	je     74d318 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d744>
  74d311:	b8 00 00 00 00       	mov    eax,0x0
  74d316:	eb 2f                	jmp    74d347 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d773>
  74d318:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  74d31c:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  74d320:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  74d324:	48 89 c7             	mov    rdi,rax
  74d327:	e8 92 fc ff ff       	call   74cfbe <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3ea>
  74d32c:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  74d32f:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  74d333:	78 0d                	js     74d342 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d76e>
  74d335:	83 7d fc 63          	cmp    DWORD PTR [rbp-0x4],0x63
  74d339:	7f 07                	jg     74d342 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d76e>
  74d33b:	b8 01 00 00 00       	mov    eax,0x1
  74d340:	eb 05                	jmp    74d347 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d773>
  74d342:	b8 00 00 00 00       	mov    eax,0x0
  74d347:	c9                   	leave
  74d348:	c3                   	ret
